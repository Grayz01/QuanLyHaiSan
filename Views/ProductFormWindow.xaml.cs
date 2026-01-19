using System;
using System.Windows;
using System.Windows.Controls;
using QLHaiSan.Models;

namespace QLHaiSan.Views
{
    public partial class ProductFormWindow : Window
    {
        private Product _currentProduct;
        private bool _isEditMode = false;

        // Constructor cho chế độ Thêm mới
        public ProductFormWindow()
        {
            InitializeComponent();
            _isEditMode = false;
            txtTitle.Text = "THÊM SẢN PHẨM MỚI";
            cboLoaiHang.SelectedIndex = 0;
            cboDonViTinh.SelectedIndex = 0;
        }

        // Constructor cho chế độ Sửa
        public ProductFormWindow(Product product)
        {
            InitializeComponent();
            _isEditMode = true;
            _currentProduct = product;
            txtTitle.Text = "CẬP NHẬT SẢN PHẨM";
            LoadProductData();
        }

        private void LoadProductData()
        {
            txtMaHang.Text = _currentProduct.MaHang;
            txtTenHang.Text = _currentProduct.TenHang;

            // Set ComboBox values
            cboLoaiHang.Text = _currentProduct.LoaiHang;
            cboDonViTinh.Text = _currentProduct.DonViTinh;

            txtQuyDongGoi.Text = _currentProduct.QuyDongGoi;
            txtGiaNhap.Text = _currentProduct.GiaNhap.ToString();
            txtGiaBan.Text = _currentProduct.GiaBan.ToString();
            txtTonKho.Text = _currentProduct.TonKho.ToString();
            txtGhiChu.Text = _currentProduct.GhiChu;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            // Validate
            if (!ValidateInput())
            {
                return;
            }

            try
            {
                if (_isEditMode)
                {
                    // Update existing product
                    _currentProduct.MaHang = txtMaHang.Text.Trim();
                    _currentProduct.TenHang = txtTenHang.Text.Trim();
                    _currentProduct.LoaiHang = ((ComboBoxItem)cboLoaiHang.SelectedItem)?.Content?.ToString() ?? cboLoaiHang.Text;
                    _currentProduct.DonViTinh = ((ComboBoxItem)cboDonViTinh.SelectedItem)?.Content?.ToString() ?? cboDonViTinh.Text;
                    _currentProduct.QuyDongGoi = txtQuyDongGoi.Text.Trim();
                    _currentProduct.GiaNhap = decimal.Parse(txtGiaNhap.Text.Trim());
                    _currentProduct.GiaBan = decimal.Parse(txtGiaBan.Text.Trim());
                    _currentProduct.TonKho = int.Parse(txtTonKho.Text.Trim());
                    _currentProduct.GhiChu = txtGhiChu.Text.Trim();

                    ProductData.UpdateProduct(_currentProduct);
                    MessageBox.Show("Cập nhật sản phẩm thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    // Add new product
                    var newProduct = new Product
                    {
                        MaHang = txtMaHang.Text.Trim(),
                        TenHang = txtTenHang.Text.Trim(),
                        LoaiHang = ((ComboBoxItem)cboLoaiHang.SelectedItem)?.Content?.ToString() ?? cboLoaiHang.Text,
                        DonViTinh = ((ComboBoxItem)cboDonViTinh.SelectedItem)?.Content?.ToString() ?? cboDonViTinh.Text,
                        QuyDongGoi = txtQuyDongGoi.Text.Trim(),
                        GiaNhap = decimal.Parse(txtGiaNhap.Text.Trim()),
                        GiaBan = decimal.Parse(txtGiaBan.Text.Trim()),
                        TonKho = int.Parse(txtTonKho.Text.Trim()),
                        GhiChu = txtGhiChu.Text.Trim(),
                        NgayTao = DateTime.Now
                    };

                    ProductData.AddProduct(newProduct);
                    MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Có lỗi xảy ra: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidateInput()
        {
            // Validate Mã hàng
            if (string.IsNullOrWhiteSpace(txtMaHang.Text))
            {
                MessageBox.Show("Vui lòng nhập mã hàng!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtMaHang.Focus();
                return false;
            }

            // Validate Tên hàng
            if (string.IsNullOrWhiteSpace(txtTenHang.Text))
            {
                MessageBox.Show("Vui lòng nhập tên hàng!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtTenHang.Focus();
                return false;
            }

            // Validate Loại hàng
            if (cboLoaiHang.SelectedItem == null && string.IsNullOrWhiteSpace(cboLoaiHang.Text))
            {
                MessageBox.Show("Vui lòng chọn loại hàng!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                cboLoaiHang.Focus();
                return false;
            }

            // Validate Đơn vị tính
            if (cboDonViTinh.SelectedItem == null && string.IsNullOrWhiteSpace(cboDonViTinh.Text))
            {
                MessageBox.Show("Vui lòng chọn đơn vị tính!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                cboDonViTinh.Focus();
                return false;
            }

            // Validate Giá nhập
            if (string.IsNullOrWhiteSpace(txtGiaNhap.Text) || !decimal.TryParse(txtGiaNhap.Text.Trim(), out decimal giaNhap) || giaNhap < 0)
            {
                MessageBox.Show("Giá nhập không hợp lệ!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtGiaNhap.Focus();
                return false;
            }

            // Validate Giá bán
            if (string.IsNullOrWhiteSpace(txtGiaBan.Text) || !decimal.TryParse(txtGiaBan.Text.Trim(), out decimal giaBan) || giaBan < 0)
            {
                MessageBox.Show("Giá bán không hợp lệ!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtGiaBan.Focus();
                return false;
            }

            // Validate Tồn kho
            if (string.IsNullOrWhiteSpace(txtTonKho.Text) || !int.TryParse(txtTonKho.Text.Trim(), out int tonKho) || tonKho < 0)
            {
                MessageBox.Show("Tồn kho không hợp lệ!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtTonKho.Focus();
                return false;
            }

            return true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}