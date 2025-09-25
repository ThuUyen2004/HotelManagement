using HotelManagement.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace HotelManagement.Views
{
    public partial class SurchargeView : UserControl
    {
        public SurchargeView()
        {
            InitializeComponent();
        }

        public SurchargeView(string role)
        {
            InitializeComponent();
            DataContext = new SurchargeViewModel(role);
        }

        private void NavItem_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is SurchargeViewModel vm)
            {
                vm.ToggleAddForm();
            }
        }
    }
}