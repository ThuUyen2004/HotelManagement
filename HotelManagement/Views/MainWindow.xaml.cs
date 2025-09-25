using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using HotelManagement.ViewModels;
using HotelManagement.Views;

namespace HotelManagement.Views
{
    public partial class MainWindow : Window
    {
        private string _role;

        public MainWindow(string role)
        {
            InitializeComponent();
            _role = role;
            this.WindowState = WindowState.Maximized;

            // Gán lời chào nhỏ
            if (_role == "admin")
            {
                RoleGreeting.Text = "Xin chào Admin";
            }
            else if (_role == "receptionist")
            {
                RoleGreeting.Text = "Xin chào Nhân viên";
            }

            NavBar.NavigationItemClicked += OnNavigationItemClicked;
        }

        // Event handler for when a navigation item is clicked
        private void OnNavigationItemClicked(object sender, RoutedEventArgs e)
        {
            var selectedItem = sender as string;

            // Kiểm tra vai trò trước khi tải StatisticsView hoặc UserView
            if ((selectedItem == "Report" || selectedItem == "Employee") && _role != "admin")
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này!", "Lỗi truy cập", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Based on the 'selectedItem', load the corresponding view into the MainContent grid
            switch (selectedItem)
            {
                case "RoomType":
                    var roomTypeView = new RoomTypeView(_role);
                    MainContent.Children.Clear();
                    MainContent.Children.Add(roomTypeView);
                    break;
                case "Room":
                    var roomView = new RoomView(_role);
                    MainContent.Children.Clear();
                    MainContent.Children.Add(roomView);
                    break;
                case "Customer":
                    var customerView = new CustomerView(_role);
                    MainContent.Children.Clear();
                    MainContent.Children.Add(customerView);
                    break;
                case "Booking":
                    var bookingView = new BookingView();
                    MainContent.Children.Clear();
                    MainContent.Children.Add(bookingView);
                    break;
                case "Invoice":
                    var invoiceView = new InvoiceView();
                    MainContent.Children.Clear();
                    MainContent.Children.Add(invoiceView);
                    break;
                case "PhuThu":
                    var surchargeView = new SurchargeView(_role); // Pass role to SurchargeView
                    MainContent.Children.Clear();
                    MainContent.Children.Add(surchargeView);
                    break;
                case "Tra":
                    var checkoutView = new CheckoutView();
                    MainContent.Children.Clear();
                    MainContent.Children.Add(checkoutView);
                    break;
                case "Report":
                    var statisticsView = new StatisticsView();
                    MainContent.Children.Clear();
                    MainContent.Children.Add(statisticsView);
                    break;
                case "Employee":
                    var userView = new UserView();
                    MainContent.Children.Clear();
                    MainContent.Children.Add(userView);
                    break;
            }
        }

        private void LogoutButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                var login = new LoginView();
                login.Show();
                this.Close();
            }
        }
    }
}