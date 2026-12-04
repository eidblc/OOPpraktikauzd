namespace KnygynoValdymoSistema
{
    public class DomainException : Exception
    {
        public DomainException(string message) : base(message) { }
    }

    public abstract class UserAccount
    {
        private string _username = "";
        public int Id { get; set; }
        public string Username
        {
            get => _username;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < 3)
                    throw new DomainException("Prisijungimo vardas turi būti bent 3 simbolių.");
                _username = value.Trim();
            }
        }
        public int? CustomerId { get; set; }
        public abstract string Role { get; }
        public abstract string RoleName { get; }

        public virtual bool CanManageUsers() => false;
        public virtual bool CanManageCatalogAndClients() => false;
        public virtual bool CanManageServices() => false;
        public virtual bool CanViewAllOrders() => false;
    }

    public class Administrator : UserAccount
    {
        public override string Role => "Administrator";
        public override string RoleName => "Administratorius";
        public override bool CanManageUsers() => true;
        public override bool CanManageServices() => true;
        public override bool CanViewAllOrders() => true;
    }

    public class Manager : UserAccount
    {
        public override string Role => "Manager";
        public override string RoleName => "Vadybininkas";
        public override bool CanManageCatalogAndClients() => true;
        public override bool CanManageServices() => true;
        public override bool CanViewAllOrders() => true;
    }

    public class CustomerAccount : UserAccount
    {
        public override string Role => "Customer";
        public override string RoleName => "Klientas";
    }

    public abstract class Book
    {
        private string _isbn = "";
        private string _title = "";
        private string _author = "";
        private decimal _basePrice;
        private int _stockQuantity;

        public int Id { get; set; }

        public string ISBN
        {
            get => _isbn;
            set => _isbn = string.IsNullOrWhiteSpace(value) ? throw new DomainException("ISBN negali būti tuščias.") : value.Trim();
        }

        public string Title
        {
            get => _title;
            set => _title = string.IsNullOrWhiteSpace(value) ? throw new DomainException("Pavadinimas negali būti tuščias.") : value.Trim();
        }

        public string Author
        {
            get => _author;
            set => _author = string.IsNullOrWhiteSpace(value) ? throw new DomainException("Autorius negali būti tuščias.") : value.Trim();
        }

        public decimal BasePrice
        {
            get => _basePrice;
            set => _basePrice = value <= 0 ? throw new DomainException("Kaina turi būti didesnė už 0.") : value;
        }

        public int StockQuantity
        {
            get => _stockQuantity;
            set => _stockQuantity = value < 0 ? throw new DomainException("Likutis negali būti neigiamas.") : value;
        }

        public string ExtraInfo { get; set; } = "-";
        public abstract string BookType { get; }

        public abstract decimal CalculatePrice(int quantity);
        public virtual bool IsAvailable(int quantity) => quantity > 0 && StockQuantity >= quantity;
        public override string ToString() => $"[{Id}] [{BookType}] {Title} - {Author} | Kaina: {CalculatePrice(1):0.00} € | Likutis: {StockQuantity}";
    }

    public class PrintedBook : Book
    {
        public override string BookType => "PrintedBook";
        public override decimal CalculatePrice(int quantity)
        {
            decimal coverFee = ExtraInfo.Contains("Kietas", StringComparison.OrdinalIgnoreCase) ? 2.50m : 0m;
            return Math.Round((BasePrice + coverFee) * quantity, 2);
        }
    }

    public class EBook : Book
    {
        public override string BookType => "EBook";
        public override decimal CalculatePrice(int quantity) => Math.Round(BasePrice * 0.85m * quantity, 2);
        public override bool IsAvailable(int quantity) => quantity > 0;
    }

    public class AudioBook : Book
    {
        public override string BookType => "AudioBook";
        public override decimal CalculatePrice(int quantity) => Math.Round((BasePrice + 1.50m) * quantity, 2);
        public override bool IsAvailable(int quantity) => quantity > 0;
    }

    public class Customer
    {
        private string _firstName = "";
        private string _lastName = "";
        private string _email = "";

        public int Id { get; set; }
        public string FirstName
        {
            get => _firstName;
            set => _firstName = string.IsNullOrWhiteSpace(value) ? throw new DomainException("Įveskite vardą.") : value.Trim();
        }
        public string LastName
        {
            get => _lastName;
            set => _lastName = string.IsNullOrWhiteSpace(value) ? throw new DomainException("Įveskite pavardę.") : value.Trim();
        }
        public string Email
        {
            get => _email;
            set => _email = (!value.Contains('@')) ? throw new DomainException("Neteisingas el. paštas.") : value.Trim();
        }
        public string Phone { get; set; } = "";
        public bool IsLoyaltyMember { get; set; }
        public DateTime? MembershipValidUntil { get; set; }

        public bool HasValidLoyalty() => IsLoyaltyMember && MembershipValidUntil.HasValue && MembershipValidUntil.Value.Date >= DateTime.Today;
        public override string ToString() => $"[{Id}] {FirstName} {LastName} | Tel.: {Phone} | {Email}" + (HasValidLoyalty() ? " [Lojalus -10%]" : "");
    }

    public interface IDiscount
    {
        decimal Apply(decimal amount, Customer customer);
    }

    public class LoyaltyDiscount : IDiscount
    {
        public decimal Apply(decimal amount, Customer customer) =>
            customer.HasValidLoyalty() ? Math.Round(amount * 0.90m, 2) : amount;
    }

    public class ServiceItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Price { get; set; }
        public override string ToString() => $"[{Id}] {Name} (+{Price:0.00} €) - {Description}";
    }

    public class Order
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = "";
        public int BookId { get; set; }
        public string BookTitle { get; set; } = "";
        public int UserId { get; set; }
        public int Quantity { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; } = "Vykdomas";
        public decimal TotalAmount { get; set; }

        public decimal CalculateLateFee(DateTime finishDate) =>
            (finishDate.Date - OrderDate.Date).Days > 14 ? 3.00m : 0.00m;
    }
}
