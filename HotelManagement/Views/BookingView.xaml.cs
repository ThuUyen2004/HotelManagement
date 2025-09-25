using HotelManagement.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HotelManagement.Views
{
    /// <summary>
    /// Interaction logic for BookingView.xaml
    /// </summary>
    public partial class BookingView : UserControl
    {
        public BookingView()
        {
            InitializeComponent();
        }
        private void Booking_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is BookingViewModel viewModel)
            {
                viewModel.ToggleBookingCommand.Execute(null);
            }
        }
        private void NumberOnly_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Chỉ cho phép nhập số (0-9)
            e.Handled = !Regex.IsMatch(e.Text, @"^[0-9]+$");
        }

        private void PhoneTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                string text = textBox.Text;
                bool isValid = string.IsNullOrEmpty(text) ||
                               (text.Length <= 10 && Regex.IsMatch(text, @"^[0-9]*$") && (text.Length == 0 || text[0] == '0'));

                if (!isValid)
                {
                    textBox.BorderBrush = System.Windows.Media.Brushes.Red;
                    textBox.ToolTip = "Số điện thoại phải bắt đầu bằng 0, chỉ chứa số, và đúng 10 chữ số.";
                }
                else
                {
                    textBox.ClearValue(TextBox.BorderBrushProperty);
                    textBox.ClearValue(TextBox.ToolTipProperty);
                }
            }
        }
    }
}
