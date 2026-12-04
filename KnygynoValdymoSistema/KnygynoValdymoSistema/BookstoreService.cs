namespace KnygynoValdymoSistema
{
    public class BookstoreService
    {
        private readonly IRepository<Book> _books = new BookRepository();
        private readonly IRepository<Customer> _customers = new CustomerRepository();
        private readonly BookstoreRepository _repo = new();
        private readonly IDiscount _discount = new LoyaltyDiscount();

        public UserAccount Login(string user, string pass)
        {
            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrWhiteSpace(pass))
                throw new DomainException("Įveskite prisijungimo duomenis.");

            return _repo.Login(user.Trim(), pass.Trim()) ?? throw new DomainException("Neteisingas vardas arba slaptažodis.");
        }

        public List<Book> GetBooks() => _books.GetAll();
        public List<Customer> GetCustomers() => _customers.GetAll();
        public List<ServiceItem> GetServices() => _repo.GetServices();
        public List<UserAccount> GetUsers(UserAccount actor) =>
            actor.CanManageUsers() ? _repo.GetUsers() : throw new DomainException("Neturite teisių.");

        public List<Order> GetOrders(UserAccount actor) =>
            actor.CanViewAllOrders() ? _repo.GetOrders(null) : _repo.GetOrders(actor.CustomerId ?? -1);

        public decimal CalculateTotal(Book book, Customer customer, int qty, List<ServiceItem> services)
        {
            decimal bookPrice = _discount.Apply(book.CalculatePrice(qty), customer);
            return Math.Round(bookPrice + services.Sum(s => s.Price), 2);
        }

        public void CreateOrder(UserAccount actor, Customer customer, Book book, int qty, List<ServiceItem> services)
        {
            if (actor is CustomerAccount && actor.CustomerId != customer.Id)
                throw new DomainException("Klientas gali užsakyti tik savo vardu.");
            if (!book.IsAvailable(qty))
                throw new DomainException("Nepakankamas knygos likutis sandėlyje.");

            var order = new Order
            {
                CustomerId = customer.Id,
                BookId = book.Id,
                UserId = actor.Id,
                Quantity = qty,
                OrderDate = DateTime.Today,
                TotalAmount = CalculateTotal(book, customer, qty, services)
            };
            _repo.InsertOrder(order, services, book is PrintedBook);
        }

        public void FinishOrder(UserAccount actor, Order order)
        {
            if (!actor.CanManageCatalogAndClients())
                throw new DomainException("Užbaigti užsakymus gali tik vadybininkas.");
            if (order.Status == "Užbaigtas")
                throw new DomainException("Užsakymas jau užbaigtas.");

            decimal finalSum = order.TotalAmount + order.CalculateLateFee(DateTime.Today);
            _repo.CompleteOrder(order.Id, finalSum);
        }

        public void SaveBook(UserAccount actor, Book b, bool isNew)
        {
            if (!actor.CanManageCatalogAndClients()) throw new DomainException("Neturite teisių.");
            if (isNew) _books.Add(b); else _books.Update(b);
        }

        public void DeleteBook(UserAccount actor, int id)
        {
            if (!actor.CanManageCatalogAndClients()) throw new DomainException("Neturite teisių.");
            _books.Delete(id);
        }

        public void SaveCustomer(UserAccount actor, Customer c, bool isNew)
        {
            if (!actor.CanManageCatalogAndClients()) throw new DomainException("Neturite teisių.");
            if (isNew) _customers.Add(c); else _customers.Update(c);
        }

        public void DeleteCustomer(UserAccount actor, int id)
        {
            if (!actor.CanManageCatalogAndClients()) throw new DomainException("Neturite teisių.");
            _customers.Delete(id);
        }

        public void AddService(UserAccount actor, string name, string desc, decimal price)
        {
            if (!actor.CanManageServices()) throw new DomainException("Neturite teisių.");
            if (string.IsNullOrWhiteSpace(name) || price < 0) throw new DomainException("Neteisingi paslaugos duomenys.");
            _repo.AddService(name.Trim(), desc.Trim(), price);
        }

        public void AddUser(UserAccount actor, string username, string password, string role, int? customerId)
        {
            if (!actor.CanManageUsers()) throw new DomainException("Neturite teisių.");
            if (username.Length < 3 || password.Length < 4) throw new DomainException("Per trumpas vardas arba slaptažodis.");
            if (role == "Customer" && customerId == null) throw new DomainException("Kliento paskyrai būtina priskirti klientą.");
            _repo.AddUser(username.Trim(), password.Trim(), role, role == "Customer" ? customerId : null);
        }
    }
}
