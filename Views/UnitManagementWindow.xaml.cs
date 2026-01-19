using System.Windows;
using System.Windows.Controls;
using QLHaiSan.Models;

namespace QLHaiSan.Views
{
    public partial class UnitManagementWindow : Window
    {
        public UnitManagementWindow()
        {
            InitializeComponent();
            LoadAllData();
        }

        private void LoadAllData()
        {
            dgProductUnitSets.ItemsSource = UnitData.GetProductUnitSets();
            dgUnits.ItemsSource = UnitData.GetUnits();
            dgConversions.ItemsSource = UnitData.GetConversions();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        // ============ BỘ ĐƠN VỊ SẢN PHẨM ============
        private void BtnAddSet_Click(object sender, RoutedEventArgs e)
        {
            var window = new ProductUnitSetFormWindow();
            if (window.ShowDialog() == true)
            {
                LoadAllData();
            }
        }

        private void BtnViewSet_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var set = button?.Tag as ProductUnitSet;
            if (set != null)
            {
                var details = $"Tên bộ: {set.TenBoQuyDoi}\n\n";
                details += $"Đơn vị cơ bản: {set.TenDonViCoBan}\n\n";
                details += "Chi tiết các cấp:\n";
                foreach (var level in set.CacCapDonVi)
                {
                    details += $"  • Cấp {level.CapBac}: {level.TenDonVi} (1 {level.TenDonVi} = {level.QuyDoiVeDonViCoBan} {set.TenDonViCoBan})\n";
                }
                details += $"\nMô tả: {set.MoTaDayDu}";

                MessageBox.Show(details, "Chi tiết bộ đơn vị", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnEditSet_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var set = button?.Tag as ProductUnitSet;
            if (set != null)
            {
                var window = new ProductUnitSetFormWindow(set);
                if (window.ShowDialog() == true)
                {
                    LoadAllData();
                }
            }
        }

        private void BtnDeleteSet_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var set = button?.Tag as ProductUnitSet;
            if (set != null)
            {
                var result = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa bộ đơn vị '{set.TenBoQuyDoi}'?",
                    "Xác nhận xóa",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning
                );

                if (result == MessageBoxResult.Yes)
                {
                    UnitData.DeleteProductUnitSet(set.Id);
                    LoadAllData();
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        // ============ ĐƠN VỊ CƠ BẢN ============
        private void BtnAddUnit_Click(object sender, RoutedEventArgs e)
        {
            var window = new UnitFormWindow();
            if (window.ShowDialog() == true)
            {
                LoadAllData();
            }
        }

        private void BtnEditUnit_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var unit = button?.Tag as Unit;
            if (unit != null)
            {
                var window = new UnitFormWindow(unit);
                if (window.ShowDialog() == true)
                {
                    LoadAllData();
                }
            }
        }

        private void BtnDeleteUnit_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var unit = button?.Tag as Unit;
            if (unit != null)
            {
                var result = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa đơn vị '{unit.TenDonVi}'?",
                    "Xác nhận xóa",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning
                );

                if (result == MessageBoxResult.Yes)
                {
                    UnitData.DeleteUnit(unit.Id);
                    LoadAllData();
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        // ============ QUY ĐỔI ĐƠN VỊ ============
        private void BtnAddConversion_Click(object sender, RoutedEventArgs e)
        {
            var window = new ConversionFormWindow();
            if (window.ShowDialog() == true)
            {
                LoadAllData();
            }
        }

        private void BtnEditConversion_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var conversion = button?.Tag as UnitConversion;
            if (conversion != null)
            {
                var window = new ConversionFormWindow(conversion);
                if (window.ShowDialog() == true)
                {
                    LoadAllData();
                }
            }
        }

        private void BtnDeleteConversion_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var conversion = button?.Tag as UnitConversion;
            if (conversion != null)
            {
                var result = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa quy đổi '{conversion.MoTa}'?",
                    "Xác nhận xóa",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning
                );

                if (result == MessageBoxResult.Yes)
                {
                    UnitData.DeleteConversion(conversion.Id);
                    LoadAllData();
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }
    }
}