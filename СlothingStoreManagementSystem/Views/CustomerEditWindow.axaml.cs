using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using СlothingStoreManagementSystem.Data;

namespace СlothingStoreManagementSystem.Views
{
    public partial class CustomerEditWindow : Window
    {
        private readonly Customer _customer;
        private readonly bool _isNew;

        public CustomerEditWindow()
        {
            InitializeComponent();
            _customer = new Customer
            {
                RegistrationDate = DateTime.Today
            };
            _isNew = true;
        }

        public CustomerEditWindow(Customer customer)
        {
            InitializeComponent();
            _customer = customer;
            _isNew = false;

            FullNameTextBox.Text = _customer.FullName;
            PhoneTextBox.Text = _customer.Phone;
            EmailTextBox.Text = _customer.Email;
            LoyaltyTextBox.Text = _customer.LoyaltyLevel;
        }

        private async void SaveButton_OnClick(object? sender, RoutedEventArgs e)
        {
            var name = FullNameTextBox.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(name))
            {
                var box = MessageBoxManager.GetMessageBoxStandard(
                    "Ошибка", "ФИО не может быть пустым.",
                    ButtonEnum.Ok);
                await box.ShowAsync();
                return;
            }

            _customer.FullName = name;
            _customer.Phone = PhoneTextBox.Text;
            _customer.Email = EmailTextBox.Text;
            _customer.LoyaltyLevel = LoyaltyTextBox.Text;

            if (_isNew)
            {
                _customer.RegistrationDate = DateTime.Today;
                App.DbContext.Customers.Add(_customer);
            }
            else
            {
                App.DbContext.Customers.Update(_customer);
            }

            await App.DbContext.SaveChangesAsync();
            Close();
        }

        private void CancelButton_OnClick(object? sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
