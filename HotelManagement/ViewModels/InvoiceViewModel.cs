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
using HotelManagement.Models;

namespace HotelManagement.ViewModels
{
    public class InvoiceViewModel : INotifyPropertyChanged
    {
        private readonly string connectionString = $"Data Source={System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hotel.db")};Version=3;";

        // Collections
        public ObservableCollection<Invoice> Invoices { get; } = new ObservableCollection<Invoice>();
        public ObservableCollection<Invoice> FilteredInvoices { get; } = new ObservableCollection<Invoice>();

        // Commands
        public ICommand ViewInvoiceDetailsCommand { get; }
        public ICommand PrintInvoiceCommand { get; }
        public ICommand BackToListCommand { get; }

        public InvoiceViewModel()
        {
            ViewInvoiceDetailsCommand = new RelayCommand(param => ShowInvoiceDetailsAsync(param as Invoice));
            PrintInvoiceCommand = new RelayCommand(_ => PrintInvoiceDetail());
            BackToListCommand = new RelayCommand(_ => BackToList());
            IsInvoiceListVisible = true; // Ban đầu hiển thị danh sách
            LoadInvoicesAsync();
        }

        // Properties
        private Invoice _selectedInvoice;
        public Invoice SelectedInvoice
        {
            get => _selectedInvoice;
            set
            {
                _selectedInvoice = value;
                OnPropertyChanged();
            }
        }

        private bool _isInvoiceListVisible;
        public bool IsInvoiceListVisible
        {
            get => _isInvoiceListVisible;
            set
            {
                _isInvoiceListVisible = value;
                OnPropertyChanged();
            }
        }

        private bool _isInvoiceDetailsVisible;
        public bool IsInvoiceDetailsVisible
        {
            get => _isInvoiceDetailsVisible;
            set
            {
                _isInvoiceDetailsVisible = value;
                OnPropertyChanged();
            }
        }

        private string _searchText;
        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                FilterInvoices();
            }
        }

        private async void LoadInvoicesAsync()
        {
            Invoices.Clear();
            FilteredInvoices.Clear();
            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    await conn.OpenAsync();
                    var cmd = new SQLiteCommand(@"
                        SELECT i.id, i.booking_id, i.invoice_date, i.base_price, i.surcharge, i.discount, i.total_amount, i.issued_by,
                               i.payment_method,  -- Thêm cột payment_method
                               c.name AS customer_name, c.phone AS customer_phone,
                               r.room_number, rt.name AS room_type,
                               b.checkin_time, b.actual_checkout_time
                        FROM Invoices i
                        JOIN Bookings b ON i.booking_id = b.id
                        JOIN Customers c ON b.customer_id = c.id
                        JOIN Rooms r ON b.room_id = r.id
                        JOIN RoomTypes rt ON r.type_id = rt.id
                        ", conn);

                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var invoice = new Invoice
                            {
                                Id = reader.GetInt32(0),
                                BookingId = reader.GetInt32(1),
                                InvoiceDate = reader.GetString(2),
                                BasePrice = reader.IsDBNull(3) ? 0.0 : reader.GetDouble(3), // Xử lý NULL
                                Surcharge = reader.IsDBNull(4) ? 0.0 : reader.GetDouble(4), // Xử lý NULL
                                Discount = reader.IsDBNull(5) ? 0.0 : reader.GetDouble(5), // Xử lý NULL
                                TotalAmount = reader.IsDBNull(6) ? 0.0 : reader.GetDouble(6), // Xử lý NULL
                                IssuedBy = reader.GetInt32(7),
                                PaymentMethod = reader.IsDBNull(8) ? null : reader.GetString(8), // Xử lý NULL cho payment_method
                                CustomerName = reader.IsDBNull(9) ? "N/A" : reader.GetString(9),
                                CustomerPhone = reader.IsDBNull(10) ? "N/A" : reader.GetString(10),
                                RoomNumber = reader.IsDBNull(11) ? "N/A" : reader.GetString(11),
                                RoomType = reader.IsDBNull(12) ? "N/A" : reader.GetString(12),
                                CheckInTime = reader.IsDBNull(13) ? "N/A" : reader.GetString(13),
                                ActualCheckOutTime = reader.IsDBNull(14) ? null : reader.GetString(14)
                            };
                            Invoices.Add(invoice);
                            FilteredInvoices.Add(invoice);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách hóa đơn: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FilterInvoices()
        {
            FilteredInvoices.Clear();
            if (string.IsNullOrWhiteSpace(_searchText))
            {
                foreach (var invoice in Invoices)
                {
                    FilteredInvoices.Add(invoice);
                }
            }
            else
            {
                var lowerSearchText = _searchText.ToLower();
                foreach (var invoice in Invoices)
                {
                    if (invoice.Id.ToString().Contains(lowerSearchText) ||
                        invoice.CustomerName.ToLower().Contains(lowerSearchText) ||
                        invoice.CustomerPhone.Contains(lowerSearchText))
                    {
                        FilteredInvoices.Add(invoice);
                    }
                }
            }
        }

        private async Task ShowInvoiceDetailsAsync(Invoice invoice)
        {
            if (invoice == null) return;

            SelectedInvoice = invoice;
            IsInvoiceListVisible = false; // Ẩn danh sách
            IsInvoiceDetailsVisible = true; // Hiển thị chi tiết

            try
            {
                using (var conn = new SQLiteConnection(connectionString))
                {
                    await conn.OpenAsync();
                    var cmd = new SQLiteCommand(@"
                        SELECT si.name, si.amount
                        FROM InvoiceSurcharges isu
                        JOIN SurchargeItems si ON isu.surcharge_item_id = si.id
                        WHERE isu.invoice_id = @InvoiceId
                        ", conn);
                    cmd.Parameters.AddWithValue("@InvoiceId", invoice.Id);
                    using (var reader = await cmd.ExecuteReaderAsync()) { }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải chi tiết phụ phí: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                IsInvoiceListVisible = true; // Hiển thị lại danh sách nếu lỗi
                IsInvoiceDetailsVisible = false;
            }
        }

        private void PrintInvoiceDetail()
        {
            if (SelectedInvoice == null)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn để in.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            PrintDialog printDialog = new PrintDialog();
            if (printDialog.ShowDialog() == true)
            {
                FlowDocument doc = new FlowDocument();
                doc.Blocks.Add(new Paragraph(new Run("Chi tiết hóa đơn")) { FontWeight = FontWeights.Bold, FontSize = 16 });
                doc.Blocks.Add(new Paragraph(new Run($"Mã hóa đơn: {SelectedInvoice.Id}")));
                doc.Blocks.Add(new Paragraph(new Run($"Tên khách hàng: {SelectedInvoice.CustomerName}")));
                doc.Blocks.Add(new Paragraph(new Run($"Số điện thoại: {SelectedInvoice.CustomerPhone}")));
                doc.Blocks.Add(new Paragraph(new Run($"Phòng: {SelectedInvoice.RoomNumber} ({SelectedInvoice.RoomType})")));
                doc.Blocks.Add(new Paragraph(new Run($"Thời gian nhận phòng: {SelectedInvoice.CheckInTime}")));
                doc.Blocks.Add(new Paragraph(new Run($"Thời gian trả phòng: {SelectedInvoice.ActualCheckOutTime ?? "N/A"}")));
                doc.Blocks.Add(new Paragraph(new Run($"Phương thức chuyển khoản: {SelectedInvoice.PaymentMethod ?? "N/A"}")));
                doc.Blocks.Add(new Paragraph(new Run($"Tiền phòng: {SelectedInvoice.BasePrice:N0} VND")));
                doc.Blocks.Add(new Paragraph(new Run($"Phụ phí: {SelectedInvoice.Surcharge:N0} VND")));
                doc.Blocks.Add(new Paragraph(new Run($"Giảm giá: {SelectedInvoice.Discount:N0} VND")));
                doc.Blocks.Add(new Paragraph(new Run($"Tổng tiền: {SelectedInvoice.TotalAmount:N0} VND")));
                doc.Blocks.Add(new Paragraph(new Run($"Ngày hóa đơn: {SelectedInvoice.InvoiceDate}")));

                IDocumentPaginatorSource idpSource = doc;
                printDialog.PrintDocument(idpSource.DocumentPaginator, "In chi tiết hóa đơn");
            }
        }

        private void BackToList()
        {
            IsInvoiceListVisible = true; // Hiển thị danh sách
            IsInvoiceDetailsVisible = false; // Ẩn chi tiết
            SelectedInvoice = null; // Xóa lựa chọn
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public class Invoice : HotelManagement.Models.Invoice
    {
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string RoomNumber { get; set; }
        public string RoomType { get; set; }
        public string CheckInTime { get; set; }
        public string ActualCheckOutTime { get; set; }
    }
}