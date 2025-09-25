using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace HotelManagement.Views
{
    public partial class NavigationBar : UserControl
    {
        public event RoutedEventHandler NavigationItemClicked;

        public NavigationBar()
        {
            InitializeComponent();
        }

        // Event handler for when a navigation item is clicked
        private void NavItem_MouseDown(object sender, MouseButtonEventArgs e)
        {
            // Reset the background color of all items
            foreach (var child in NavPanel.Children)
            {
                if (child is Border border)
                {
                    border.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EDE4FF"));
                }
            }

            // Set the background color of the clicked item
            if (sender is Border selectedBorder)
            {
                selectedBorder.Background = Brushes.White;

                // Trigger the event to notify MainWindow about the selected item
                NavigationItemClicked?.Invoke(selectedBorder.Tag, e);
            }
        }
    }
}
