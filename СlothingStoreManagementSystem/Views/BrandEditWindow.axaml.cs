using Avalonia.Controls;
using Avalonia.Interactivity;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using СlothingStoreManagementSystem.Data;

namespace СlothingStoreManagementSystem.Views
{
    public partial class BrandEditWindow : Window
    {
        private readonly Brand _brand;
        private readonly bool _isNew;

        public BrandEditWindow()
        {
            InitializeComponent();
            _brand = new Brand();
            _isNew = true;
        }

        public BrandEditWindow(Brand brand)
        {
            InitializeComponent();
            _brand = brand;
            _isNew = false;

            NameTextBox.Text = _brand.Name;
            CountryTextBox.Text = _brand.Country;
            DescriptionTextBox.Text = _brand.Description;
        }

        private async void SaveButton_OnClick(object? sender, RoutedEventArgs e)
        {
            var name = NameTextBox.Text?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(name))
            {
                var box = MessageBoxManager.GetMessageBoxStandard(
                    "Ошибка", "Название не может быть пустым.",
                    ButtonEnum.Ok);
                await box.ShowAsync();
                return;
            }

            _brand.Name = name;
            _brand.Country = CountryTextBox.Text;
            _brand.Description = DescriptionTextBox.Text;

            if (_isNew)
            {
                App.DbContext.Brands.Add(_brand);
            }
            else
            {
                App.DbContext.Brands.Update(_brand);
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
