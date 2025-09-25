using HotelManagement.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace HotelManagement.Views
{
    public partial class RoomView : UserControl
    {
        public RoomView()
        {
            InitializeComponent();
        }

        public RoomView(string role)
        {
            InitializeComponent();
            DataContext = new RoomViewModel(role);
        }

        private void AddRoom_Click(object sender, RoutedEventArgs e)
        {
            // Gọi ToggleAddForm từ ViewModel khi nút Thêm phòng được nhấn
            if (DataContext is RoomViewModel viewModel)
            {
                viewModel.ToggleAddForm();
            }
        }
    }
}