using HotelManagement.Models;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.SQLite;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

// Version 7.3: Ẩn nút Thêm, Sửa, Xóa đối với vai trò 'receptionist'
namespace HotelManagement.ViewModels
{
    public class RoomTypeViewModel : INotifyPropertyChanged
    {
        private readonly string connectionString = $"Data Source={System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hotel.db")};Version=3;";
        private readonly string _role;
        public string Role => _role; // Thuộc tính để bind trong XAML

        public ObservableCollection<RoomType> RoomTypes { get; set; } = new ObservableCollection<RoomType>();

        private bool _isAddRoomTypeVisible;
        public bool IsAddRoomTypeVisible
        {
            get => _isAddRoomTypeVisible;
            set { _isAddRoomTypeVisible = value; OnPropertyChanged(); }
        }

        private bool _isEditFormVisible;
        public bool IsEditFormVisible
        {
            get => _isEditFormVisible;
            set { _isEditFormVisible = value; OnPropertyChanged(); }
        }

        public string NewRoomTypeName { get; set; }
        public double NewPriceHour { get; set; }
        public double NewPriceDay { get; set; }

        private RoomType _editedRoomType;
        public RoomType EditedRoomType
        {
            get => _editedRoomType;
            set { _editedRoomType = value; OnPropertyChanged(); }
        }

        public ICommand ToggleAddFormCommand { get; }
        public ICommand AddRoomTypeCommand { get; }
        public ICommand DeleteRoomTypeCommand { get; }
        public ICommand EditRoomTypeCommand { get; }
        public ICommand SaveEditCommand { get; }
        public ICommand CancelEditCommand { get; }
        public ICommand CancelAddCommand { get; }

        public RoomTypeViewModel()
        {
            LoadRoomTypesFromDatabase();

            ToggleAddFormCommand = new RelayCommand(_ => ToggleAddForm());
            AddRoomTypeCommand = new RelayCommand(_ => AddRoomType());
            DeleteRoomTypeCommand = new RelayCommand(DeleteRoomType);
            EditRoomTypeCommand = new RelayCommand(EditRoomType);
            SaveEditCommand = new RelayCommand(_ => SaveEdit());
            CancelEditCommand = new RelayCommand(_ => CancelEdit());
            CancelAddCommand = new RelayCommand(_ => CancelAdd());
        }

        public RoomTypeViewModel(string role) : this()
        {
            _role = role;
        }

        private void LoadRoomTypesFromDatabase()
        {
            RoomTypes.Clear();
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new SQLiteCommand("SELECT id, name, price_hour, price_day FROM RoomTypes", conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            RoomTypes.Add(new RoomType
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                PriceHour = reader.GetDouble(2),
                                PriceDay = reader.GetDouble(3)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu loại phòng: {ex.Message}\n{ex.StackTrace}");
            }
        }

        private void ToggleAddForm()
        {
            IsAddRoomTypeVisible = !IsAddRoomTypeVisible;
            IsEditFormVisible = false;
        }

        private void AddRoomType()
        {
            if (string.IsNullOrWhiteSpace(NewRoomTypeName)) return;

            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new SQLiteCommand("INSERT INTO RoomTypes (name, price_hour, price_day) VALUES (@Name, @PriceHour, @PriceDay)", conn);
                    cmd.Parameters.AddWithValue("@Name", NewRoomTypeName);
                    cmd.Parameters.AddWithValue("@PriceHour", NewPriceHour);
                    cmd.Parameters.AddWithValue("@PriceDay", NewPriceDay);
                    cmd.ExecuteNonQuery();
                }

                LoadRoomTypesFromDatabase();

                // Reset form
                NewRoomTypeName = string.Empty;
                NewPriceHour = 0;
                NewPriceDay = 0;
                OnPropertyChanged(nameof(NewRoomTypeName));
                OnPropertyChanged(nameof(NewPriceHour));
                OnPropertyChanged(nameof(NewPriceDay));

                // Ẩn form thêm và quay lại danh sách
                IsAddRoomTypeVisible = false;

                // Thông báo thành công
                MessageBox.Show("Thêm loại phòng thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm loại phòng: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteRoomType(object obj)
        {
            if (obj is RoomType room)
            {
                var result = MessageBox.Show($"Bạn có chắc muốn xóa loại phòng '{room.Name}'?", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (var conn = new SQLiteConnection(connectionString))
                        {
                            conn.Open();
                            var cmd = new SQLiteCommand("DELETE FROM RoomTypes WHERE id = @Id", conn);
                            cmd.Parameters.AddWithValue("@Id", room.Id);
                            cmd.ExecuteNonQuery();
                        }

                        LoadRoomTypesFromDatabase();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi xóa loại phòng: {ex.Message}");
                    }
                }
            }
        }

        private void EditRoomType(object obj)
        {
            if (obj is RoomType room)
            {
                EditedRoomType = new RoomType
                {
                    Id = room.Id,
                    Name = room.Name,
                    PriceHour = room.PriceHour,
                    PriceDay = room.PriceDay
                };

                IsAddRoomTypeVisible = false;   // Ẩn form thêm
                IsEditFormVisible = true;       // Hiển thị form sửa

                OnPropertyChanged(nameof(IsEditFormVisible));
                OnPropertyChanged(nameof(EditedRoomType));
            }
        }

        private void SaveEdit()
        {
            if (EditedRoomType != null)
            {
                try
                {
                    using (var conn = new SQLiteConnection(connectionString))
                    {
                        conn.Open();
                        var cmd = new SQLiteCommand("UPDATE RoomTypes SET name = @Name, price_hour = @PriceHour, price_day = @PriceDay WHERE id = @Id", conn);
                        cmd.Parameters.AddWithValue("@Name", EditedRoomType.Name);
                        cmd.Parameters.AddWithValue("@PriceHour", EditedRoomType.PriceHour);
                        cmd.Parameters.AddWithValue("@PriceDay", EditedRoomType.PriceDay);
                        cmd.Parameters.AddWithValue("@Id", EditedRoomType.Id);
                        cmd.ExecuteNonQuery();
                    }

                    LoadRoomTypesFromDatabase();
                    IsEditFormVisible = false;
                    EditedRoomType = null;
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
            EditedRoomType = null;
            OnPropertyChanged(nameof(EditedRoomType));
        }

        private void CancelAdd()
        {
            // Đặt lại các trường dữ liệu về trạng thái ban đầu
            NewRoomTypeName = string.Empty;
            NewPriceHour = 0;
            NewPriceDay = 0;
            OnPropertyChanged(nameof(NewRoomTypeName));
            OnPropertyChanged(nameof(NewPriceHour));
            OnPropertyChanged(nameof(NewPriceDay));

            // Ẩn form thêm loại phòng
            IsAddRoomTypeVisible = false;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}