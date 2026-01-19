using System.Linq;
using System.Windows;
using System.Windows.Controls;
using QLHaiSan.Models;

namespace QLHaiSan.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            dgProducts.ItemsSource = ProductData.GetProducts();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất?",
                "Xác nhận đăng xuất",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (result == MessageBoxResult.Yes)
            {
                LoginWindow loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new ProductFormWindow();
            if (addWindow.ShowDialog() == true)
            {
                LoadProducts();
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var product = button?.Tag as Product;

            if (product != null)
            {
                var editWindow = new ProductFormWindow(product);
                if (editWindow.ShowDialog() == true)
                {
                    LoadProducts();
                }
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var product = button?.Tag as Product;

            if (product != null)
            {
                var result = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa sản phẩm '{product.TenHang}'?",
                    "Xác nhận xóa",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning
                );

                if (result == MessageBoxResult.Yes)
                {
                    ProductData.DeleteProduct(product.Id);
                    LoadProducts();
                    MessageBox.Show("Xóa sản phẩm thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = "";
            LoadProducts();
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            var searchText = txtSearch.Text.ToLower();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                dgProducts.ItemsSource = ProductData.GetProducts();
            }
            else
            {
                var filteredProducts = ProductData.GetProducts()
                    .Where(p => p.TenHang.ToLower().Contains(searchText) ||
                               p.MaHang.ToLower().Contains(searchText))
                    .ToList();

                dgProducts.ItemsSource = filteredProducts;
            }
        }

        private void BtnUnitManagement_Click(object sender, RoutedEventArgs e)
        {
            var unitWindow = new UnitManagementWindow();
            unitWindow.ShowDialog();
        }
    }
}