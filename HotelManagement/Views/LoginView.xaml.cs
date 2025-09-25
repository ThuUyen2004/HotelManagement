using System;
using System.Data.SQLite;
using System.Windows;
using System.Windows.Media.Imaging;
using HotelManagement.Views; // Giả sử MainWindow nằm trong đây
using WpfAnimatedGif;

namespace HotelManagement.Views
{
    public partial class LoginView : Window
    {
        public LoginView()
        {
            InitializeComponent();
            this.Icon = BitmapFrame.Create(new Uri("pack://application:,,,/img/ks.ico"));
            var imageUri = new Uri("pack://application:,,,/img/login.gif");
            var image = new BitmapImage(imageUri);
            ImageBehavior.SetAnimatedSource(AnimatedImage, image);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text.Trim();
            string password = PasswordBox.Password.Trim();

            string role = GetUserRole(username, password);

            if (role == "admin" || role == "receptionist")
            {
                // Mở MainWindow và truyền role
                MainWindow mainView = new MainWindow(role);
                mainView.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Lỗi đăng nhập", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetUserRole(string username, string password)
        {
            string connectionString = "Data Source=hotel.db;Version=3;";
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT role FROM Users WHERE username = @username AND password = @password";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password", password);

                    var result = command.ExecuteScalar();
                    return result?.ToString(); // "admin" / "receptionist" / null
                }
            }
        }
    }
}
