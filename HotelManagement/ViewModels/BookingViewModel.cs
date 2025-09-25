using HotelManagement.Models;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.SQLite;
using System.Net.Mail;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;

namespace HotelManagement.ViewModels
{
    public class BookingViewModel : INotifyPropertyChanged
    {
        private readonly string connectionString = $"Data Source={System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hotel.db")};Version=3;";

        public ObservableCollection<Room> AvailableRooms { get; set; } = new ObservableCollection<Room>();

        public ICommand ToggleBookingCommand { get; }
        public ICommand BookRoomCommand { get; }
        public ICommand ConfirmBookingCommand { get; }
        public ICommand SearchCustomerCommand { get; }
        public ICommand AddNewCustomerCommand { get; }
        public ICommand AddCustomerAndBookingCommand { get; }
        public ICommand PrintBookingDetailCommand { get; }

        private bool _isBookingDetailVisible;
        public bool IsBookingDetailVisible
        {
            get => _isBookingDetailVisible;
            set { _isBookingDetailVisible = value; OnPropertyChanged(); }
        }

        private bool _isCheckoutVisible;
        public bool IsCheckoutVisible
        {
            get => _isCheckoutVisible;
            set
            {
                _isCheckoutVisible = value;
                OnPropertyChanged();
            }
        }

        private bool _isRoomsVisible;
        public bool IsRoomsVisible
        {
            get => _isRoomsVisible;
            set { _isRoomsVisible = value; OnPropertyChanged(); }
        }

        private Room _selectedRoom;
        public Room SelectedRoom
        {
            get => _selectedRoom;
            set
            {
                _selectedRoom = value;
                OnPropertyChanged();
                IsCustomerFormVisible = value != null;
            }
        }

        private bool _isCustomerFormVisible;
        public bool IsCustomerFormVisible
        {
            get => _isCustomerFormVisible;
            set { _isCustomerFormVisible = value; OnPropertyChanged(); }
        }

        private string _customerName;
        public string CustomerName
        {
            get => _customerName;
            set { _customerName = value; OnPropertyChanged(); }
        }

        private string _customerPhone;
        public string CustomerPhone
        {
            get => _customerPhone;
            set { _customerPhone = value; OnPropertyChanged(); }
        }

        private string _customerEmail;
        public string CustomerEmail
        {
            get => _customerEmail;
            set { _customerEmail = value; OnPropertyChanged(); }
        }

        private string _customerAddress;
        public string CustomerAddress
        {
            get => _customerAddress;
            set { _customerAddress = value; OnPropertyChanged(); }
        }

        private bool _isSearchCustomerVisible;
        public bool IsSearchCustomerVisible
        {
            get => _isSearchCustomerVisible;
            set { _isSearchCustomerVisible = value; OnPropertyChanged(); }
        }

        private bool _isCustomerFoundVisible;
        public bool IsCustomerFoundVisible
        {
            get => _isCustomerFoundVisible;
            set { _isCustomerFoundVisible = value; OnPropertyChanged(); }
        }

        private bool _isAddNewCustomerVisible;
        public bool IsAddNewCustomerVisible
        {
            get => _isAddNewCustomerVisible;
            set { _isAddNewCustomerVisible = value; OnPropertyChanged(); }
        }

        private string _foundCustomerName;
        public string FoundCustomerName
        {
            get => _foundCustomerName;
            set { _foundCustomerName = value; OnPropertyChanged(); }
        }

        private string _foundCustomerPhone;
        public string FoundCustomerPhone
        {
            get => _foundCustomerPhone;
            set { _foundCustomerPhone = value; OnPropertyChanged(); }
        }

        private string _foundCustomerEmail;
        public string FoundCustomerEmail
        {
            get => _foundCustomerEmail;
            set { _foundCustomerEmail = value; OnPropertyChanged(); }
        }

        private string _checkInTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        public string CheckInTime
        {
            get => _checkInTime;
            set { _checkInTime = value; OnPropertyChanged(); }
        }

        private string _checkOutTime = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd HH:mm");
        public string CheckOutTime
        {
            get => _checkOutTime;
            set { _checkOutTime = value; OnPropertyChanged(); }
        }

        private string _bookingDetailCustomerName;
        public string BookingDetailCustomerName
        {
            get => _bookingDetailCustomerName;
            set { _bookingDetailCustomerName = value; OnPropertyChanged(); }
        }

        private string _bookingDetailPhone;
        public string BookingDetailPhone
        {
            get => _bookingDetailPhone;
            set { _bookingDetailPhone = value; OnPropertyChanged(); }
        }

        private string _bookingDetailEmail;
        public string BookingDetailEmail
        {
            get => _bookingDetailEmail;
            set { _bookingDetailEmail = value; OnPropertyChanged(); }
        }

        private string _bookingDetailRoom;
        public string BookingDetailRoom
        {
            get => _bookingDetailRoom;
            set { _bookingDetailRoom = value; OnPropertyChanged(); }
        }

        private string _bookingDetailCheckIn;
        public string BookingDetailCheckIn
        {
            get => _bookingDetailCheckIn;
            set { _bookingDetailCheckIn = value; OnPropertyChanged(); }
        }

        private string _bookingDetailCheckOut;
        public string BookingDetailCheckOut
        {
            get => _bookingDetailCheckOut;
            set { _bookingDetailCheckOut = value; OnPropertyChanged(); }
        }

        public BookingViewModel()
        {
            ToggleBookingCommand = new RelayCommand(_ => ShowBooking());
            BookRoomCommand = new RelayCommand(param => SelectRoom(param as Room));
            ConfirmBookingCommand = new RelayCommand(_ => ConfirmBooking());
            SearchCustomerCommand = new RelayCommand(_ => SearchCustomer());
            AddNewCustomerCommand = new RelayCommand(_ => AddNewCustomer());
            AddCustomerAndBookingCommand = new RelayCommand(_ => AddCustomerAndBookRoom());
            PrintBookingDetailCommand = new RelayCommand(_ => PrintBookingDetail());
        }

        private void ShowBooking()
        {
            IsRoomsVisible = true;
            IsSearchCustomerVisible = false;
            IsAddNewCustomerVisible = false;
            IsBookingDetailVisible = false;
            LoadAvailableRooms();
        }

        private void LoadAvailableRooms()
        {
            AvailableRooms.Clear();

            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new SQLiteCommand("SELECT r.id, r.room_number, r.status, rt.name FROM Rooms r JOIN RoomTypes rt ON r.type_id = rt.id WHERE r.status = 'available'", conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            AvailableRooms.Add(new Room
                            {
                                RoomId = reader.GetInt32(0),
                                RoomNumber = reader.GetString(1),
                                Status = "Trống",
                                RoomType = reader.GetString(3)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách phòng: {ex.Message}");
            }
        }

        private void SelectRoom(Room room)
        {
            if (room == null) return;

            SelectedRoom = room;
            IsRoomsVisible = false;
            IsCustomerFormVisible = false;
            IsSearchCustomerVisible = true;
            IsCustomerFoundVisible = false;
            IsAddNewCustomerVisible = false;
        }

        private bool IsValidPhoneNumber(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false; // Không cho phép số điện thoại trống
            // Kiểm tra: đúng 10 chữ số, bắt đầu bằng 0, chỉ chứa số
            return Regex.IsMatch(phone, @"^0[0-9]{9}$");
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false; // Không cho phép email trống
            try
            {
                var addr = new MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void SendBookingConfirmationEmail(string customerName, string customerEmail, string roomNumber, string checkInTime, string checkOutTime)
        {
            try
            {
                var fromAddress = new MailAddress("dinhthingochan2004@gmail.com", "Hotel Management");
                var toAddress = new MailAddress(customerEmail, customerName);
                const string fromPassword = "idyu qkvh fstw pssg"; // Thay bằng App Password của Gmail
                const string subject = "Xác nhận đặt phòng thành công";

                string body = $@"Kính gửi {customerName},

Cảm ơn bạn đã đặt phòng tại khách sạn của chúng tôi!
Dưới đây là chi tiết đặt phòng của bạn:
- Phòng: {roomNumber}
- Thời gian nhận phòng: {checkInTime}
- Thời gian trả phòng (dự kiến): {checkOutTime}

Nếu bạn có bất kỳ câu hỏi nào, vui lòng liên hệ với chúng tôi qua email hoặc số điện thoại.

Trân trọng,
Hotel Management";

                var smtp = new SmtpClient
                {
                    Host = "smtp.gmail.com",
                    Port = 587,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
                };

                using (var message = new MailMessage(fromAddress, toAddress)
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = false
                })
                {
                    smtp.Send(message);
                }

                MessageBox.Show("Email xác nhận đã được gửi đến khách hàng!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi gửi email: {ex.Message}");
            }
        }

        private void ConfirmBooking()
        {
            if (SelectedRoom == null)
            {
                MessageBox.Show("Vui lòng chọn phòng.");
                return;
            }

            string nameToUse = CustomerName;
            string phoneToUse = CustomerPhone;
            string emailToUse = CustomerEmail;

            if (IsCustomerFoundVisible && !string.IsNullOrWhiteSpace(FoundCustomerPhone))
            {
                nameToUse = FoundCustomerName;
                phoneToUse = FoundCustomerPhone;
                emailToUse = FoundCustomerEmail;
            }

            if (string.IsNullOrWhiteSpace(nameToUse))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng.");
                return;
            }

            if (!IsValidPhoneNumber(phoneToUse))
            {
                MessageBox.Show("Số điện thoại phải bắt đầu bằng 0, chỉ chứa số, và đúng 10 chữ số!");
                return;
            }

            if (!IsValidEmail(emailToUse))
            {
                MessageBox.Show("Email không đúng định dạng! Vui lòng nhập email hợp lệ (ví dụ: example@domain.com).");
                return;
            }

            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    using (var transaction = conn.BeginTransaction())
                    {
                        int customerId = -1;

                        var checkCmd = new SQLiteCommand("SELECT id, email FROM Customers WHERE phone = @phone", conn);
                        checkCmd.Parameters.AddWithValue("@phone", phoneToUse);
                        using (var reader = checkCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                customerId = reader.GetInt32(0);
                                emailToUse = reader.IsDBNull(1) ? emailToUse : reader.GetString(1);
                            }
                        }

                        if (customerId == -1)
                        {
                            var insertCustomer = new SQLiteCommand("INSERT INTO Customers (name, phone, email, address) VALUES (@name, @phone, @email, @address); SELECT last_insert_rowid();", conn);
                            insertCustomer.Parameters.AddWithValue("@name", nameToUse);
                            insertCustomer.Parameters.AddWithValue("@phone", phoneToUse);
                            insertCustomer.Parameters.AddWithValue("@email", emailToUse);
                            insertCustomer.Parameters.AddWithValue("@address", CustomerAddress);
                            customerId = Convert.ToInt32(insertCustomer.ExecuteScalar());
                        }
                        else if (!string.IsNullOrWhiteSpace(emailToUse))
                        {
                            var updateCustomer = new SQLiteCommand("UPDATE Customers SET email = @email WHERE id = @id", conn);
                            updateCustomer.Parameters.AddWithValue("@email", emailToUse);
                            updateCustomer.Parameters.AddWithValue("@id", customerId);
                            updateCustomer.ExecuteNonQuery();
                        }

                        var insertBooking = new SQLiteCommand("INSERT INTO Bookings (customer_id, room_id, checkin_time, checkout_time) VALUES (@customer_id, @room_id, @checkin_time, @checkout_time)", conn);
                        insertBooking.Parameters.AddWithValue("@customer_id", customerId);
                        insertBooking.Parameters.AddWithValue("@room_id", SelectedRoom.RoomId);
                        insertBooking.Parameters.AddWithValue("@checkin_time", string.IsNullOrWhiteSpace(CheckInTime) ? DateTime.Now.ToString("yyyy-MM-dd HH:mm") : CheckInTime);
                        insertBooking.Parameters.AddWithValue("@checkout_time", string.IsNullOrWhiteSpace(CheckOutTime) ? null : CheckOutTime);

                        insertBooking.ExecuteNonQuery();

                        var updateRoom = new SQLiteCommand("UPDATE Rooms SET status = 'booked' WHERE id = @room_id", conn);
                        updateRoom.Parameters.AddWithValue("@room_id", SelectedRoom.RoomId);
                        updateRoom.ExecuteNonQuery();

                        transaction.Commit();
                    }
                }

                // Gửi email xác nhận
                SendBookingConfirmationEmail(nameToUse, emailToUse, SelectedRoom.RoomNumber, CheckInTime, CheckOutTime);

                // Cập nhật chi tiết đặt phòng
                BookingDetailCustomerName = nameToUse;
                BookingDetailPhone = phoneToUse;
                BookingDetailEmail = emailToUse;
                BookingDetailRoom = SelectedRoom?.RoomNumber;
                BookingDetailCheckIn = CheckInTime;
                BookingDetailCheckOut = CheckOutTime;
                IsBookingDetailVisible = true;

                // Reset form
                CustomerName = CustomerPhone = CustomerEmail = CustomerAddress = string.Empty;
                SelectedRoom = null;
                IsCustomerFormVisible = false;
                IsCustomerFoundVisible = false;
                IsSearchCustomerVisible = false;
                IsAddNewCustomerVisible = false;

                LoadAvailableRooms();

                OnPropertyChanged(nameof(CustomerName));
                OnPropertyChanged(nameof(CustomerPhone));
                OnPropertyChanged(nameof(CustomerEmail));
                OnPropertyChanged(nameof(CustomerAddress));
                OnPropertyChanged(nameof(BookingDetailCustomerName));
                OnPropertyChanged(nameof(BookingDetailPhone));
                OnPropertyChanged(nameof(BookingDetailEmail));
                OnPropertyChanged(nameof(BookingDetailRoom));
                OnPropertyChanged(nameof(BookingDetailCheckIn));
                OnPropertyChanged(nameof(BookingDetailCheckOut));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi đặt phòng: {ex.Message}");
            }
        }

        private void SearchCustomer()
        {
            if (string.IsNullOrWhiteSpace(CustomerPhone))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại.");
                return;
            }

            if (!IsValidPhoneNumber(CustomerPhone))
            {
                MessageBox.Show("Số điện thoại phải bắt đầu bằng 0, chỉ chứa số, và đúng 10 chữ số!");
                return;
            }

            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new SQLiteCommand("SELECT name, phone, email FROM Customers WHERE phone = @phone", conn);
                    cmd.Parameters.AddWithValue("@phone", CustomerPhone);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            FoundCustomerName = reader.GetString(0);
                            FoundCustomerPhone = reader.GetString(1);
                            FoundCustomerEmail = reader.IsDBNull(2) ? string.Empty : reader.GetString(2);
                            IsCustomerFoundVisible = true;
                            IsAddNewCustomerVisible = false;
                        }
                        else
                        {
                            FoundCustomerName = FoundCustomerPhone = FoundCustomerEmail = string.Empty;
                            IsCustomerFoundVisible = false;
                            IsAddNewCustomerVisible = true;
                            IsCustomerFormVisible = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm khách hàng: {ex.Message}");
            }

            IsSearchCustomerVisible = false;
        }

        private void AddNewCustomer()
        {
            if (string.IsNullOrWhiteSpace(CustomerName))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng.");
                return;
            }

            if (!IsValidPhoneNumber(CustomerPhone))
            {
                MessageBox.Show("Số điện thoại phải bắt đầu bằng 0, chỉ chứa số, và đúng 10 chữ số!");
                return;
            }

            if (!IsValidEmail(CustomerEmail))
            {
                MessageBox.Show("Email không đúng định dạng! Vui lòng nhập email hợp lệ (ví dụ: example@domain.com).");
                return;
            }

            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new SQLiteCommand("INSERT INTO Customers (name, phone, email, address) VALUES (@name, @phone, @email, @address)", conn);
                    cmd.Parameters.AddWithValue("@name", CustomerName);
                    cmd.Parameters.AddWithValue("@phone", CustomerPhone);
                    cmd.Parameters.AddWithValue("@email", CustomerEmail);
                    cmd.Parameters.AddWithValue("@address", CustomerAddress ?? (object)DBNull.Value);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Thêm khách hàng thành công!");
                    OnPropertyChanged(nameof(CustomerName));
                    OnPropertyChanged(nameof(CustomerPhone));
                    OnPropertyChanged(nameof(CustomerEmail));
                    OnPropertyChanged(nameof(CustomerAddress));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm khách hàng: {ex.Message}");
            }
        }

        private void AddCustomerAndBookRoom()
        {
            if (string.IsNullOrWhiteSpace(CustomerName))
            {
                MessageBox.Show("Vui lòng nhập tên khách hàng.");
                return;
            }

            if (!IsValidPhoneNumber(CustomerPhone))
            {
                MessageBox.Show("Số điện thoại phải bắt đầu bằng 0, chỉ chứa số, và đúng 10 chữ số!");
                return;
            }

            if (!IsValidEmail(CustomerEmail))
            {
                MessageBox.Show("Email không đúng định dạng! Vui lòng nhập email hợp lệ!");
                return;
            }

            AddNewCustomer();
            ConfirmBooking();
        }

        private void PrintBookingDetail()
        {
            PrintDialog printDialog = new PrintDialog();
            if (printDialog.ShowDialog() == true)
            {
                FlowDocument doc = new FlowDocument();
                doc.Blocks.Add(new Paragraph(new Run("Chi tiết nghiệm đặt phòng")) { FontWeight = FontWeights.Bold, FontSize = 16 });
                doc.Blocks.Add(new Paragraph(new Run($"Tên khách hàng: {BookingDetailCustomerName}")));
                doc.Blocks.Add(new Paragraph(new Run($"Số điện thoại: {BookingDetailPhone}")));
                doc.Blocks.Add(new Paragraph(new Run($"Email: {BookingDetailEmail}")));
                doc.Blocks.Add(new Paragraph(new Run($"Phòng: {BookingDetailRoom}")));
                doc.Blocks.Add(new Paragraph(new Run($"Nhận phòng: {BookingDetailCheckIn}")));
                doc.Blocks.Add(new Paragraph(new Run($"Trả phòng: {BookingDetailCheckOut}")));

                IDocumentPaginatorSource idpSource = doc;
                printDialog.PrintDocument(idpSource.DocumentPaginator, "In chi tiết đặt phòng");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}