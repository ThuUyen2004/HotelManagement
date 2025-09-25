using HotelManagement.Models;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.SQLite;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using HotelManagement.Views;

namespace HotelManagement.ViewModels
{
    public class CheckoutViewModel : INotifyPropertyChanged
    {
        private readonly string connectionString = $"Data Source={System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hotel.db")};Version=3;";

        // Collections
        public ObservableCollection<Room> BookedRooms { get; } = new ObservableCollection<Room>();
        public ObservableCollection<Room> FilteredBookedRooms { get; } = new ObservableCollection<Room>();
        public ObservableCollection<string> PricingModes { get; } = new ObservableCollection<string> { "Giờ", "Ngày" };
        public ObservableCollection<SurchargeItem> SurchargeItems { get; } = new ObservableCollection<SurchargeItem>();
        public ObservableCollection<int> DiscountPercentList { get; } = new ObservableCollection<int> { 0, 5, 10, 15, 20, 25, 30, 50 };
        public ObservableCollection<string> PaymentMethods { get; } = new ObservableCollection<string> { "Tiền mặt", "Ngân hàng" };

        // Commands
        public ICommand ToggleCheckoutCommand { get; }
        public ICommand CheckoutRoomCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand ConfirmCheckoutCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand PrintInvoiceCommand { get; }

        private bool _isPaymentConfirmed;

        public CheckoutViewModel()
        {
            ToggleCheckoutCommand = new RelayCommand(_ => ShowCheckoutAsync());
            CheckoutRoomCommand = new RelayCommand(param => ShowCheckoutDetailAsync(param as Room));
            RefreshCommand = new RelayCommand(_ => RefreshDataAsync());
            ConfirmCheckoutCommand = new RelayCommand(_ => CompleteCheckout());
            CancelCommand = new RelayCommand(_ => CancelEdit());
            PrintInvoiceCommand = new RelayCommand(_ => PrintInvoiceDetail());

            ActualCheckOutTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            SelectedSurcharge = new SurchargeItem { Id = 0, Name = "Không phụ phí", Amount = 0 };
            DiscountPercent = 0;
            SelectedPaymentMethod = PaymentMethods[0]; // Đặt mặc định là "Tiền mặt"

            // Subscribe to SearchText changes
            PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(SearchText))
                {
                    UpdateFilteredRooms();
                }
            };
        }

        private void UpdateFilteredRooms()
        {
            FilteredBookedRooms.Clear();
            var searchText = SearchText?.ToLower() ?? "";
            var filtered = string.IsNullOrEmpty(searchText)
                ? BookedRooms
                : BookedRooms.Where(r =>
                    r.RoomNumber.ToLower().Contains(searchText) ||
                    r.Name.ToLower().Contains(searchText));

            foreach (var room in filtered)
            {
                FilteredBookedRooms.Add(room);
            }
        }

        private void PrintInvoiceDetail()
        {
            PrintDialog printDialog = new PrintDialog();
            if (printDialog.ShowDialog() == true)
            {
                FlowDocument doc = new FlowDocument();
                doc.Blocks.Add(new Paragraph(new Run("Chi tiết hóa đơn")) { FontWeight = FontWeights.Bold, FontSize = 16 });
                doc.Blocks.Add(new Paragraph(new Run($"Tên khách hàng: {FoundCustomerName}")));
                doc.Blocks.Add(new Paragraph(new Run($"Số điện thoại: {FoundCustomerPhone}")));
                doc.Blocks.Add(new Paragraph(new Run($"Phòng: {EditedRoom?.RoomNumber} ({RoomType})")));
                doc.Blocks.Add(new Paragraph(new Run($"Thời gian nhận phòng: {CheckInTime}")));
                doc.Blocks.Add(new Paragraph(new Run($"Thời gian trả phòng: {ActualCheckOutTime}")));
                doc.Blocks.Add(new Paragraph(new Run($"Phương thức thanh toán: {CurrentInvoice?.PaymentMethod ?? "N/A"}")));
                doc.Blocks.Add(new Paragraph(new Run($"Tiền phòng: {CalculatedBasePrice:N0}")));
                doc.Blocks.Add(new Paragraph(new Run($"Phụ phí: {CalculatedSurcharge:N0}")));
                doc.Blocks.Add(new Paragraph(new Run($"Giảm giá: {AppliedDiscount:N0}")));
                doc.Blocks.Add(new Paragraph(new Run($"Tổng tiền: {CalculatedTotalAmount:N0}")));

                IDocumentPaginatorSource idpSource = doc;
                printDialog.PrintDocument(idpSource.DocumentPaginator, "In chi tiết hóa đơn");
            }
        }

        private async void RefreshDataAsync()
        {
            try
            {
                await LoadBookedRoomsAsync();
                await LoadSurchargeItemsAsync();
                UpdateFilteredRooms();
                if (EditedRoom != null)
                {
                    await ShowCheckoutDetailAsync(EditedRoom);
                }
                MessageBox.Show("Dữ liệu đã được cập nhật thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật dữ liệu: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public async Task ShowCheckoutAsync()
        {
            IsCheckoutVisible = true;
            IsCustomerFoundVisible = false;
            IsCheckoutDetailVisible = false;

            await LoadBookedRoomsAsync();
            await LoadSurchargeItemsAsync();
            UpdateFilteredRooms();
        }

        private async Task LoadBookedRoomsAsync()
        {
            BookedRooms.Clear();
            FilteredBookedRooms.Clear();

            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    await conn.OpenAsync();
                    var cmd = new SQLiteCommand(@"
                        SELECT r.id, r.room_number, r.status, rt.name AS room_type, c.name AS customer_name
                        FROM (
                            SELECT room_id, MAX(id) AS max_booking_id
                            FROM Bookings
                            WHERE status IN ('booked', 'checked_in')
                            GROUP BY room_id
                        ) latest_bookings
                        JOIN Bookings b ON b.id = latest_bookings.max_booking_id
                        JOIN Rooms r ON r.id = b.room_id
                        JOIN RoomTypes rt ON r.type_id = rt.id
                        JOIN Customers c ON b.customer_id = c.id
                        WHERE r.status = 'booked'
                        ", conn);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var room = new Room
                            {
                                RoomId = reader.GetInt32(0),
                                RoomNumber = reader.GetString(1),
                                Status = "Đã đặt",
                                RoomType = reader.GetString(3),
                                Name = reader.GetString(4)
                            };
                            BookedRooms.Add(room);
                            FilteredBookedRooms.Add(room); // Initialize filtered list
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách phòng đã đặt: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task LoadSurchargeItemsAsync()
        {
            SurchargeItems.Clear();

            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    await conn.OpenAsync();
                    using (var cmd = new SQLiteCommand("SELECT id, name, amount FROM SurchargeItems", conn))
                    {
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                SurchargeItems.Add(new SurchargeItem
                                {
                                    Id = reader.GetInt32(0),
                                    Name = reader.GetString(1),
                                    Amount = reader.GetDouble(2)
                                });
                            }
                        }
                    }
                    SurchargeItems.Insert(0, new SurchargeItem { Id = 0, Name = "Không phụ phí", Amount = 0 });
                    SelectedSurcharge = SurchargeItems[0];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải phụ phí: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public async Task ShowCheckoutDetailAsync(Room room)
        {
            if (room == null) return;

            EditedRoom = room;
            SelectedPricingMode = "Giờ";
            RoomType = room.RoomType;
            DiscountPercent = 0;
            SelectedPaymentMethod = PaymentMethods[0]; // Đặt lại phương thức thanh toán mặc định

            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    await conn.OpenAsync();

                    // Fetch booking and customer details
                    var cmd = new SQLiteCommand(@"
                        SELECT b.id, b.checkin_time, b.checkout_time, c.phone, c.name
                        FROM Bookings b
                        JOIN Customers c ON b.customer_id = c.id
                        WHERE b.room_id = @RoomId
                            AND b.status IN ('booked', 'checked_in')
                        ORDER BY b.id DESC
                        LIMIT 1;
                        ", conn);
                    cmd.Parameters.AddWithValue("@RoomId", room.RoomId);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            CurrentBooking = new Booking { Id = reader.GetInt32(0) };
                            CheckInTime = reader.GetString(1);
                            CheckOutTime = reader.GetString(2);
                            FoundCustomerPhone = reader.GetString(3);
                            FoundCustomerName = reader.GetString(4);
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy thông tin đặt phòng.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                    }

                    // Fetch room pricing
                    var priceCmd = new SQLiteCommand(@"
                        SELECT rt.price_hour, rt.price_day 
                        FROM RoomTypes rt
                        JOIN Rooms r ON r.type_id = rt.id
                        WHERE r.id = @RoomId;
                        ", conn);
                    priceCmd.Parameters.AddWithValue("@RoomId", room.RoomId);

                    using (var priceReader = await priceCmd.ExecuteReaderAsync())
                    {
                        if (await priceReader.ReadAsync())
                        {
                            PricePerHour = priceReader.GetDouble(0);
                            PricePerDay = priceReader.GetDouble(1);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lấy thông tin trả phòng: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            CalculateStayDurationDisplay();
            CalculateTotalEstimatedAmount();

            IsCheckoutVisible = false;
            IsCustomerFoundVisible = true;
            IsCheckoutDetailVisible = false;
        }

        private async void CompleteCheckout()
        {
            if (EditedRoom == null || CurrentBooking == null)
            {
                MessageBox.Show("Chưa chọn phòng hoặc booking để trả phòng.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (string.IsNullOrEmpty(SelectedPaymentMethod))
            {
                MessageBox.Show("Vui lòng chọn phương thức thanh toán.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                DateTime now = DateTime.Now;

                using (var conn = new SQLiteConnection(connectionString))
                {
                    await conn.OpenAsync();

                    // Calculate invoice details
                    CalculateTotalEstimatedAmount();
                    CalculatedBasePrice = SelectedPricingMode == "Giờ"
                        ? Math.Ceiling((DateTime.Parse(ActualCheckOutTime) - DateTime.Parse(CheckInTime)).TotalHours) * PricePerHour
                        : Math.Ceiling((DateTime.Parse(ActualCheckOutTime) - DateTime.Parse(CheckInTime)).TotalDays) * PricePerDay;
                    CalculatedSurcharge = SelectedSurcharge?.Amount ?? 0;
                    AppliedDiscount = DiscountAmount;
                    CalculatedTotalAmount = TotalEstimatedAmount;

                    // Create invoice
                    Invoice invoice = new Invoice
                    {
                        BookingId = CurrentBooking.Id,
                        InvoiceDate = now.ToString("yyyy-MM-dd HH:mm:ss"),
                        BasePrice = CalculatedBasePrice,
                        Surcharge = CalculatedSurcharge,
                        Discount = AppliedDiscount,
                        TotalAmount = CalculatedTotalAmount,
                        IssuedBy = 1, // Replace with actual user ID from authentication
                        PaymentMethod = SelectedPaymentMethod
                    };

                    // Save invoice to database
                    SaveInvoiceToDatabase(invoice);

                    if (SelectedPaymentMethod == "Ngân hàng")
                    {
                        // Show bank payment window
                        _isPaymentConfirmed = false;

                        var bankPaymentViewModel = new BankPaymentViewModel(
                            TotalEstimatedAmount,
                            invoice.Id,
                            () => { _isPaymentConfirmed = true; FinalizeCheckout(conn, now, invoice); },
                            () => { _isPaymentConfirmed = false; CancelEdit(); }
                        );

                        var bankPaymentWindow = new BankPaymentWindow(bankPaymentViewModel);
                        bankPaymentWindow.ShowDialog();

                        if (!_isPaymentConfirmed)
                        {
                            return; // User cancelled payment
                        }
                    }
                    else if (SelectedPaymentMethod == "Tiền mặt")
                    {
                        // For cash payment, finalize checkout and show confirmation
                        FinalizeCheckout(conn, now, invoice);
                        CurrentInvoice = invoice;
                        MessageBox.Show("Thanh toán tiền mặt và trả phòng thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                    }

                    // Update UI
                    ActualCheckOutTime = now.ToString("yyyy-MM-dd HH:mm:ss");
                    await LoadBookedRoomsAsync();
                    UpdateFilteredRooms();
                    IsCheckoutVisible = false;
                    IsCustomerFoundVisible = false;
                    IsCheckoutDetailVisible = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi hoàn tất trả phòng: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void FinalizeCheckout(SQLiteConnection conn, DateTime now, Invoice invoice)
        {
            // Save surcharge to InvoiceSurcharges if applicable
            if (SelectedSurcharge?.Id > 0)
            {
                var surchargeCmd = new SQLiteCommand(@"
                    INSERT INTO InvoiceSurcharges (invoice_id, surcharge_item_id)
                    VALUES (@InvoiceId, @SurchargeItemId);
                    ", conn);
                surchargeCmd.Parameters.AddWithValue("@InvoiceId", invoice.Id);
                surchargeCmd.Parameters.AddWithValue("@SurchargeItemId", SelectedSurcharge.Id);
                await surchargeCmd.ExecuteNonQueryAsync();
            }

            // Update booking status
            var updateBookingCmd = new SQLiteCommand(@"
                UPDATE Bookings
                SET actual_checkout_time = @ActualCheckOutTime,
                    status = 'checked_out'
                WHERE id = @BookingId;
                ", conn);
            updateBookingCmd.Parameters.AddWithValue("@ActualCheckOutTime", now.ToString("yyyy-MM-dd HH:mm:ss"));
            updateBookingCmd.Parameters.AddWithValue("@BookingId", CurrentBooking.Id);
            await updateBookingCmd.ExecuteNonQueryAsync();

            // Update room status
            var updateRoomCmd = new SQLiteCommand(@"
                UPDATE Rooms
                SET status = 'available'
                WHERE id = @RoomId;
                ", conn);
            updateRoomCmd.Parameters.AddWithValue("@RoomId", EditedRoom.RoomId);
            await updateRoomCmd.ExecuteNonQueryAsync();
        }

        private void SaveInvoiceToDatabase(Invoice invoice)
        {
            using (var conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string insert = @"INSERT INTO Invoices (booking_id, invoice_date, base_price, surcharge, discount, total_amount, issued_by, payment_method) 
                                 VALUES (@BookingId, @InvoiceDate, @BasePrice, @Surcharge, @Discount, @TotalAmount, @IssuedBy, @PaymentMethod);
                                 SELECT last_insert_rowid();";

                using (var cmd = new SQLiteCommand(insert, conn))
                {
                    cmd.Parameters.AddWithValue("@BookingId", invoice.BookingId);
                    cmd.Parameters.AddWithValue("@InvoiceDate", invoice.InvoiceDate);
                    cmd.Parameters.AddWithValue("@BasePrice", invoice.BasePrice);
                    cmd.Parameters.AddWithValue("@Surcharge", invoice.Surcharge);
                    cmd.Parameters.AddWithValue("@Discount", invoice.Discount);
                    cmd.Parameters.AddWithValue("@TotalAmount", invoice.TotalAmount);
                    cmd.Parameters.AddWithValue("@IssuedBy", invoice.IssuedBy);
                    cmd.Parameters.AddWithValue("@PaymentMethod", invoice.PaymentMethod ?? "Tiền mặt");

                    invoice.Id = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        private void CancelEdit()
        {
            IsCustomerFoundVisible = false;
            IsCheckoutVisible = true;
            IsCheckoutDetailVisible = false;
            EditedRoom = null;
            CurrentBooking = null;
            FoundCustomerName = string.Empty;
            FoundCustomerPhone = string.Empty;
            CheckInTime = string.Empty;
            CheckOutTime = string.Empty;
            ActualCheckOutTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            StayDurationDisplay = string.Empty;
            TotalEstimatedAmount = 0;
            DiscountPercent = 0;
            DiscountAmount = 0;
            SelectedSurcharge = SurchargeItems.Count > 0 ? SurchargeItems[0] : null;
            SelectedPaymentMethod = PaymentMethods[0]; // Đặt lại phương thức thanh toán mặc định
            CurrentInvoice = null;
            CalculatedBasePrice = 0;
            CalculatedSurcharge = 0;
            AppliedDiscount = 0;
            CalculatedTotalAmount = 0;
            SearchText = string.Empty; // Reset search text
        }

        // Properties
        private bool _isCheckoutVisible;
        public bool IsCheckoutVisible
        {
            get => _isCheckoutVisible;
            set { _isCheckoutVisible = value; OnPropertyChanged(); }
        }

        private bool _isCustomerFoundVisible;
        public bool IsCustomerFoundVisible
        {
            get => _isCustomerFoundVisible;
            set { _isCustomerFoundVisible = value; OnPropertyChanged(); }
        }

        private bool _isCheckoutDetailVisible;
        public bool IsCheckoutDetailVisible
        {
            get => _isCheckoutDetailVisible;
            set { _isCheckoutDetailVisible = value; OnPropertyChanged(); }
        }

        private Room _editedRoom;
        public Room EditedRoom
        {
            get => _editedRoom;
            set { _editedRoom = value; OnPropertyChanged(); }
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

        private string _checkInTime;
        public string CheckInTime
        {
            get => _checkInTime;
            set
            {
                _checkInTime = value;
                OnPropertyChanged();
                CalculateStayDurationDisplay();
                CalculateTotalEstimatedAmount();
            }
        }

        private string _actualCheckOutTime;
        public string ActualCheckOutTime
        {
            get => _actualCheckOutTime;
            set
            {
                if (_actualCheckOutTime != value)
                {
                    _actualCheckOutTime = value;
                    OnPropertyChanged();
                    CalculateStayDurationDisplay();
                    CalculateTotalEstimatedAmount();
                }
            }
        }

        private string _checkOutTime;
        public string CheckOutTime
        {
            get => _checkOutTime;
            set { _checkOutTime = value; OnPropertyChanged(); }
        }

        private double _pricePerHour;
        public double PricePerHour
        {
            get => _pricePerHour;
            set
            {
                _pricePerHour = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DisplayedPrice));
                CalculateTotalEstimatedAmount();
            }
        }

        private double _pricePerDay;
        public double PricePerDay
        {
            get => _pricePerDay;
            set
            {
                _pricePerDay = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DisplayedPrice));
                CalculateTotalEstimatedAmount();
            }
        }

        private string _selectedPricingMode = "Giờ";
        public string SelectedPricingMode
        {
            get => _selectedPricingMode;
            set
            {
                if (_selectedPricingMode != value)
                {
                    _selectedPricingMode = value;
                    OnPropertyChanged();
                    CalculateStayDurationDisplay();
                    CalculateTotalEstimatedAmount();
                    DisplayedPrice = _selectedPricingMode == "Giờ" ? PricePerHour.ToString("N0") : PricePerDay.ToString("N0");
                }
            }
        }

        private string _roomType;
        public string RoomType
        {
            get => _roomType;
            set { _roomType = value; OnPropertyChanged(); }
        }

        private string _displayedPrice;
        public string DisplayedPrice
        {
            get => _displayedPrice;
            set { _displayedPrice = value; OnPropertyChanged(); }
        }

        private SurchargeItem _selectedSurcharge;
        public SurchargeItem SelectedSurcharge
        {
            get => _selectedSurcharge;
            set
            {
                if (_selectedSurcharge != value)
                {
                    _selectedSurcharge = value;
                    OnPropertyChanged();
                    CalculateTotalEstimatedAmount();
                }
            }
        }

        private string _stayDurationDisplay;
        public string StayDurationDisplay
        {
            get => _stayDurationDisplay;
            set
            {
                if (_stayDurationDisplay != value)
                {
                    _stayDurationDisplay = value;
                    OnPropertyChanged();
                }
            }
        }

        private int _discountPercent;
        public int DiscountPercent
        {
            get => _discountPercent;
            set
            {
                if (_discountPercent != value)
                {
                    _discountPercent = value;
                    OnPropertyChanged();
                    CalculateTotalEstimatedAmount();
                }
            }
        }

        private double _discountAmount;
        public double DiscountAmount
        {
            get => _discountAmount;
            set
            {
                if (_discountAmount != value)
                {
                    _discountAmount = value;
                    OnPropertyChanged();
                }
            }
        }

        private double _totalEstimatedAmount;
        public double TotalEstimatedAmount
        {
            get => _totalEstimatedAmount;
            set
            {
                if (_totalEstimatedAmount != value)
                {
                    _totalEstimatedAmount = value;
                    OnPropertyChanged();
                }
            }
        }

        private Invoice _currentInvoice;
        public Invoice CurrentInvoice
        {
            get => _currentInvoice;
            set
            {
                _currentInvoice = value;
                OnPropertyChanged();
            }
        }

        private Booking _currentBooking;
        public Booking CurrentBooking
        {
            get => _currentBooking;
            set { _currentBooking = value; OnPropertyChanged(); }
        }

        private double _calculatedBasePrice;
        public double CalculatedBasePrice
        {
            get => _calculatedBasePrice;
            set { _calculatedBasePrice = value; OnPropertyChanged(); }
        }

        private double _calculatedSurcharge;
        public double CalculatedSurcharge
        {
            get => _calculatedSurcharge;
            set { _calculatedSurcharge = value; OnPropertyChanged(); }
        }

        private double _appliedDiscount;
        public double AppliedDiscount
        {
            get => _appliedDiscount;
            set { _appliedDiscount = value; OnPropertyChanged(); }
        }

        private double _calculatedTotalAmount;
        public double CalculatedTotalAmount
        {
            get => _calculatedTotalAmount;
            set { _calculatedTotalAmount = value; OnPropertyChanged(); }
        }

        private object _currentUser;
        public object CurrentUser
        {
            get => _currentUser;
            set { _currentUser = value; OnPropertyChanged(); }
        }

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText != value)
                {
                    _searchText = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _selectedPaymentMethod;
        public string SelectedPaymentMethod
        {
            get => _selectedPaymentMethod;
            set
            {
                if (_selectedPaymentMethod != value)
                {
                    _selectedPaymentMethod = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private void CalculateStayDurationDisplay()
        {
            try
            {
                if (string.IsNullOrEmpty(CheckInTime)) return;

                if (!DateTime.TryParse(CheckInTime, out DateTime checkIn)) return;

                DateTime checkOut = DateTime.Now;
                if (!string.IsNullOrEmpty(ActualCheckOutTime) && DateTime.TryParse(ActualCheckOutTime, out DateTime parsedCheckOut))
                {
                    checkOut = parsedCheckOut;
                }

                TimeSpan duration = checkOut - checkIn;

                if (SelectedPricingMode == "Giờ")
                {
                    StayDurationDisplay = $"Thời gian lưu trú: {(int)duration.TotalHours} giờ";
                }
                else
                {
                    int days = (int)Math.Ceiling(duration.TotalDays);
                    StayDurationDisplay = $"Thời gian lưu trú: {days} ngày";
                }
            }
            catch
            {
                StayDurationDisplay = "";
            }
        }

        private void CalculateTotalEstimatedAmount()
        {
            try
            {
                if (EditedRoom == null || string.IsNullOrEmpty(CheckInTime)) return;

                if (!DateTime.TryParse(CheckInTime, out DateTime checkIn)) return;

                DateTime checkOut = DateTime.Now;
                if (!string.IsNullOrEmpty(ActualCheckOutTime) && DateTime.TryParse(ActualCheckOutTime, out DateTime parsedCheckOut))
                {
                    checkOut = parsedCheckOut;
                }

                if (checkOut < checkIn) return;

                TimeSpan duration = checkOut - checkIn;
                double baseAmount = 0;

                if (SelectedPricingMode == "Giờ")
                {
                    baseAmount = Math.Ceiling(duration.TotalHours) * PricePerHour;
                }
                else
                {
                    baseAmount = Math.Ceiling(duration.TotalDays) * PricePerDay;
                }

                double surchargeAmount = SelectedSurcharge?.Amount ?? 0;
                DiscountAmount = baseAmount * DiscountPercent / 100.0;
                double total = baseAmount + surchargeAmount - DiscountAmount;

                TotalEstimatedAmount = total < 0 ? 0 : total;
                DisplayedPrice = SelectedPricingMode == "Giờ" ? PricePerHour.ToString("N0") : PricePerDay.ToString("N0");
            }
            catch
            {
                TotalEstimatedAmount = 0;
                DiscountAmount = 0;
            }
        }
    }
}