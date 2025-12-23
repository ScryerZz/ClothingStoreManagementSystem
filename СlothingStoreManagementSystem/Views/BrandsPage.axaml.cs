using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using СlothingStoreManagementSystem.Data;

namespace СlothingStoreManagementSystem.Views
{
    public partial class BrandsPage : UserControl
    {
        public BrandsPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            BrandsGrid.ItemsSource = App.DbContext.Brands
                .OrderBy(b => b.Id)
                .ToList();
        }

        private async void AddButton_OnClick(object? sender, RoutedEventArgs e)
        {
            var window = new BrandEditWindow();
            var parent = this.VisualRoot as Window;
            await window.ShowDialog(parent);
            LoadData();
        }

        private async void EditButton_OnClick(object? sender, RoutedEventArgs e)
        {
            if (BrandsGrid.SelectedItem is not Brand brand)
            {
                var box = MessageBoxManager.GetMessageBoxStandard(
                    "Внимание", "Выберите бренд для редактирования.",
                    ButtonEnum.Ok, Icon.Info);
                await box.ShowAsync();
                return;
            }

            var window = new BrandEditWindow(brand);
            var parent = this.VisualRoot as Window;
            await window.ShowDialog(parent);
            LoadData();
        }

        private async void DeleteButton_OnClick(object? sender, RoutedEventArgs e)
        {
            if (BrandsGrid.SelectedItem is not Brand brand)
            {
                var box = MessageBoxManager.GetMessageBoxStandard(
                    "Внимание", "Выберите бренд для удаления.",
                    ButtonEnum.Ok, Icon.Info);
                await box.ShowAsync();
                return;
            }

            var hasProducts = App.DbContext.Products.Any(p => p.BrandId == brand.Id);
            if (hasProducts)
            {
                var boxWarn = MessageBoxManager.GetMessageBoxStandard(
                    "Ошибка", "Нельзя удалить бренд, к которому привязаны товары.",
                    ButtonEnum.Ok, Icon.Error);
                await boxWarn.ShowAsync();
                return;
            }

            var boxConfirm = MessageBoxManager.GetMessageBoxStandard(
                "Удаление", $"Удалить бренд \"{brand.Name}\"?",
                ButtonEnum.YesNo, Icon.Question);
            if (await boxConfirm.ShowAsync() == ButtonResult.Yes)
            {
                App.DbContext.Brands.Remove(brand);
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
