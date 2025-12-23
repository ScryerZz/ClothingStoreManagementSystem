using Avalonia.Controls;
using Avalonia.Interactivity;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using СlothingStoreManagementSystem.Data;

namespace СlothingStoreManagementSystem.Views
{
    public partial class CategoryEditWindow : Window
    {
        private readonly Category _category;
        private readonly bool _isNew;

        public CategoryEditWindow()
        {
            InitializeComponent();
            _category = new Category();
            _isNew = true;
        }

        public CategoryEditWindow(Category category)
        {
            InitializeComponent();
            _category = category;
            _isNew = false;

            NameTextBox.Text = _category.Name;
            DescriptionTextBox.Text = _category.Description;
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

            _category.Name = name;
            _category.Description = DescriptionTextBox.Text;

            if (_isNew)
            {
                App.DbContext.Categories.Add(_category);
            }
            else
            {
                App.DbContext.Categories.Update(_category);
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
