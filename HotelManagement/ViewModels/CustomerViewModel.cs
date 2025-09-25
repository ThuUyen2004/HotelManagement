using HotelManagement.Models;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.SQLite;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

// Version 7.3: Ẩn nút Thêm, Sửa, Xóa đối với vai trò 'receptionist'
namespace HotelManagement.ViewModels
{
    public class CustomerViewModel : INotifyPropertyChanged
    {
        private readonly string connectionString = $"Data Source={System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hotel.db")};Version=3;";
        private readonly string _role;
        public string Role => _role; // Thuộc tính để bind trong XAML

        public ObservableCollection<Customer> Customers { get; set; } = new ObservableCollection<Customer>();

        private bool _isAddCustomerVisible;
        public bool IsAddCustomerVisible
        {
            get => _isAddCustomerVisible;
            set { _isAddCustomerVisible = value; OnPropertyChanged(); }
        }

        private bool _isEditCustomerVisible;
        public bool IsEditCustomerVisible
        {
            get => _isEditCustomerVisible;
            set { _isEditCustomerVisible = value; OnPropertyChanged(); }
        }

        public Customer NewCustomer { get; set; } = new Customer();
        public Customer EditedCustomer { get; set; }

        public ICommand ToggleAddFormCommand { get; }
        public ICommand AddCustomerCommand { get; }
        public ICommand EditCustomerCommand { get; }
        public ICommand SaveEditCommand { get; }
        public ICommand DeleteCustomerCommand { get; }
        public ICommand CancelAddCommand { get; }
        public ICommand CancelEditCommand { get; }

        public CustomerViewModel()
        {
            InitializeDatabase();
            LoadCustomersFromDatabase();
            ToggleAddFormCommand = new RelayCommand(_ => ToggleAddForm());
            AddCustomerCommand = new RelayCommand(_ => AddCustomer());
            EditCustomerCommand = new RelayCommand(EditCustomer);
            SaveEditCommand = new RelayCommand(_ => SaveEdit());
            DeleteCustomerCommand = new RelayCommand(DeleteCustomer);
            CancelAddCommand = new RelayCommand(_ => CancelAdd());
            CancelEditCommand = new RelayCommand(_ => CancelEdit());
        }

        public CustomerViewModel(string role) : this()
        {
            _role = role;
        }

        private void InitializeDatabase()
        {
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    // Tạo bảng Customers nếu chưa tồn tại
                    var createTableCmd = new SQLiteCommand(
                        @"CREATE TABLE IF NOT EXISTS Customers (
                            id INTEGER PRIMARY KEY AUTOINCREMENT,
                            name TEXT NOT NULL,
                            id_number TEXT,
                            phone TEXT,
                            email TEXT,
                            address TEXT,
                            note TEXT
                        )", conn);
                    createTableCmd.ExecuteNonQuery();

                    // Kiểm tra xem cột email có tồn tại không
                    var pragmaCmd = new SQLiteCommand("PRAGMA table_info(Customers)", conn);
                    bool emailColumnExists = false;
                    using (var reader = pragmaCmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (reader.GetString(1).Equals("email", StringComparison.OrdinalIgnoreCase))
                            {
                                emailColumnExists = true;
                                break;
                            }
                        }
                    }

                    // Nếu cột email chưa tồn tại, thêm nó
                    if (!emailColumnExists)
                    {
                        var alterCmd = new SQLiteCommand("ALTER TABLE Customers ADD COLUMN email TEXT", conn);
                        alterCmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show($"Lỗi khi khởi tạo cơ sở dữ liệu: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadCustomersFromDatabase()
        {
            Customers.Clear();
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new SQLiteCommand("SELECT id, name, id_number, phone, email, address, note FROM Customers", conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Customers.Add(new Customer
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                IdNumber = reader.IsDBNull(2) ? null : reader.GetString(2),
                                Phone = reader.IsDBNull(3) ? null : reader.GetString(3),
                                Email = reader.IsDBNull(4) ? null : reader.GetString(4),
                                Address = reader.IsDBNull(5) ? null : reader.GetString(5),
                                Note = reader.IsDBNull(6) ? null : reader.GetString(6)
                            });
                        }
                    }
                }
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách khách: {ex.Message}\nError Code: {ex.ErrorCode}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool IsValidPhoneNumber(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return true; // Cho phép số điện thoại trống
            // Kiểm tra: đúng 10 chữ số, bắt đầu bằng 0, chỉ chứa số
            return Regex.IsMatch(phone, @"^0[0-9]{9}$");
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return true; // Cho phép email trống
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        private void ToggleAddForm()
        {
            IsAddCustomerVisible = !IsAddCustomerVisible;
            IsEditCustomerVisible = false;
        }

        private void AddCustomer()
        {
            if (string.IsNullOrWhiteSpace(NewCustomer.Name))
            {
                MessageBox.Show("Vui lòng nhập tên khách!", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!IsValidPhoneNumber(NewCustomer.Phone))
            {
                MessageBox.Show("Số điện thoại phải bắt đầu bằng 0, chỉ chứa số, và đúng 10 chữ số!", "Lỗi định dạng", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!IsValidEmail(NewCustomer.Email))
            {
                MessageBox.Show("Email không đúng định dạng! Vui lòng nhập email hợp lệ (ví dụ: example@domain.com).", "Lỗi định dạng", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new SQLiteCommand(
                        "INSERT INTO Customers (name, id_number, phone, email, address, note) VALUES (@name, @id, @phone, @email, @address, @note)", conn);
                    cmd.Parameters.AddWithValue("@name", NewCustomer.Name);
                    cmd.Parameters.AddWithValue("@id", (object)NewCustomer.IdNumber ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@phone", (object)NewCustomer.Phone ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@email", (object)NewCustomer.Email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@address", (object)NewCustomer.Address ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@note", (object)NewCustomer.Note ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
                LoadCustomersFromDatabase();
                NewCustomer = new Customer();
                OnPropertyChanged(nameof(NewCustomer));
                IsAddCustomerVisible = false;
                MessageBox.Show("Thêm khách thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show($"Lỗi khi thêm khách: {ex.Message}\nError Code: {ex.ErrorCode}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditCustomer(object obj)
        {
            if (obj is Customer c)
            {
                EditedCustomer = new Customer
                {
                    Id = c.Id,
                    Name = c.Name,
                    IdNumber = c.IdNumber,
                    Phone = c.Phone,
                    Email = c.Email,
                    Address = c.Address,
                    Note = c.Note
                };
                IsAddCustomerVisible = false;
                IsEditCustomerVisible = true;
                OnPropertyChanged(nameof(EditedCustomer));
            }
        }

        private void SaveEdit()
        {
            if (string.IsNullOrWhiteSpace(EditedCustomer.Name))
            {
                MessageBox.Show("Vui lòng nhập tên khách!", "Thiếu thông tin", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!IsValidPhoneNumber(EditedCustomer.Phone))
            {
                MessageBox.Show("Số điện thoại phải bắt đầu bằng 0, chỉ chứa số, và đúng 10 chữ số!", "Lỗi định dạng", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!IsValidEmail(EditedCustomer.Email))
            {
                MessageBox.Show("Email không đúng định dạng! Vui lòng nhập email hợp lệ (ví dụ: example@domain.com).", "Lỗi định dạng", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new SQLiteCommand(
                        "UPDATE Customers SET name = @name, id_number = @id, phone = @phone, email = @email, address = @address, note = @note WHERE id = @id", conn);
                    cmd.Parameters.AddWithValue("@name", EditedCustomer.Name);
                    cmd.Parameters.AddWithValue("@id", (object)EditedCustomer.IdNumber ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@phone", (object)EditedCustomer.Phone ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@email", (object)EditedCustomer.Email ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@address", (object)EditedCustomer.Address ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@note", (object)EditedCustomer.Note ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", EditedCustomer.Id);
                    cmd.ExecuteNonQuery();
                }
                LoadCustomersFromDatabase();
                IsEditCustomerVisible = false;
                MessageBox.Show("Cập nhật khách thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật khách: {ex.Message}\nError Code: {ex.ErrorCode}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteCustomer(object obj)
        {
            if (obj is Customer c)
            {
                var result = MessageBox.Show($"Bạn có chắc muốn xóa khách '{c.Name}'?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (var conn = new SQLiteConnection(connectionString))
                        {
                            conn.Open();
                            var cmd = new SQLiteCommand("DELETE FROM Customers WHERE id = @id", conn);
                            cmd.Parameters.AddWithValue("@id", c.Id);
                            cmd.ExecuteNonQuery();
                        }
                        LoadCustomersFromDatabase();
                        MessageBox.Show("Xóa khách thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (SQLiteException ex)
                    {
                        MessageBox.Show($"Lỗi khi xóa khách: {ex.Message}\nError Code: {ex.ErrorCode}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void CancelAdd()
        {
            NewCustomer = new Customer();
            OnPropertyChanged(nameof(NewCustomer));
            IsAddCustomerVisible = false;
        }

        private void CancelEdit()
        {
            EditedCustomer = null;
            OnPropertyChanged(nameof(EditedCustomer));
            IsEditCustomerVisible = false;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}