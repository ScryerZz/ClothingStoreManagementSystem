using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using СlothingStoreManagementSystem.Data;

namespace СlothingStoreManagementSystem.Views
{
    public partial class ProductsPage : UserControl
    {
        public ProductsPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            ProductsGrid.ItemsSource = App.DbContext.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .OrderBy(p => p.Id)
                .ToList();
        }

        private async void AddButton_OnClick(object? sender, RoutedEventArgs e)
        {
            var window = new ProductEditWindow();
            var parent = this.VisualRoot as Window;
            await window.ShowDialog(parent);
            LoadData();
        }

        private async void EditButton_OnClick(object? sender, RoutedEventArgs e)
        {
            if (ProductsGrid.SelectedItem is not Product product)
            {
                var box = MessageBoxManager.GetMessageBoxStandard(
                    "Внимание", "Выберите товар для редактирования.",
                    ButtonEnum.Ok, Icon.Info);
                await box.ShowAsync();
                return;
            }

            var window = new ProductEditWindow(product);
            var parent = this.VisualRoot as Window;
            await window.ShowDialog(parent);
            LoadData();
        }

        private async void DeleteButton_OnClick(object? sender, RoutedEventArgs e)
        {
            if (ProductsGrid.SelectedItem is not Product product)
            {
                var box = MessageBoxManager.GetMessageBoxStandard(
                    "Внимание", "Выберите товар для удаления.",
                    ButtonEnum.Ok, Icon.Info);
                await box.ShowAsync();
                return;
            }

            var hasOrderItems = App.DbContext.OrderItems.Any(oi => oi.ProductId == product.Id);
            if (hasOrderItems)
            {
                var boxWarn = MessageBoxManager.GetMessageBoxStandard(
                    "Ошибка",
                    "Нельзя удалить товар, который уже присутствует в заказах.",
                    ButtonEnum.Ok, Icon.Error);
                await boxWarn.ShowAsync();
                return;
            }

            var boxConfirm = MessageBoxManager.GetMessageBoxStandard(
                "Удаление",
                $"Удалить товар \"{product.Name}\"?",
                ButtonEnum.YesNo,
                Icon.Question);
            if (await boxConfirm.ShowAsync() == ButtonResult.Yes)
            {
                App.DbContext.Products.Remove(product);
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
