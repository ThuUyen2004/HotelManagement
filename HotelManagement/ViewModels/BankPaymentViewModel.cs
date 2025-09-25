using QRCoder; // Thêm để sử dụng QRCoder
using System;
using System.ComponentModel;
using System.Drawing; // Thêm để xử lý Bitmap
using System.IO; // Thêm để xử lý MemoryStream
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging; // Thêm để chuyển Bitmap thành BitmapImage
using System.Windows.Threading;

namespace HotelManagement.ViewModels
{
    public class BankPaymentViewModel : INotifyPropertyChanged
    {
        private double _totalAmount;
        private string _transactionContent;
        private readonly Action _onPaymentConfirmed;
        private readonly Action _onPaymentCancelled;
        private BitmapImage _qrCodeImage;
        private bool _isPaymentConfirmed;
        private Window _currentWindow;

        public BankPaymentViewModel(double totalAmount, int invoiceId, Action onPaymentConfirmed, Action onPaymentCancelled)
        {
            TotalAmount = totalAmount;
            TransactionContent = $"Thanh toán hóa đơn {invoiceId}";
            _onPaymentConfirmed = onPaymentConfirmed;
            _onPaymentCancelled = onPaymentCancelled;

            ConfirmPaymentCommand = new RelayCommand(_ => ConfirmPayment());
            CancelPaymentCommand = new RelayCommand(_ => CancelPayment());

            // Tạo mã QR khi khởi tạo (bình luận nếu dùng file tĩnh)
            // GenerateQrCode();
        }

        public double TotalAmount
        {
            get => _totalAmount;
            set { _totalAmount = value; OnPropertyChanged(); }
        }

        public string TransactionContent
        {
            get => _transactionContent;
            set { _transactionContent = value; OnPropertyChanged(); }
        }

        public BitmapImage QrCodeImage
        {
            get => _qrCodeImage;
            set { _qrCodeImage = value; OnPropertyChanged(); }
        }

        public bool IsPaymentConfirmed
        {
            get => _isPaymentConfirmed;
            set { _isPaymentConfirmed = value; OnPropertyChanged(); }
        }

        public ICommand ConfirmPaymentCommand { get; }
        public ICommand CancelPaymentCommand { get; }

        private void GenerateQrCode()
        {
            try
            {
                // Tạo nội dung mã QR
                string qrText = $"Account: 1234567890\nAmount: {TotalAmount:N0} VND\nContent: {TransactionContent}";

                // Sử dụng QRCoder để tạo mã QR
                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrText, QRCodeGenerator.ECCLevel.Q);
                QRCode qrCode = new QRCode(qrCodeData);
                using (Bitmap bitmap = qrCode.GetGraphic(10)) // Kích thước 10x
                {
                    using (MemoryStream memoryStream = new MemoryStream())
                    {
                        bitmap.Save(memoryStream, System.Drawing.Imaging.ImageFormat.Png);
                        memoryStream.Position = 0;
                        BitmapImage bitmapImage = new BitmapImage();
                        bitmapImage.BeginInit();
                        bitmapImage.StreamSource = memoryStream;
                        bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                        bitmapImage.EndInit();
                        QrCodeImage = bitmapImage;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tạo mã QR: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ConfirmPayment()
        {
            // Đặt cờ IsPaymentConfirmed thành true để hiển thị thông báo
            IsPaymentConfirmed = true;

            // Lấy cửa sổ hiện tại
            _currentWindow = Window.GetWindow(Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive));

            // Sử dụng DispatcherTimer để đóng cửa sổ sau 2 giây
            DispatcherTimer timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(2) // Đợi 2 giây
            };
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                _onPaymentConfirmed?.Invoke(); // Gọi hành động xác nhận
                _currentWindow?.Close(); // Đóng cửa sổ
            };
            timer.Start();
        }

        private void CancelPayment()
        {
            _onPaymentCancelled?.Invoke();
            (Window.GetWindow(Application.Current.MainWindow)?.FindName("BankPaymentWindow") as Window)?.Close();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}