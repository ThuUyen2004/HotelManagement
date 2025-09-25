using HotelManagement.Models;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.SQLite;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

// Version 7.3: Ẩn nút Thêm, Sửa, Xóa đối với vai trò 'receptionist'
namespace HotelManagement.ViewModels
{
    public class RoomViewModel : INotifyPropertyChanged
    {
        private readonly string connectionString = $"Data Source={System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hotel.db")};Version=3;";
        private readonly string _role;
        public string Role => _role; // Thuộc tính để bind trong XAML

        public ObservableCollection<Room> Rooms { get; set; } = new ObservableCollection<Room>();
        public ObservableCollection<RoomType> RoomTypes { get; set; } = new ObservableCollection<RoomType>();

        private bool _isAddRoomVisible;
        public bool IsAddRoomVisible
        {
            get => _isAddRoomVisible;
            set { _isAddRoomVisible = value; OnPropertyChanged(); }
        }

        private bool _isEditFormVisible;
        public bool IsEditFormVisible
        {
            get => _isEditFormVisible;
            set { _isEditFormVisible = value; OnPropertyChanged(); }
        }

        public string NewRoomNumber { get; set; }
        public int NewRoomTypeId { get; set; }
        public string NewRoomStatus { get; set; }

        private Room _editedRoom;
        public Room EditedRoom
        {
            get => _editedRoom;
            set { _editedRoom = value; OnPropertyChanged(); }
        }

        public ICommand ToggleAddFormCommand { get; }
        public ICommand AddRoomCommand { get; }
        public ICommand DeleteRoomCommand { get; }
        public ICommand EditRoomCommand { get; }
        public ICommand SaveEditCommand { get; }
        public ICommand CancelEditCommand { get; }
        public ICommand CancelAddCommand { get; }

        public RoomViewModel()
        {
            LoadRoomsFromDatabase();
            LoadRoomTypesFromDatabase();

            ToggleAddFormCommand = new RelayCommand(_ => ToggleAddForm());
            AddRoomCommand = new RelayCommand(_ => AddRoom());
            DeleteRoomCommand = new RelayCommand(DeleteRoom);
            EditRoomCommand = new RelayCommand(EditRoom);
            SaveEditCommand = new RelayCommand(_ => SaveEdit());
            CancelEditCommand = new RelayCommand(_ => CancelEdit());
            CancelAddCommand = new RelayCommand(_ => CancelAdd());
        }

        public RoomViewModel(string role) : this()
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
                    var cmd = new SQLiteCommand("SELECT id, name FROM RoomTypes", conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            RoomTypes.Add(new RoomType
                            {
                                Id = reader.GetInt32(0),
                                Name = reader.GetString(1)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu loại phòng: {ex.Message}");
            }
        }

        private void LoadRoomsFromDatabase()
        {
            Rooms.Clear();
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new SQLiteCommand("SELECT r.id, r.room_number, r.status, rt.name FROM Rooms r JOIN RoomTypes rt ON r.type_id = rt.id", conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Rooms.Add(new Room
                            {
                                RoomId = reader.GetInt32(0),
                                RoomNumber = reader.GetString(1),
                                Status = TranslateStatusToVietnamese(reader.GetString(2)),
                                RoomType = reader.GetString(3)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu phòng: {ex.Message}");
            }
        }

        private string TranslateStatusToEnglish(string display)
        {
            if (display == "Trống") return "available";
            if (display == "Đang sử dụng") return "booked";
            if (display == "Đang dọn") return "dirty";
            return "available";
        }

        private string TranslateStatusToVietnamese(string dbValue)
        {
            if (dbValue == "available") return "Trống";
            if (dbValue == "booked") return "Đang sử dụng";
            if (dbValue == "dirty") return "Đang dọn";
            return "Trống";
        }

        public void ToggleAddForm()
        {
            IsAddRoomVisible = !IsAddRoomVisible;
            IsEditFormVisible = false;

            // Khi chuyển form, giữ nguyên trạng thái đã chọn
            if (string.IsNullOrWhiteSpace(NewRoomStatus))
            {
                NewRoomStatus = "available";  // Đảm bảo có giá trị mặc định nếu không có trạng thái
            }
        }

        private void AddRoom()
        {
            if (string.IsNullOrWhiteSpace(NewRoomNumber)) return;

            string statusInDb = TranslateStatusToEnglish(NewRoomStatus);

            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new SQLiteCommand("INSERT INTO Rooms (room_number, type_id, status) VALUES (@RoomNumber, @TypeId, @Status)", conn);
                    cmd.Parameters.AddWithValue("@RoomNumber", NewRoomNumber);
                    cmd.Parameters.AddWithValue("@TypeId", NewRoomTypeId);
                    cmd.Parameters.AddWithValue("@Status", statusInDb);
                    cmd.ExecuteNonQuery();
                }

                LoadRoomsFromDatabase();
                NewRoomNumber = string.Empty;
                // Không thay đổi trạng thái
                OnPropertyChanged(nameof(NewRoomNumber));

                IsAddRoomVisible = false;
                MessageBox.Show("Thêm phòng thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm phòng: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteRoom(object obj)
        {
            if (obj is Room room)
            {
                var result = MessageBox.Show($"Bạn có chắc muốn xóa phòng '{room.RoomNumber}'?", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (var conn = new SQLiteConnection(connectionString))
                        {
                            conn.Open();
                            var cmd = new SQLiteCommand("DELETE FROM Rooms WHERE id = @Id", conn);
                            cmd.Parameters.AddWithValue("@Id", room.RoomId);
                            cmd.ExecuteNonQuery();
                        }

                        LoadRoomsFromDatabase();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi xóa phòng: {ex.Message}");
                    }
                }
            }
        }

        private void EditRoom(object obj)
        {
            if (obj is Room room)
            {
                EditedRoom = new Room
                {
                    RoomId = room.RoomId,
                    RoomNumber = room.RoomNumber,
                    Status = room.Status,
                    RoomType = room.RoomType
                };

                IsAddRoomVisible = false;
                IsEditFormVisible = true;

                OnPropertyChanged(nameof(IsEditFormVisible));
                OnPropertyChanged(nameof(EditedRoom));
            }
        }

        private void SaveEdit()
        {
            if (EditedRoom != null)
            {
                string statusInDb = TranslateStatusToEnglish(EditedRoom.Status);

                try
                {
                    using (var conn = new SQLiteConnection(connectionString))
                    {
                        conn.Open();

                        // Lấy ID tương ứng từ tên loại phòng
                        int roomTypeId;
                        using (var getIdCmd = new SQLiteCommand("SELECT id FROM RoomTypes WHERE name = @name", conn))
                        {
                            getIdCmd.Parameters.AddWithValue("@name", EditedRoom.RoomType);
                            var result = getIdCmd.ExecuteScalar();
                            if (result == null)
                            {
                                MessageBox.Show("Không tìm thấy loại phòng tương ứng.");
                                return;
                            }
                            roomTypeId = Convert.ToInt32(result);
                        }

                        var cmd = new SQLiteCommand(
                            "UPDATE Rooms SET room_number = @RoomNumber, status = @Status, type_id = @RoomTypeId WHERE id = @Id",
                            conn
                        );
                        cmd.Parameters.AddWithValue("@RoomNumber", EditedRoom.RoomNumber);
                        cmd.Parameters.AddWithValue("@Status", statusInDb);
                        cmd.Parameters.AddWithValue("@RoomTypeId", roomTypeId);
                        cmd.Parameters.AddWithValue("@Id", EditedRoom.RoomId);
                        cmd.ExecuteNonQuery();
                    }

                    LoadRoomsFromDatabase();
                    IsEditFormVisible = false;
                    EditedRoom = null;

                    // Thông báo sửa thành công
                    MessageBox.Show("Sửa thông tin phòng thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi lưu chỉnh sửa: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void CancelEdit()
        {
            IsEditFormVisible = false;
            EditedRoom = null;
            OnPropertyChanged(nameof(EditedRoom));
        }

        private void CancelAdd()
        {
            NewRoomNumber = string.Empty;
            // Không thay đổi trạng thái khi hủy
            OnPropertyChanged(nameof(NewRoomNumber));
            // Giữ nguyên trạng thái đã chọn (nếu có)
            IsAddRoomVisible = false;
        }

        // Dành cho binding ComboBox (Edit)
        public RoomType SelectedRoomType
        {
            get => RoomTypes.FirstOrDefault(rt => rt.Name == EditedRoom?.RoomType);
            set
            {
                if (EditedRoom != null && value != null)
                {
                    EditedRoom.RoomType = value.Name;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(EditedRoom)); // để cập nhật UI nếu có binding 2 chiều
                }
            }
        }

        public ObservableCollection<string> RoomStatuses { get; set; } = new ObservableCollection<string>
        {
            "Trống",
            "Đang sử dụng",
            "Đang dọn"
        };

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = "")
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}