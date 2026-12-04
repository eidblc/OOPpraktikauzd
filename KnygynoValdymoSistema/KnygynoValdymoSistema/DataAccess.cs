using MySqlConnector;

namespace KnygynoValdymoSistema
{
    public interface IRepository<T>
    {
        List<T> GetAll();
        void Add(T item);
        void Update(T item);
        void Delete(int id);
    }

    public static class DbHelper
    {
        public const string ConnStr = "Server=localhost;Port=3306;Database=knygynas_db;Uid=root;Pwd=;CharSet=utf8mb4;";

        public static MySqlConnection OpenConn()
        {
            var conn = new MySqlConnection(ConnStr);
            conn.Open();
            return conn;
        }
    }

    public class BookRepository : IRepository<Book>
    {
        public List<Book> GetAll()
        {
            var list = new List<Book>();
            using var conn = DbHelper.OpenConn();
            using var cmd = new MySqlCommand("SELECT * FROM Books ORDER BY Id", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                Book b = r.GetString("BookType") switch
                {
                    "EBook" => new EBook(),
                    "AudioBook" => new AudioBook(),
                    _ => new PrintedBook()
                };
                b.Id = r.GetInt32("Id");
                b.ISBN = r.GetString("ISBN");
                b.Title = r.GetString("Title");
                b.Author = r.GetString("Author");
                b.BasePrice = r.GetDecimal("BasePrice");
                b.StockQuantity = r.GetInt32("StockQuantity");
                b.ExtraInfo = r.GetString("ExtraInfo");
                list.Add(b);
            }
            return list;
        }

        public void Add(Book b)
        {
            using var conn = DbHelper.OpenConn();
            using var cmd = new MySqlCommand(
                "INSERT INTO Books (ISBN, Title, Author, BookType, BasePrice, StockQuantity, ExtraInfo) VALUES (@i,@t,@a,@bt,@p,@s,@e)", conn);
            cmd.Parameters.AddWithValue("@i", b.ISBN);
            cmd.Parameters.AddWithValue("@t", b.Title);
            cmd.Parameters.AddWithValue("@a", b.Author);
            cmd.Parameters.AddWithValue("@bt", b.BookType);
            cmd.Parameters.AddWithValue("@p", b.BasePrice);
            cmd.Parameters.AddWithValue("@s", b.StockQuantity);
            cmd.Parameters.AddWithValue("@e", b.ExtraInfo);
            cmd.ExecuteNonQuery();
        }

