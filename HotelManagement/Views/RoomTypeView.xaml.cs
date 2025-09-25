using HotelManagement.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace HotelManagement.Views
{
    public partial class RoomTypeView : UserControl
    {
        public RoomTypeView()
        {
            InitializeComponent();
        }

        public RoomTypeView(string role)
        {
            InitializeComponent();
            DataContext = new RoomTypeViewModel(role);
        }

        // Sự kiện khi người dùng nhấn vào một item trong Navbar
        private void NavItem_MouseDown(object sender, MouseButtonEventArgs e)
        {
            foreach (var child in NavPanel.Children)
            {
                if (child is Border border)
                {
                    border.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EDE4FF"));
                }
            }

            if (sender is Border selectedBorder)
            {
                selectedBorder.Background = Brushes.White;

                // Nếu muốn gọi command trong ViewModel:
                if (DataContext is RoomTypeViewModel vm)
                {
                    if (vm.ToggleAddFormCommand.CanExecute(null))
                    {
                        vm.ToggleAddFormCommand.Execute(null);
                    }
                }
            }
        }
    }
}