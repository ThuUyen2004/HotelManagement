using System.Windows;
using System.Windows.Controls;

namespace HotelManagement.Views
{
    public partial class UserView : UserControl
    {
        public UserView()
        {
            InitializeComponent();
        }

        private void AddPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is ViewModels.UserViewModel vm && sender is PasswordBox pb)
            {
                vm.NewPassword = pb.Password;
            }
        }

        private void EditPasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is ViewModels.UserViewModel vm && sender is PasswordBox pb)
            {
                if (vm.EditedUser != null)
                {
                    vm.EditedUser.Password = pb.Password;
                }
            }
        }

        private void NavItem_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (DataContext is ViewModels.UserViewModel vm)
            {
                vm.IsAddUserVisible = true;
                vm.IsEditFormVisible = false;
            }
        }
    }
}