        public void Update(Book b)
        {
            using var conn = DbHelper.OpenConn();
            using var cmd = new MySqlCommand(
                "UPDATE Books SET ISBN=@i, Title=@t, Author=@a, BookType=@bt, BasePrice=@p, StockQuantity=@s, ExtraInfo=@e WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@id", b.Id);
            cmd.Parameters.AddWithValue("@i", b.ISBN);
            cmd.Parameters.AddWithValue("@t", b.Title);
            cmd.Parameters.AddWithValue("@a", b.Author);
            cmd.Parameters.AddWithValue("@bt", b.BookType);
            cmd.Parameters.AddWithValue("@p", b.BasePrice);
            cmd.Parameters.AddWithValue("@s", b.StockQuantity);
            cmd.Parameters.AddWithValue("@e", b.ExtraInfo);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = DbHelper.OpenConn();
            using var cmd = new MySqlCommand("DELETE FROM Books WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }

    public class CustomerRepository : IRepository<Customer>
    {
        public List<Customer> GetAll()
        {
            var list = new List<Customer>();
            using var conn = DbHelper.OpenConn();
            using var cmd = new MySqlCommand("SELECT * FROM Customers ORDER BY Id", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Customer
                {
                    Id = r.GetInt32("Id"),
                    FirstName = r.GetString("FirstName"),
                    LastName = r.GetString("LastName"),
                    Email = r.GetString("Email"),
                    Phone = r.GetString("Phone"),
                    IsLoyaltyMember = r.GetBoolean("IsLoyaltyMember"),
                    MembershipValidUntil = r.IsDBNull(r.GetOrdinal("MembershipValidUntil")) ? null : r.GetDateTime("MembershipValidUntil")
                });
            }
            return list;
        }

        public void Add(Customer c)
        {
            using var conn = DbHelper.OpenConn();
            using var cmd = new MySqlCommand(
                "INSERT INTO Customers (FirstName, LastName, Email, Phone, IsLoyaltyMember, MembershipValidUntil) VALUES (@f,@l,@e,@p,@m,@d)", conn);
            cmd.Parameters.AddWithValue("@f", c.FirstName);
            cmd.Parameters.AddWithValue("@l", c.LastName);
            cmd.Parameters.AddWithValue("@e", c.Email);
            cmd.Parameters.AddWithValue("@p", c.Phone);
            cmd.Parameters.AddWithValue("@m", c.IsLoyaltyMember ? 1 : 0);
            cmd.Parameters.AddWithValue("@d", (object?)c.MembershipValidUntil ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public void Update(Customer c)
        {
            using var conn = DbHelper.OpenConn();
            using var cmd = new MySqlCommand(
                "UPDATE Customers SET FirstName=@f, LastName=@l, Email=@e, Phone=@p, IsLoyaltyMember=@m, MembershipValidUntil=@d WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@id", c.Id);
            cmd.Parameters.AddWithValue("@f", c.FirstName);
            cmd.Parameters.AddWithValue("@l", c.LastName);
            cmd.Parameters.AddWithValue("@e", c.Email);
            cmd.Parameters.AddWithValue("@p", c.Phone);
            cmd.Parameters.AddWithValue("@m", c.IsLoyaltyMember ? 1 : 0);
            cmd.Parameters.AddWithValue("@d", (object?)c.MembershipValidUntil ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn = DbHelper.OpenConn();
            using var cmd = new MySqlCommand("DELETE FROM Customers WHERE Id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }

    public class BookstoreRepository
    {
        public UserAccount? Login(string username, string password)
        {
            using var conn = DbHelper.OpenConn();
            using var cmd = new MySqlCommand("SELECT * FROM Users WHERE Username=@u AND PasswordHash=@p", conn);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", password);

            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;

            UserAccount acc = r.GetString("Role") switch
            {
                "Administrator" => new Administrator(),
                "Manager" => new Manager(),
                _ => new CustomerAccount()
            };
            acc.Id = r.GetInt32("Id");
            acc.Username = r.GetString("Username");
            acc.CustomerId = r.IsDBNull(r.GetOrdinal("CustomerId")) ? null : r.GetInt32("CustomerId");
            return acc;
        }

        public List<UserAccount> GetUsers()
        {
            var list = new List<UserAccount>();
            using var conn = DbHelper.OpenConn();
            using var cmd = new MySqlCommand("SELECT * FROM Users ORDER BY Id", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                UserAccount acc = r.GetString("Role") switch
                {
                    "Administrator" => new Administrator(),
                    "Manager" => new Manager(),
                    _ => new CustomerAccount()
                };
                acc.Id = r.GetInt32("Id");
                acc.Username = r.GetString("Username");
                acc.CustomerId = r.IsDBNull(r.GetOrdinal("CustomerId")) ? null : r.GetInt32("CustomerId");
                list.Add(acc);
            }
            return list;
        }

        public void AddUser(string username, string password, string role, int? customerId)
        {
            using var conn = DbHelper.OpenConn();
            using var cmd = new MySqlCommand("INSERT INTO Users (Username, PasswordHash, Role, CustomerId) VALUES (@u, @p, @r, @c)", conn);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", password);
            cmd.Parameters.AddWithValue("@r", role);
            cmd.Parameters.AddWithValue("@c", (object?)customerId ?? DBNull.Value);
            cmd.ExecuteNonQuery();
        }

        public List<ServiceItem> GetServices()
        {
            var list = new List<ServiceItem>();
            using var conn = DbHelper.OpenConn();
            using var cmd = new MySqlCommand("SELECT * FROM Services ORDER BY Id", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new ServiceItem { Id = r.GetInt32("Id"), Name = r.GetString("Name"), Description = r.GetString("Description"), Price = r.GetDecimal("Price") });
            return list;
        }

        public void AddService(string name, string desc, decimal price)
        {
            using var conn = DbHelper.OpenConn();
            using var cmd = new MySqlCommand("INSERT INTO Services (Name, Description, Price) VALUES (@n, @d, @p)", conn);
            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@d", desc);
            cmd.Parameters.AddWithValue("@p", price);
            cmd.ExecuteNonQuery();
        }

        public List<Order> GetOrders(int? customerId)
        {
            var list = new List<Order>();
            using var conn = DbHelper.OpenConn();
            const string sql = @"SELECT o.*, CONCAT(c.FirstName,' ',c.LastName) AS CustomerName, b.Title AS BookTitle
                                 FROM Orders o
                                 JOIN Customers c ON o.CustomerId = c.Id
                                 JOIN Books b ON o.BookId = b.Id
                                 WHERE (@cid IS NULL OR o.CustomerId = @cid)
                                 ORDER BY o.Id DESC";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@cid", (object?)customerId ?? DBNull.Value);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Order
                {
                    Id = r.GetInt32("Id"),
                    CustomerId = r.GetInt32("CustomerId"),
                    CustomerName = r.GetString("CustomerName"),
                    BookId = r.GetInt32("BookId"),
                    BookTitle = r.GetString("BookTitle"),
                    UserId = r.GetInt32("UserId"),
                    Quantity = r.GetInt32("Quantity"),
                    OrderDate = r.GetDateTime("OrderDate"),
                    ReturnDate = r.IsDBNull(r.GetOrdinal("ReturnDate")) ? null : r.GetDateTime("ReturnDate"),
                    Status = r.GetString("Status"),
                    TotalAmount = r.GetDecimal("TotalAmount")
                });
            }
            return list;
        }

        public void InsertOrder(Order order, List<ServiceItem> services, bool reduceStock)
        {
            using var conn = DbHelper.OpenConn();
            using var tx = conn.BeginTransaction();

            using var cmd = new MySqlCommand(
                @"INSERT INTO Orders (CustomerId, BookId, UserId, Quantity, OrderDate, Status, TotalAmount)
                  VALUES (@c, @b, @u, @q, @d, 'Vykdomas', @t); SELECT LAST_INSERT_ID();", conn, tx);
            cmd.Parameters.AddWithValue("@c", order.CustomerId);
            cmd.Parameters.AddWithValue("@b", order.BookId);
            cmd.Parameters.AddWithValue("@u", order.UserId);
            cmd.Parameters.AddWithValue("@q", order.Quantity);
            cmd.Parameters.AddWithValue("@d", order.OrderDate.Date);
            cmd.Parameters.AddWithValue("@t", order.TotalAmount);
            int orderId = Convert.ToInt32(cmd.ExecuteScalar());

            foreach (var s in services)
            {
                using var scmd = new MySqlCommand("INSERT INTO OrderServices (OrderId, ServiceId, Price) VALUES (@o, @s, @p)", conn, tx);
                scmd.Parameters.AddWithValue("@o", orderId);
                scmd.Parameters.AddWithValue("@s", s.Id);
                scmd.Parameters.AddWithValue("@p", s.Price);
                scmd.ExecuteNonQuery();
            }

            if (reduceStock)
            {
                using var ucmd = new MySqlCommand("UPDATE Books SET StockQuantity = StockQuantity - @q WHERE Id = @b", conn, tx);
                ucmd.Parameters.AddWithValue("@q", order.Quantity);
                ucmd.Parameters.AddWithValue("@b", order.BookId);
                ucmd.ExecuteNonQuery();
            }
            tx.Commit();
        }

        public void CompleteOrder(int orderId, decimal finalAmount)
        {
            using var conn = DbHelper.OpenConn();
            using var cmd = new MySqlCommand("UPDATE Orders SET ReturnDate = CURDATE(), Status = 'Užbaigtas', TotalAmount = @t WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@t", finalAmount);
            cmd.Parameters.AddWithValue("@id", orderId);
            cmd.ExecuteNonQuery();
        }
    }
}
