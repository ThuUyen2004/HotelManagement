using HotelManagement.Models;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.SQLite;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace HotelManagement.ViewModels
{
    public class UserViewModel : INotifyPropertyChanged
    {
        private readonly string connectionString = $"Data Source={System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hotel.db")};Version=3;";

        public ObservableCollection<User> Users { get; set; } = new ObservableCollection<User>();

        private bool _isAddUserVisible;
        public bool IsAddUserVisible
        {
            get => _isAddUserVisible;
            set { _isAddUserVisible = value; OnPropertyChanged(); }
        }

        private bool _isEditFormVisible;
        public bool IsEditFormVisible
        {
            get => _isEditFormVisible;
            set { _isEditFormVisible = value; OnPropertyChanged(); }
        }

        private string _newUsername;
        public string NewUsername
        {
            get => _newUsername;
            set { _newUsername = value; OnPropertyChanged(); }
        }

        private string _newPassword;
        public string NewPassword
        {
            get => _newPassword;
            set { _newPassword = value; OnPropertyChanged(); }
        }

        private string _newRole;
        public string NewRole
        {
            get => _newRole;
            set { _newRole = value; OnPropertyChanged(); }
        }

        private string _newFullName;
        public string NewFullName
        {
            get => _newFullName;
            set { _newFullName = value; OnPropertyChanged(); }
        }

        private User _editedUser;
        public User EditedUser
        {
            get => _editedUser;
            set { _editedUser = value; OnPropertyChanged(); }
        }

        public ICommand ToggleAddFormCommand { get; }
        public ICommand AddUserCommand { get; }
        public ICommand DeleteUserCommand { get; }
        public ICommand EditUserCommand { get; }
        public ICommand SaveEditCommand { get; }
        public ICommand CancelEditCommand { get; }
        public ICommand CancelAddCommand { get; }

        public UserViewModel()
        {
            LoadUsersFromDatabase();

            ToggleAddFormCommand = new RelayCommand(_ => ToggleAddForm());
            AddUserCommand = new RelayCommand(_ => AddUser());
            DeleteUserCommand = new RelayCommand(DeleteUser);
            EditUserCommand = new RelayCommand(EditUser);
            SaveEditCommand = new RelayCommand(_ => SaveEdit());
            CancelEditCommand = new RelayCommand(_ => CancelEdit());
            CancelAddCommand = new RelayCommand(_ => CancelAdd());
        }

        private void LoadUsersFromDatabase()
        {
            Users.Clear();
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new SQLiteCommand("SELECT id, username, password, role, full_name FROM Users", conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Users.Add(new User
                            {
                                Id = reader.GetInt32(0),
                                Username = reader.GetString(1),
                                Password = reader.GetString(2),
                                Role = reader.GetString(3),
                                FullName = reader.IsDBNull(4) ? "" : reader.GetString(4)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu người dùng: {ex.Message}");
            }
        }

        private void ToggleAddForm()
        {
            IsAddUserVisible = !IsAddUserVisible;
            IsEditFormVisible = false;
            ClearAddUserFields();
        }

        private void AddUser()
        {
            if (string.IsNullOrWhiteSpace(NewUsername) || string.IsNullOrWhiteSpace(NewPassword) || string.IsNullOrWhiteSpace(NewRole))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin");
                return;
            }

            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new SQLiteCommand("INSERT INTO Users (username, password, role, full_name) VALUES (@Username, @Password, @Role, @FullName)", conn);
                    cmd.Parameters.AddWithValue("@Username", NewUsername);
                    cmd.Parameters.AddWithValue("@Password", NewPassword);
                    cmd.Parameters.AddWithValue("@Role", NewRole);
                    cmd.Parameters.AddWithValue("@FullName", string.IsNullOrWhiteSpace(NewFullName) ? DBNull.Value : (object)NewFullName);
                    cmd.ExecuteNonQuery();
                }

                LoadUsersFromDatabase();
                ClearAddUserFields();
                IsAddUserVisible = false;

                MessageBox.Show("Thêm người dùng thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm người dùng: {ex.Message}");
            }
        }

        private void ClearAddUserFields()
        {
            NewUsername = string.Empty;
            NewPassword = string.Empty;
            NewRole = string.Empty;
            NewFullName = string.Empty;
        }

        private void DeleteUser(object obj)
        {
            if (obj is User user)
            {
                var result = MessageBox.Show($"Bạn có chắc muốn xóa người dùng '{user.Username}'?", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (var conn = new SQLiteConnection(connectionString))
                        {
                            conn.Open();
                            var cmd = new SQLiteCommand("DELETE FROM Users WHERE id = @Id", conn);
                            cmd.Parameters.AddWithValue("@Id", user.Id);
                            cmd.ExecuteNonQuery();
                        }

                        LoadUsersFromDatabase();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi xóa người dùng: {ex.Message}");
                    }
                }
            }
        }

        private void EditUser(object obj)
        {
            if (obj is User user)
            {
                EditedUser = new User
                {
                    Id = user.Id,
                    Username = user.Username,
                    Password = user.Password,
                    Role = user.Role,
                    FullName = user.FullName
                };

                IsAddUserVisible = false;
                IsEditFormVisible = true;

                OnPropertyChanged(nameof(EditedUser));
            }
        }

        private void SaveEdit()
        {
            if (EditedUser != null)
            {
                try
                {
                    using (var conn = new SQLiteConnection(connectionString))
                    {
                        conn.Open();
                        var cmd = new SQLiteCommand("UPDATE Users SET username = @Username, password = @Password, role = @Role, full_name = @FullName WHERE id = @Id", conn);
                        cmd.Parameters.AddWithValue("@Username", EditedUser.Username);
                        cmd.Parameters.AddWithValue("@Password", EditedUser.Password);
                        cmd.Parameters.AddWithValue("@Role", EditedUser.Role);
                        cmd.Parameters.AddWithValue("@FullName", string.IsNullOrWhiteSpace(EditedUser.FullName) ? DBNull.Value : (object)EditedUser.FullName);
                        cmd.Parameters.AddWithValue("@Id", EditedUser.Id);
                        cmd.ExecuteNonQuery();
                    }

                    LoadUsersFromDatabase();
                    IsEditFormVisible = false;
                    EditedUser = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi lưu chỉnh sửa: {ex.Message}");
                }
            }
        }

        private void CancelEdit()
        {
            IsEditFormVisible = false;
            EditedUser = null;
            OnPropertyChanged(nameof(EditedUser));
        }

        private void CancelAdd()
        {
            ClearAddUserFields();
            IsAddUserVisible = false;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
