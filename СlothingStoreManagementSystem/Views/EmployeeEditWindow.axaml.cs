using Avalonia.Controls;
using Avalonia.Interactivity;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System;
using System.Globalization;
using System.Threading.Tasks;
using СlothingStoreManagementSystem.Data;

namespace СlothingStoreManagementSystem.Views
{
    public partial class EmployeeEditWindow : Window
    {
        private readonly Employee _employee;
        private readonly bool _isNew;

        public EmployeeEditWindow()
        {
            InitializeComponent();
            _employee = new Employee
            {
                HireDate = DateTime.Today
            };
            _isNew = true;
        }

        public EmployeeEditWindow(Employee employee)
        {
            InitializeComponent();
            _employee = employee;
            _isNew = false;

            FullNameTextBox.Text = _employee.FullName;
            PositionTextBox.Text = _employee.Position;
            PhoneTextBox.Text = _employee.Phone;
            EmailTextBox.Text = _employee.Email;
            SalaryTextBox.Text = _employee.Salary.ToString(CultureInfo.CurrentCulture);
        }

        private async void SaveButton_OnClick(object? sender, RoutedEventArgs e)
        {
            var name = FullNameTextBox.Text?.Trim() ?? string.Empty;
            var position = PositionTextBox.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(name))
            {
                await ShowError("ФИО не может быть пустым.");
                return;
            }

            if (string.IsNullOrWhiteSpace(position))
            {
                await ShowError("Должность не может быть пустой.");
                return;
            }

            if (!decimal.TryParse(SalaryTextBox.Text, out var salary) || salary <= 0)
            {
                await ShowError("Некорректный оклад.");
                return;
            }

            _employee.FullName = name;
            _employee.Position = position;
            _employee.Phone = PhoneTextBox.Text;
            _employee.Email = EmailTextBox.Text;
            _employee.Salary = salary;

            if (_isNew)
            {
                App.DbContext.Employees.Add(_employee);
            }
            else
            {
                App.DbContext.Employees.Update(_employee);
            }

            await App.DbContext.SaveChangesAsync();
            Close();
        }

        private Task ShowError(string message)
        {
            var box = MessageBoxManager.GetMessageBoxStandard(
                "Ошибка", message, ButtonEnum.Ok);
            return box.ShowAsync();
        }

        private void CancelButton_OnClick(object? sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
