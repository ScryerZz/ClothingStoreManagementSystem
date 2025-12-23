using Avalonia.Controls;
using Avalonia.Interactivity;
using СlothingStoreManagementSystem.Views;

namespace СlothingStoreManagementSystem
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Стартовая страница — товары
            MainContent.Content = new ProductsPage();
        }

        private void CategoriesButton_OnClick(object? sender, RoutedEventArgs e)
        {
            MainContent.Content = new CategoriesPage();
        }

        private void BrandsButton_OnClick(object? sender, RoutedEventArgs e)
        {
            MainContent.Content = new BrandsPage();
        }

        private void ProductsButton_OnClick(object? sender, RoutedEventArgs e)
        {
            MainContent.Content = new ProductsPage();
        }

        private void CustomersButton_OnClick(object? sender, RoutedEventArgs e)
        {
            MainContent.Content = new CustomersPage();
        }

        private void EmployeesButton_OnClick(object? sender, RoutedEventArgs e)
        {
            MainContent.Content = new EmployeesPage();
        }

        private void OrdersButton_OnClick(object? sender, RoutedEventArgs e)
        {
            MainContent.Content = new OrdersPage();
        }
    }
}
