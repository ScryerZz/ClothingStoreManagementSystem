using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using СlothingStoreManagementSystem.Data;

namespace СlothingStoreManagementSystem.Views
{
    public partial class OrdersPage : UserControl
    {
        public OrdersPage()
        {
            InitializeComponent();
            LoadOrders();
        }

        private void LoadOrders()
        {
            OrdersGrid.ItemsSource = App.DbContext.Orders
                .Include(o => o.Customer)
                .Include(o => o.Employee)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            OrderItemsGrid.ItemsSource = null;
        }

        private void LoadOrderItems(int orderId)
        {
            OrderItemsGrid.ItemsSource = App.DbContext.OrderItems
                .Include(oi => oi.Product)
                .Where(oi => oi.OrderId == orderId)
                .ToList();
        }

        private void RefreshButton_OnClick(object? sender, RoutedEventArgs e)
        {
            LoadOrders();
        }

        private void OrdersGrid_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (OrdersGrid.SelectedItem is Order order)
            {
                LoadOrderItems(order.Id);
            }
            else
            {
                OrderItemsGrid.ItemsSource = null;
            }
        }

        private async void DeleteButton_OnClick(object? sender, RoutedEventArgs e)
        {
            if (OrdersGrid.SelectedItem is not Order order)
            {
                var box = MessageBoxManager.GetMessageBoxStandard(
                    "Внимание", "Выберите заказ для удаления.",
                    ButtonEnum.Ok, Icon.Info);
                await box.ShowAsync();
                return;
            }

            var confirm = MessageBoxManager.GetMessageBoxStandard(
                "Удаление заказа",
                $"Удалить заказ №{order.Id} от {order.OrderDate:d}?",
                ButtonEnum.YesNo,
                Icon.Question);
            if (await confirm.ShowAsync() == ButtonResult.Yes)
            {
                App.DbContext.Orders.Remove(order);
                App.DbContext.SaveChanges();
                LoadOrders();
            }
        }
    }
}
