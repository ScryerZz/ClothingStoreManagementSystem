using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using СlothingStoreManagementSystem.Data;

namespace СlothingStoreManagementSystem.Views
{
    public partial class EmployeesPage : UserControl
    {
        public EmployeesPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            EmployeesGrid.ItemsSource = App.DbContext.Employees
                .OrderBy(e => e.Id)
                .ToList();
        }

        private async void AddButton_OnClick(object? sender, RoutedEventArgs e)
        {
            var window = new EmployeeEditWindow();
            var parent = this.VisualRoot as Window;
            await window.ShowDialog(parent);
            LoadData();
        }

        private async void EditButton_OnClick(object? sender, RoutedEventArgs e)
        {
            if (EmployeesGrid.SelectedItem is not Employee employee)
            {
                var box = MessageBoxManager.GetMessageBoxStandard(
                    "Внимание", "Выберите сотрудника для редактирования.",
                    ButtonEnum.Ok, Icon.Info);
                await box.ShowAsync();
                return;
            }

            var window = new EmployeeEditWindow(employee);
            var parent = this.VisualRoot as Window;
            await window.ShowDialog(parent);
            LoadData();
        }

        private async void DeleteButton_OnClick(object? sender, RoutedEventArgs e)
        {
            if (EmployeesGrid.SelectedItem is not Employee employee)
            {
                var box = MessageBoxManager.GetMessageBoxStandard(
                    "Внимание", "Выберите сотрудника для удаления.",
                    ButtonEnum.Ok, Icon.Info);
                await box.ShowAsync();
                return;
            }

            var hasOrders = App.DbContext.Orders.Any(o => o.EmployeeId == employee.Id);
            if (hasOrders)
            {
                var warn = MessageBoxManager.GetMessageBoxStandard(
                    "Ошибка",
                    "Нельзя удалить сотрудника, который оформлял заказы.",
                    ButtonEnum.Ok, Icon.Error);
                await warn.ShowAsync();
                return;
            }

            var confirm = MessageBoxManager.GetMessageBoxStandard(
                "Удаление", $"Удалить сотрудника \"{employee.FullName}\"?",
                ButtonEnum.YesNo, Icon.Question);
            if (await confirm.ShowAsync() == ButtonResult.Yes)
            {
                App.DbContext.Employees.Remove(employee);
                App.DbContext.SaveChanges();
                LoadData();
            }
        }

        private void RefreshButton_OnClick(object? sender, RoutedEventArgs e)
        {
            LoadData();
        }
    }
}
