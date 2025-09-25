using HotelManagement.ViewModels;
using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace HotelManagement.Views
{
    public partial class CustomerView : UserControl
    {
        public CustomerView()
        {
            InitializeComponent();
        }

        public CustomerView(string role)
        {
            InitializeComponent();
            DataContext = new CustomerViewModel(role);
        }

        private void AddCustomer_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is CustomerViewModel viewModel)
            {
                viewModel.ToggleAddFormCommand.Execute(null);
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
                bool isValid = string.IsNullOrEmpty(text) || (text.Length <= 10 && Regex.IsMatch(text, @"^[0-9]*$") && (text.Length == 0 || text[0] == '0'));

                if (!isValid)
                {
                    textBox.BorderBrush = System.Windows.Media.Brushes.Red;
                    textBox.ToolTip = "Số điện thoại phải bắt đầu bằng 0, chỉ chứa số, và tối đa 10 chữ số.";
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