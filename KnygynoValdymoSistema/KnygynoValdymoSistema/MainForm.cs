using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace KnygynoValdymoSistema
{
    public class MainForm : Form
    {
        private readonly BookstoreService _service = new();
        private UserAccount? _currentUser;
        private bool _isRefreshing;

        private readonly TextBox txtUser = new() { Left = 65, Top = 12, Width = 120, Text = "admin" };
        private readonly TextBox txtPass = new() { Left = 275, Top = 12, Width = 120, Text = "admin123", UseSystemPasswordChar = true };
        private readonly Button btnLogin = new() { Left = 405, Top = 10, Width = 110, Height = 28, Text = "Prisijungti" };
        private readonly Label lblStatus = new() { Left = 530, Top = 15, AutoSize = true, Text = "Neprisijungta" };

        private readonly TabControl tabs = new() { Dock = DockStyle.Fill, Enabled = false };
        private readonly TabPage tabUsers = new("Paskyros");

        private readonly DataGridView gridBooks = CreateGrid();
        private readonly Panel pnlBooks = new() { Dock = DockStyle.Bottom, Height = 75 };
        private readonly TextBox txtIsbn = new() { Left = 10, Top = 8, Width = 110, PlaceholderText = "ISBN" };
        private readonly TextBox txtTitle = new() { Left = 126, Top = 8, Width = 170, PlaceholderText = "Pavadinimas" };
        private readonly TextBox txtAuthor = new() { Left = 302, Top = 8, Width = 140, PlaceholderText = "Autorius" };
        private readonly ComboBox cmbBookType = new() { Left = 448, Top = 8, Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly TextBox txtPrice = new() { Left = 564, Top = 8, Width = 75, PlaceholderText = "Bazinė €" };
        private readonly TextBox txtStock = new() { Left = 645, Top = 8, Width = 65, PlaceholderText = "Likutis" };
        private readonly TextBox txtExtra = new() { Left = 716, Top = 8, Width = 150, PlaceholderText = "Info (pvz. Kietas)" };
        private readonly Button btnAddBook = new() { Left = 10, Top = 40, Width = 130, Height = 28, Text = "Pridėti knygą" };
        private readonly Button btnUpdateBook = new() { Left = 148, Top = 40, Width = 165, Height = 28, Text = "Atnaujinti pažymėtą" };
        private readonly Button btnDelBook = new() { Left = 321, Top = 40, Width = 160, Height = 28, Text = "Šalinti pažymėtą" };

        private readonly DataGridView gridOrders = CreateGrid();
        private readonly Panel pnlOrders = new() { Dock = DockStyle.Bottom, Height = 75 };
        private readonly ComboBox cmbOrderCustomer = new() { Left = 10, Top = 8, Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox cmbOrderBook = new() { Left = 266, Top = 8, Width = 270, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly NumericUpDown numQty = new() { Left = 542, Top = 8, Width = 55, Minimum = 1, Maximum = 100, Value = 1 };
        private readonly ComboBox cmbOrderService = new() { Left = 603, Top = 8, Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Button btnCreateOrder = new() { Left = 10, Top = 40, Width = 160, Height = 28, Text = "Sukurti užsakymą" };
        private readonly Button btnFinishOrder = new() { Left = 180, Top = 40, Width = 200, Height = 28, Text = "Užbaigti pažymėtą" };

        private readonly DataGridView gridCustomers = CreateGrid();
        private readonly Panel pnlCustomers = new() { Dock = DockStyle.Bottom, Height = 75 };
        private readonly TextBox txtFirstName = new() { Left = 10, Top = 8, Width = 130, PlaceholderText = "Vardas" };
        private readonly TextBox txtLastName = new() { Left = 146, Top = 8, Width = 130, PlaceholderText = "Pavardė" };
        private readonly TextBox txtEmail = new() { Left = 282, Top = 8, Width = 180, PlaceholderText = "El. paštas" };
        private readonly TextBox txtPhone = new() { Left = 468, Top = 8, Width = 130, PlaceholderText = "Telefonas" };
        private readonly CheckBox chkLoyalty = new() { Left = 610, Top = 10, AutoSize = true, Text = "Lojalus (-10%)" };
        private readonly Button btnAddCustomer = new() { Left = 10, Top = 40, Width = 135, Height = 28, Text = "Pridėti klientą" };
        private readonly Button btnUpdateCustomer = new() { Left = 153, Top = 40, Width = 165, Height = 28, Text = "Atnaujinti pažymėtą" };
        private readonly Button btnDelCustomer = new() { Left = 326, Top = 40, Width = 160, Height = 28, Text = "Šalinti pažymėtą" };

        private readonly DataGridView gridServices = CreateGrid();
        private readonly Panel pnlServices = new() { Dock = DockStyle.Bottom, Height = 45 };
        private readonly TextBox txtSvcName = new() { Left = 10, Top = 9, Width = 200, PlaceholderText = "Paslaugos pavadinimas" };
        private readonly TextBox txtSvcDesc = new() { Left = 216, Top = 9, Width = 300, PlaceholderText = "Aprašymas" };
        private readonly TextBox txtSvcPrice = new() { Left = 522, Top = 9, Width = 90, PlaceholderText = "Kaina €" };
        private readonly Button btnAddService = new() { Left = 620, Top = 7, Width = 150, Height = 28, Text = "Pridėti paslaugą" };
        private readonly DataGridView gridUsers = CreateGrid();
        private readonly Panel pnlUsers = new() { Dock = DockStyle.Bottom, Height = 48 };
        private readonly TextBox txtNewUsername = new() { Left = 10, Top = 10, Width = 140, PlaceholderText = "Prisijungimo vardas" };
        private readonly TextBox txtNewPassword = new() { Left = 156, Top = 10, Width = 140, PlaceholderText = "Slaptažodis" };
        private readonly ComboBox cmbNewRole = new() { Left = 302, Top = 10, Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox cmbUserCustomer = new() { Left = 438, Top = 10, Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Button btnAddUser = new() { Left = 706, Top = 8, Width = 160, Height = 28, Text = "Sukurti paskyrą" };

        public MainForm()
        {
            Text = "Knygyno valdymo sistema";
            Width = 960;
            Height = 600;
            StartPosition = FormStartPosition.CenterScreen;

            var topPanel = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = Color.WhiteSmoke };
            topPanel.Controls.AddRange(new Control[]
            {
                new Label { Left = 12, Top = 15, AutoSize = true, Text = "Vardas:" }, txtUser,
                new Label { Left = 195, Top = 15, AutoSize = true, Text = "Slaptažodis:" }, txtPass,
                btnLogin, lblStatus
            });

            cmbBookType.Items.AddRange(new object[] { "PrintedBook", "EBook", "AudioBook" });
            cmbBookType.SelectedIndex = 0;

            pnlBooks.Controls.AddRange(new Control[] { txtIsbn, txtTitle, txtAuthor, cmbBookType, txtPrice, txtStock, txtExtra, btnAddBook, btnUpdateBook, btnDelBook });
            var tabBooks = new TabPage("Knygos");
            tabBooks.Controls.AddRange(new Control[] { gridBooks, pnlBooks });

            pnlOrders.Controls.AddRange(new Control[] { cmbOrderCustomer, cmbOrderBook, numQty, cmbOrderService, btnCreateOrder, btnFinishOrder });
            var tabOrders = new TabPage("Užsakymai");
            tabOrders.Controls.AddRange(new Control[] { gridOrders, pnlOrders });

            pnlCustomers.Controls.AddRange(new Control[] { txtFirstName, txtLastName, txtEmail, txtPhone, chkLoyalty, btnAddCustomer, btnUpdateCustomer, btnDelCustomer });
            var tabCustomers = new TabPage("Klientai");
            tabCustomers.Controls.AddRange(new Control[] { gridCustomers, pnlCustomers });

            pnlServices.Controls.AddRange(new Control[] { txtSvcName, txtSvcDesc, txtSvcPrice, btnAddService });
            var tabServices = new TabPage("Paslaugos");
            tabServices.Controls.AddRange(new Control[] { gridServices, pnlServices });

            cmbNewRole.Items.AddRange(new object[] { "Administrator", "Manager", "Customer" });
            cmbNewRole.SelectedIndex = 2;
            cmbNewRole.SelectedIndexChanged += (_, _) =>
                cmbUserCustomer.Enabled = cmbNewRole.SelectedItem?.ToString() == "Customer";

            pnlUsers.Controls.AddRange(new Control[] { txtNewUsername, txtNewPassword, cmbNewRole, cmbUserCustomer, btnAddUser });
            tabUsers.Controls.AddRange(new Control[] { gridUsers, pnlUsers });

            tabs.TabPages.AddRange(new[] { tabBooks, tabOrders, tabCustomers, tabServices });
            Controls.AddRange(new Control[] { tabs, topPanel });

            gridBooks.SelectionChanged += (_, _) => FillBookInputs();
            gridCustomers.SelectionChanged += (_, _) => FillCustomerInputs();

            btnLogin.Click += (_, _) => HandleLogin();
            btnAddBook.Click += (_, _) => RunSafe(() => SaveBook(true));
            btnUpdateBook.Click += (_, _) => RunSafe(() => SaveBook(false));
            btnDelBook.Click += (_, _) => RunSafe(DeleteBook);
            btnCreateOrder.Click += (_, _) => RunSafe(CreateOrder);
            btnFinishOrder.Click += (_, _) => RunSafe(FinishOrder);
            btnAddCustomer.Click += (_, _) => RunSafe(() => SaveCustomer(true));
            btnUpdateCustomer.Click += (_, _) => RunSafe(() => SaveCustomer(false));
            btnDelCustomer.Click += (_, _) => RunSafe(DeleteCustomer);
            btnAddService.Click += (_, _) => RunSafe(AddService);
            btnAddUser.Click += (_, _) => RunSafe(AddUser);
        }

        private static DataGridView CreateGrid() => new()
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };

        private void HandleLogin()
        {
            if (_currentUser != null)
            {
                _currentUser = null;
                tabs.Enabled = false;
                if (tabs.TabPages.Contains(tabUsers)) tabs.TabPages.Remove(tabUsers);
                btnLogin.Text = "Prisijungti";
                lblStatus.Text = "Atsijungta";
                return;
            }

            RunSafe(() =>
            {
                _currentUser = _service.Login(txtUser.Text, txtPass.Text);
                tabs.Enabled = true;
                btnLogin.Text = "Atsijungti";
                lblStatus.Text = $"Prisijungęs: {_currentUser.Username} ({_currentUser.RoleName})";
                RefreshData();
            });
        }

        private void RefreshData()
        {
            if (_currentUser == null) return;

            _isRefreshing = true;
            try
            {
                bool canManage = _currentUser.CanManageCatalogAndClients();
                pnlBooks.Enabled = canManage;
                pnlCustomers.Enabled = canManage;
                btnFinishOrder.Enabled = canManage;
                pnlServices.Enabled = _currentUser.CanManageServices();

                var books = _service.GetBooks();
                gridBooks.DataSource = books.Select(b => new
                {
                    b.Id,
                    b.ISBN,
                    Pavadinimas = b.Title,
                    Autorius = b.Author,
                    Tipas = b.BookType,
                    BazineKaina = b.BasePrice,
                    GalutineKaina = b.CalculatePrice(1),
                    Likutis = b.StockQuantity,
                    Info = b.ExtraInfo
                }).ToList();

                var orders = _service.GetOrders(_currentUser);
                gridOrders.DataSource = orders.Select(o => new
                {
                    o.Id,
                    Klientas = o.CustomerName,
                    Knyga = o.BookTitle,
                    Kiekis = o.Quantity,
                    Suma = o.TotalAmount,
                    Data = o.OrderDate.ToString("yyyy-MM-dd"),
                    Busena = o.Status
                }).ToList();

                var allCustomers = _service.GetCustomers();
                var visibleCustomers = _currentUser is CustomerAccount
                    ? allCustomers.Where(c => c.Id == _currentUser.CustomerId).ToList()
                    : allCustomers;

                gridCustomers.DataSource = visibleCustomers.Select(c => new
                {
                    c.Id,
                    Vardas = c.FirstName,
                    Pavarde = c.LastName,
                    Telefonas = c.Phone,
                    ElPastas = c.Email,
                    Lojalus = c.HasValidLoyalty() ? "Taip (-10%)" : "Ne"
                }).ToList();

                var services = _service.GetServices();
                gridServices.DataSource = services.Select(s => new
                {
                    s.Id,
                    Pavadinimas = s.Name,
                    Aprasymas = s.Description,
                    Kaina = s.Price
                }).ToList();

                if (_currentUser.CanManageUsers())
                {
                    if (!tabs.TabPages.Contains(tabUsers)) tabs.TabPages.Add(tabUsers);

                    var users = _service.GetUsers(_currentUser);
                    gridUsers.DataSource = users.Select(u => new
                    {
                        u.Id,
                        PrisijungimoVardas = u.Username,
                        Role = u.RoleName,
                        KlientoId = u.CustomerId?.ToString() ?? "-"
                    }).ToList();

                    cmbUserCustomer.Items.Clear();
                    foreach (var c in allCustomers) cmbUserCustomer.Items.Add(c);
                    if (cmbUserCustomer.Items.Count > 0) cmbUserCustomer.SelectedIndex = 0;
                    cmbUserCustomer.Enabled = cmbNewRole.SelectedItem?.ToString() == "Customer";
                }
                else if (tabs.TabPages.Contains(tabUsers))
                {
                    tabs.TabPages.Remove(tabUsers);
                }

                cmbOrderCustomer.Items.Clear();
                foreach (var c in visibleCustomers) cmbOrderCustomer.Items.Add(c);
                if (cmbOrderCustomer.Items.Count > 0) cmbOrderCustomer.SelectedIndex = 0;

                cmbOrderBook.Items.Clear();
                foreach (var b in books) cmbOrderBook.Items.Add(b);
                if (cmbOrderBook.Items.Count > 0) cmbOrderBook.SelectedIndex = 0;

                cmbOrderService.Items.Clear();
                cmbOrderService.Items.Add(new ServiceItem { Id = 0, Name = "Be papildomos paslaugos", Price = 0 });
                foreach (var s in services) cmbOrderService.Items.Add(s);
                cmbOrderService.SelectedIndex = 0;
            }
            finally
            {
                _isRefreshing = false;
            }

            FillBookInputs();
            FillCustomerInputs();
        }

        private void FillBookInputs()
        {
            if (_isRefreshing) return;
            if (gridBooks.CurrentRow == null) return;
            if (!gridBooks.Columns.Contains("Info")) return;

            var row = gridBooks.CurrentRow;
            txtIsbn.Text = row.Cells["ISBN"].Value?.ToString() ?? "";
            txtTitle.Text = row.Cells["Pavadinimas"].Value?.ToString() ?? "";
            txtAuthor.Text = row.Cells["Autorius"].Value?.ToString() ?? "";
            cmbBookType.SelectedItem = row.Cells["Tipas"].Value?.ToString() ?? "PrintedBook";
            txtPrice.Text = row.Cells["BazineKaina"].Value?.ToString() ?? "";
            txtStock.Text = row.Cells["Likutis"].Value?.ToString() ?? "";
            txtExtra.Text = row.Cells["Info"].Value?.ToString() ?? "";
        }

        private void SaveBook(bool isNew)
        {
            int id = 0;
            if (!isNew)
            {
                if (gridBooks.CurrentRow == null) return;
                id = Convert.ToInt32(gridBooks.CurrentRow.Cells["Id"].Value);
            }

            if (!decimal.TryParse(txtPrice.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price))
                throw new DomainException("Įveskite teisingą bazinę kainą (pvz., 19.99).");
            if (!int.TryParse(txtStock.Text, out int stock))
                throw new DomainException("Įveskite teisingą likutį (sveikąjį skaičių).");

            Book b = cmbBookType.SelectedItem?.ToString() switch
            {
                "EBook" => new EBook(),
                "AudioBook" => new AudioBook(),
                _ => new PrintedBook()
            };
            b.Id = id;
            b.ISBN = txtIsbn.Text;
            b.Title = txtTitle.Text;
            b.Author = txtAuthor.Text;
            b.BasePrice = price;
            b.StockQuantity = stock;
            b.ExtraInfo = string.IsNullOrWhiteSpace(txtExtra.Text) ? "-" : txtExtra.Text;

            _service.SaveBook(_currentUser!, b, isNew);
            RefreshData();
        }

        private void DeleteBook()
        {
            if (gridBooks.CurrentRow == null) return;
            int id = Convert.ToInt32(gridBooks.CurrentRow.Cells["Id"].Value);
            _service.DeleteBook(_currentUser!, id);
            RefreshData();
        }

        private void CreateOrder()
        {
            if (cmbOrderCustomer.SelectedItem is not Customer c || cmbOrderBook.SelectedItem is not Book b) return;
            int qty = (int)numQty.Value;
            var svcs = new List<ServiceItem>();
            if (cmbOrderService.SelectedItem is ServiceItem s && s.Id > 0) svcs.Add(s);

            decimal total = _service.CalculateTotal(b, c, qty, svcs);
            _service.CreateOrder(_currentUser!, c, b, qty, svcs);
            MessageBox.Show($"Užsakymas sukurtas! Galutinė suma: {total:0.00} €", "Sėkmė");
            RefreshData();
        }

        private void FinishOrder()
        {
            if (gridOrders.CurrentRow == null) return;
            int id = Convert.ToInt32(gridOrders.CurrentRow.Cells["Id"].Value);
            var order = _service.GetOrders(_currentUser!).First(o => o.Id == id);
            _service.FinishOrder(_currentUser!, order);
            RefreshData();
        }

        private void FillCustomerInputs()
        {
            if (_isRefreshing) return;
            if (gridCustomers.CurrentRow == null) return;
            if (!gridCustomers.Columns.Contains("Lojalus")) return;

            var row = gridCustomers.CurrentRow;
            txtFirstName.Text = row.Cells["Vardas"].Value?.ToString() ?? "";
            txtLastName.Text = row.Cells["Pavarde"].Value?.ToString() ?? "";
            txtPhone.Text = row.Cells["Telefonas"].Value?.ToString() ?? "";
            txtEmail.Text = row.Cells["ElPastas"].Value?.ToString() ?? "";
            chkLoyalty.Checked = (row.Cells["Lojalus"].Value?.ToString() ?? "").StartsWith("Taip");
        }

        private void SaveCustomer(bool isNew)
        {
            int id = 0;
            if (!isNew)
            {
                if (gridCustomers.CurrentRow == null) return;
                id = Convert.ToInt32(gridCustomers.CurrentRow.Cells["Id"].Value);
            }

            var c = new Customer
            {
                Id = id,
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                Email = txtEmail.Text,
                Phone = txtPhone.Text,
                IsLoyaltyMember = chkLoyalty.Checked,
                MembershipValidUntil = chkLoyalty.Checked ? DateTime.Today.AddYears(1) : null
            };
            _service.SaveCustomer(_currentUser!, c, isNew);
            RefreshData();
        }

        private void DeleteCustomer()
        {
            if (gridCustomers.CurrentRow == null) return;
            int id = Convert.ToInt32(gridCustomers.CurrentRow.Cells["Id"].Value);
            _service.DeleteCustomer(_currentUser!, id);
            RefreshData();
        }

        private void AddService()
        {
            if (!decimal.TryParse(txtSvcPrice.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price))
                throw new DomainException("Įveskite teisingą paslaugos kainą.");

            _service.AddService(_currentUser!, txtSvcName.Text, txtSvcDesc.Text, price);
            RefreshData();
        }

        private void AddUser()
        {
            string role = cmbNewRole.SelectedItem?.ToString() ?? "Customer";
            int? customerId = role == "Customer" && cmbUserCustomer.SelectedItem is Customer c ? c.Id : null;

            _service.AddUser(_currentUser!, txtNewUsername.Text, txtNewPassword.Text, role, customerId);
            txtNewUsername.Clear();
            txtNewPassword.Clear();
            MessageBox.Show("Nauja naudotojo paskyra sėkmingai sukurta!", "Sėkmė");
            RefreshData();
        }

        private void RunSafe(Action action)
        {
            try { action(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}