using System;
using System.Windows;
using System.Windows.Threading;
using HotelManagement.ViewModels;

namespace HotelManagement.Views
{
    public partial class BankPaymentWindow : Window
    {
        public BankPaymentWindow(BankPaymentViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;

            // Thêm timer để tự động đóng cửa sổ sau khi xác nhận
            if (viewModel.IsPaymentConfirmed)
            {
                CloseWindowAfterDelay();
            }
        }

        private void CloseWindowAfterDelay()
        {
            DispatcherTimer timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(2) // Đợi 2 giây trước khi đóng
            };
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                this.Close();
            };
            timer.Start();
        }
    }
}