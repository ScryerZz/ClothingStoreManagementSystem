using Avalonia.Controls;
using Avalonia.Interactivity;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using СlothingStoreManagementSystem.Data;

namespace СlothingStoreManagementSystem.Views
{
    public partial class ProductEditWindow : Window
    {
        private readonly Product _product;
        private readonly bool _isNew;

        public ProductEditWindow()
        {
            InitializeComponent();
            _product = new Product();
            _isNew = true;
            LoadLookups();
        }

        public ProductEditWindow(Product product)
        {
            InitializeComponent();
            _product = product;
            _isNew = false;
            LoadLookups();

            NameTextBox.Text = _product.Name;
            SizeTextBox.Text = _product.Size;
            ColorTextBox.Text = _product.Color;
            PriceTextBox.Text = _product.Price.ToString(CultureInfo.CurrentCulture);
            StockTextBox.Text = _product.StockQuantity.ToString();

            CategoryComboBox.SelectedItem = App.DbContext.Categories
                .FirstOrDefault(c => c.Id == _product.CategoryId);
            BrandComboBox.SelectedItem = App.DbContext.Brands
                .FirstOrDefault(b => b.Id == _product.BrandId);
        }

        private void LoadLookups()
        {
            CategoryComboBox.ItemsSource = App.DbContext.Categories
                .OrderBy(c => c.Name)
                .ToList();
            BrandComboBox.ItemsSource = App.DbContext.Brands
                .OrderBy(b => b.Name)
                .ToList();
        }

        private async void SaveButton_OnClick(object? sender, RoutedEventArgs e)
        {
            var name = NameTextBox.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(name))
            {
                await ShowError("Название не может быть пустым.");
                return;
            }

            if (CategoryComboBox.SelectedItem is not Category category)
            {
                await ShowError("Выберите категорию.");
                return;
            }

            if (BrandComboBox.SelectedItem is not Brand brand)
            {
                await ShowError("Выберите бренд.");
                return;
            }

            if (string.IsNullOrWhiteSpace(SizeTextBox.Text))
            {
                await ShowError("Укажите размер.");
                return;
            }

            if (string.IsNullOrWhiteSpace(ColorTextBox.Text))
            {
                await ShowError("Укажите цвет.");
                return;
            }

            if (!decimal.TryParse(PriceTextBox.Text, out var price) || price <= 0)
            {
                await ShowError("Некорректная цена.");
                return;
            }

            if (!int.TryParse(StockTextBox.Text, out var stock) || stock < 0)
            {
                await ShowError("Некорректный остаток.");
                return;
            }

            _product.Name = name;
            _product.CategoryId = category.Id;
            _product.BrandId = brand.Id;
            _product.Size = SizeTextBox.Text!.Trim();
            _product.Color = ColorTextBox.Text!.Trim();
            _product.Price = price;
            _product.StockQuantity = stock;

            if (_isNew)
            {
                App.DbContext.Products.Add(_product);
            }
            else
            {
                App.DbContext.Products.Update(_product);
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
