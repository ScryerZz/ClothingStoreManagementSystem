using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using СlothingStoreManagementSystem.Data;

namespace СlothingStoreManagementSystem.Views
{
    public partial class CustomersPage : UserControl
    {
        public CustomersPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            CustomersGrid.ItemsSource = App.DbContext.Customers
                .OrderBy(c => c.Id)
                .ToList();
        }

        private async void AddButton_OnClick(object? sender, RoutedEventArgs e)
        {
            var window = new CustomerEditWindow();
            var parent = this.VisualRoot as Window;
            await window.ShowDialog(parent);
            LoadData();
        }

        private async void EditButton_OnClick(object? sender, RoutedEventArgs e)
        {
            if (CustomersGrid.SelectedItem is not Customer customer)
            {
                var box = MessageBoxManager.GetMessageBoxStandard(
                    "Внимание", "Выберите клиента для редактирования.",
                    ButtonEnum.Ok, Icon.Info);
                await box.ShowAsync();
                return;
            }

            var window = new CustomerEditWindow(customer);
            var parent = this.VisualRoot as Window;
            await window.ShowDialog(parent);
            LoadData();
        }

        private async void DeleteButton_OnClick(object? sender, RoutedEventArgs e)
        {
            if (CustomersGrid.SelectedItem is not Customer customer)
            {
                var box = MessageBoxManager.GetMessageBoxStandard(
                    "Внимание", "Выберите клиента для удаления.",
                    ButtonEnum.Ok, Icon.Info);
                await box.ShowAsync();
                return;
            }

            var hasOrders = App.DbContext.Orders.Any(o => o.CustomerId == customer.Id);
            if (hasOrders)
            {
                var warn = MessageBoxManager.GetMessageBoxStandard(
                    "Ошибка",
                    "Нельзя удалить клиента, у которого есть заказы.",
                    ButtonEnum.Ok, Icon.Error);
                await warn.ShowAsync();
                return;
            }

            var confirm = MessageBoxManager.GetMessageBoxStandard(
                "Удаление", $"Удалить клиента \"{customer.FullName}\"?",
                ButtonEnum.YesNo, Icon.Question);
            if (await confirm.ShowAsync() == ButtonResult.Yes)
            {
                App.DbContext.Customers.Remove(customer);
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
