using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using СlothingStoreManagementSystem.Data;

namespace СlothingStoreManagementSystem.Views
{
    public partial class CategoriesPage : UserControl
    {
        public CategoriesPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            CategoriesGrid.ItemsSource = App.DbContext.Categories
                .OrderBy(c => c.Id)
                .ToList();
        }

        private async void AddButton_OnClick(object? sender, RoutedEventArgs e)
        {
            var window = new CategoryEditWindow();
            var parent = this.VisualRoot as Window;
            await window.ShowDialog(parent);
            LoadData();
        }

        private async void EditButton_OnClick(object? sender, RoutedEventArgs e)
        {
            if (CategoriesGrid.SelectedItem is not Category category)
            {
                var box = MessageBoxManager.GetMessageBoxStandard(
                    "Внимание", "Выберите категорию для редактирования.",
                    ButtonEnum.Ok, Icon.Info);
                await box.ShowAsync();
                return;
            }

            var window = new CategoryEditWindow(category);
            var parent = this.VisualRoot as Window;
            await window.ShowDialog(parent);
            LoadData();
        }

        private async void DeleteButton_OnClick(object? sender, RoutedEventArgs e)
        {
            if (CategoriesGrid.SelectedItem is not Category category)
            {
                var box = MessageBoxManager.GetMessageBoxStandard(
                    "Внимание", "Выберите категорию для удаления.",
                    ButtonEnum.Ok, Icon.Info);
                await box.ShowAsync();
                return;
            }

            // Проверка на связанные товары
            var hasProducts = App.DbContext.Products.Any(p => p.CategoryId == category.Id);
            if (hasProducts)
            {
                var boxWarn = MessageBoxManager.GetMessageBoxStandard(
                    "Ошибка",
                    "Нельзя удалить категорию, к которой привязаны товары.",
                    ButtonEnum.Ok, Icon.Error);
                await boxWarn.ShowAsync();
                return;
            }

            var boxConfirm = MessageBoxManager.GetMessageBoxStandard(
                "Удаление",
                $"Удалить категорию \"{category.Name}\"?",
                ButtonEnum.YesNo,
                Icon.Question);
            var result = await boxConfirm.ShowAsync();
            if (result == ButtonResult.Yes)
            {
                App.DbContext.Categories.Remove(category);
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
