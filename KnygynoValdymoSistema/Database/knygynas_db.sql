
CREATE DATABASE IF NOT EXISTS knygynas_db
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE knygynas_db;

SET FOREIGN_KEY_CHECKS = 0;
DROP TABLE IF EXISTS OrderServices;
DROP TABLE IF EXISTS Orders;
DROP TABLE IF EXISTS Services;
DROP TABLE IF EXISTS Books;
DROP TABLE IF EXISTS Users;
DROP TABLE IF EXISTS Customers;
SET FOREIGN_KEY_CHECKS = 1;

CREATE TABLE Customers (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    FirstName VARCHAR(100) NOT NULL,
    LastName VARCHAR(100) NOT NULL,
    Email VARCHAR(150) NOT NULL UNIQUE,
    Phone VARCHAR(30) NOT NULL,
    IsLoyaltyMember TINYINT(1) NOT NULL DEFAULT 0,
    MembershipValidUntil DATE NULL
) ENGINE=InnoDB;

CREATE TABLE Users (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Username VARCHAR(80) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    Role VARCHAR(30) NOT NULL,
    CustomerId INT NULL,
    CONSTRAINT chk_users_role CHECK (Role IN ('Administrator', 'Manager', 'Customer')),
    CONSTRAINT fk_users_customer FOREIGN KEY (CustomerId)
        REFERENCES Customers(Id) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE Books (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    ISBN VARCHAR(30) NOT NULL UNIQUE,
    Title VARCHAR(200) NOT NULL,
    Author VARCHAR(150) NOT NULL,
    BookType VARCHAR(30) NOT NULL,
    BasePrice DECIMAL(10, 2) NOT NULL,
    StockQuantity INT NOT NULL DEFAULT 0,
    ExtraInfo VARCHAR(200) NOT NULL,
    CONSTRAINT chk_books_type CHECK (BookType IN ('PrintedBook', 'EBook', 'AudioBook')),
    CONSTRAINT chk_books_price CHECK (BasePrice > 0),
    CONSTRAINT chk_books_stock CHECK (StockQuantity >= 0)
) ENGINE=InnoDB;

CREATE TABLE Services (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(120) NOT NULL UNIQUE,
    Description VARCHAR(255) NOT NULL,
    Price DECIMAL(10, 2) NOT NULL,
    CONSTRAINT chk_services_price CHECK (Price >= 0)
) ENGINE=InnoDB;

CREATE TABLE Orders (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    CustomerId INT NOT NULL,
    BookId INT NOT NULL,
    UserId INT NOT NULL,
    Quantity INT NOT NULL DEFAULT 1,
    OrderDate DATE NOT NULL,
    ReturnDate DATE NULL,
    Status VARCHAR(40) NOT NULL DEFAULT 'Vykdomas',
    TotalAmount DECIMAL(10, 2) NOT NULL,
    CONSTRAINT chk_orders_qty CHECK (Quantity > 0),
    CONSTRAINT chk_orders_total CHECK (TotalAmount >= 0),
    CONSTRAINT chk_orders_dates CHECK (ReturnDate IS NULL OR ReturnDate >= OrderDate),
    CONSTRAINT fk_orders_customer FOREIGN KEY (CustomerId)
        REFERENCES Customers(Id) ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_orders_book FOREIGN KEY (BookId)
        REFERENCES Books(Id) ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_orders_user FOREIGN KEY (UserId)
        REFERENCES Users(Id) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE OrderServices (
    OrderId INT NOT NULL,
    ServiceId INT NOT NULL,
    Price DECIMAL(10, 2) NOT NULL,
    PRIMARY KEY (OrderId, ServiceId),
    CONSTRAINT chk_orderservices_price CHECK (Price >= 0),
    CONSTRAINT fk_os_order FOREIGN KEY (OrderId)
        REFERENCES Orders(Id) ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT fk_os_service FOREIGN KEY (ServiceId)
        REFERENCES Services(Id) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;

INSERT INTO Customers (FirstName, LastName, Email, Phone, IsLoyaltyMember, MembershipValidUntil) VALUES
('Jonas', 'Jonaitis', 'jonas.jonaitis@pastas.lt', '+37060011101', 1, '2027-12-31'),
('Ona', 'Petrauskienė', 'ona.petrauskiene@pastas.lt', '+37060011102', 1, '2027-06-30'),
('Mantas', 'Kazlauskas', 'mantas.kazlauskas@pastas.lt', '+37060011103', 0, NULL),
('Greta', 'Vasiliauskaitė', 'greta.v@pastas.lt', '+37060011104', 1, '2026-12-31'),
('Tomas', 'Stankevičius', 'tomas.s@pastas.lt', '+37060011105', 0, NULL),
('Ieva', 'Žukauskienė', 'ieva.z@pastas.lt', '+37060011106', 1, '2027-03-15'),
('Lukas', 'Butkus', 'lukas.butkus@pastas.lt', '+37060011107', 0, NULL),
('Aistė', 'Jankauskaitė', 'aiste.j@pastas.lt', '+37060011108', 1, '2027-09-01'),
('Darius', 'Pocius', 'darius.pocius@pastas.lt', '+37060011109', 0, NULL),
('Rūta', 'Urbonaitė', 'ruta.urbonaite@pastas.lt', '+37060011110', 1, '2027-11-20');

-- prisijungimo duomenys testavimui:
-- administratorius: admin / admin123
-- vadybininkas: vadybininkas / vadyba123
-- klientas: klientas / klientas123 (susieta su Jonas Jonaitis, Id = 1)
INSERT INTO Users (Username, PasswordHash, Role, CustomerId) VALUES
('admin', 'admin123', 'Administrator', NULL),
('vadybininkas', 'vadyba123', 'Manager', NULL),
('klientas', 'klientas123', 'Customer', 1);

INSERT INTO Books (ISBN, Title, Author, BookType, BasePrice, StockQuantity, ExtraInfo) VALUES
('978-609-01-1001-1', 'Švarus kodas (Clean Code)', 'Robert C. Martin', 'PrintedBook', 29.90, 12, 'Kietas viršelis, 464 psl.'),
('978-609-01-1002-8', 'Altorių šešėly', 'Vincas Mykolaitis-Putinas', 'PrintedBook', 16.50, 20, 'Minkštas viršelis, 620 psl.'),
('978-609-01-1003-5', 'Sapiens. Glausta žmonijos istorija', 'Yuval Noah Harari', 'PrintedBook', 24.00, 8, 'Kietas viršelis, 512 psl.'),
('978-609-01-1004-2', 'Atominiai įpročiai', 'James Clear', 'EBook', 14.99, 999, 'EPUB / PDF formatas, 4.2 MB'),
('978-609-01-1005-9', 'Pragmatiškas programuotojas', 'Andrew Hunt, David Thomas', 'EBook', 22.50, 999, 'PDF formatas, 8.5 MB'),
('978-609-01-1006-6', 'Kopa (Dune)', 'Frank Herbert', 'AudioBook', 19.90, 999, 'Trukmė: 1260 min., įgarsino V. Rumšas'),
('978-609-01-1007-3', '1984', 'George Orwell', 'AudioBook', 13.50, 999, 'Trukmė: 690 min., įgarsino A. Latėnas'),
('978-609-01-1008-0', 'Projektavimo šablonai (Design Patterns)', 'Erich Gamma ir kt.', 'PrintedBook', 34.00, 5, 'Kietas viršelis, 395 psl.'),
('978-609-01-1009-7', 'Mažasis princas', 'Antoine de Saint-Exupéry', 'PrintedBook', 11.90, 25, 'Kietas viršelis, 112 psl.'),
('978-609-01-1010-3', 'Psichologija apie pinigus', 'Morgan Housel', 'EBook', 15.80, 999, 'EPUB formatas, 3.1 MB');

INSERT INTO Services (Name, Description, Price) VALUES
('Dovanų pakavimas', 'Šventinis popierius, kaspinas ir dovanos dėžutė', 3.50),
('Greitas pristatymas kurjeriu', 'Pristatymas į namus per 1 darbo dieną', 4.99),
('Personalizuotas atvirukas', 'Rankų darbo sveikinimo atvirukas su palinkėjimu', 2.00),
('Apsauginis knygos aplankalas', 'Skaidrus apsauginis viršelis popierinei knygai', 1.50);

INSERT INTO Orders (CustomerId, BookId, UserId, Quantity, OrderDate, ReturnDate, Status, TotalAmount) VALUES
(1, 1, 2, 1, '2026-11-01', '2026-11-03', 'Užbaigtas', 32.66),
(1, 4, 3, 1, '2026-11-10', '2026-11-10', 'Užbaigtas', 11.47),
(2, 2, 2, 2, '2026-11-12', '2026-11-15', 'Užbaigtas', 34.19),
(3, 6, 2, 1, '2026-11-14', '2026-11-14', 'Užbaigtas', 21.40),
(4, 3, 2, 1, '2026-11-18', NULL, 'Vykdomas', 23.85),
(5, 8, 2, 1, '2026-11-20', NULL, 'Vykdomas', 41.49),
(6, 5, 2, 1, '2026-11-22', '2026-11-22', 'Užbaigtas', 17.21),
(7, 9, 2, 3, '2026-11-25', NULL, 'Vykdomas', 43.20),
(8, 7, 2, 1, '2026-11-28', '2026-11-28', 'Užbaigtas', 13.50),
(1, 10, 3, 1, '2026-12-01', NULL, 'Vykdomas', 12.09);

INSERT INTO OrderServices (OrderId, ServiceId, Price) VALUES
(1, 1, 3.50),
(3, 2, 4.99),
(6, 2, 4.99);
