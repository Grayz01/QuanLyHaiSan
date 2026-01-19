using System;
using System.Collections.ObjectModel;

namespace QLHaiSan.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string MaHang { get; set; }
        public string TenHang { get; set; }
        public string DonViTinh { get; set; }
        public string QuyDongGoi { get; set; }
        public decimal GiaNhap { get; set; }
        public decimal GiaBan { get; set; }
        public int TonKho { get; set; }
        public string LoaiHang { get; set; }
        public DateTime NgayTao { get; set; }
        public string GhiChu { get; set; }
    }

    // Class chứa dữ liệu mẫu
    public static class ProductData
    {
        private static ObservableCollection<Product> _products;
        private static int _nextId = 11;

        public static ObservableCollection<Product> GetProducts()
        {
            if (_products == null)
            {
                _products = new ObservableCollection<Product>
                {
                    new Product { Id = 1, MaHang = "TA001", TenHang = "Thức ăn Grobest 991", DonViTinh = "Bao", QuyDongGoi = "1 bao = 50kg", GiaNhap = 850000, GiaBan = 900000, TonKho = 150, LoaiHang = "Thức ăn", NgayTao = DateTime.Now.AddMonths(-2), GhiChu = "Thức ăn cao cấp" },
                    new Product { Id = 2, MaHang = "TA002", TenHang = "Thức ăn CP 777", DonViTinh = "Bao", QuyDongGoi = "1 bao = 50kg", GiaNhap = 820000, GiaBan = 870000, TonKho = 200, LoaiHang = "Thức ăn", NgayTao = DateTime.Now.AddMonths(-2), GhiChu = "" },
                    new Product { Id = 3, MaHang = "TH001", TenHang = "Thuốc kháng sinh Oxy-LA", DonViTinh = "Chai", QuyDongGoi = "1 thùng = 20 chai", GiaNhap = 120000, GiaBan = 150000, TonKho = 80, LoaiHang = "Thuốc", NgayTao = DateTime.Now.AddMonths(-1), GhiChu = "Điều trị nhiễm khuẩn" },
                    new Product { Id = 4, MaHang = "TH002", TenHang = "Vitamin C + E", DonViTinh = "Chai", QuyDongGoi = "1 thùng = 24 chai", GiaNhap = 80000, GiaBan = 100000, TonKho = 120, LoaiHang = "Thuốc", NgayTao = DateTime.Now.AddMonths(-1), GhiChu = "Tăng cường sức đề kháng" },
                    new Product { Id = 5, MaHang = "GG001", TenHang = "Giống tôm sú", DonViTinh = "Nghìn con", QuyDongGoi = "1 lô = 100 nghìn con", GiaNhap = 180000, GiaBan = 220000, TonKho = 50, LoaiHang = "Giống", NgayTao = DateTime.Now.AddDays(-15), GhiChu = "Giống chất lượng cao" },
                    new Product { Id = 6, MaHang = "GG002", TenHang = "Giống cá tra", DonViTinh = "Nghìn con", QuyDongGoi = "1 lô = 50 nghìn con", GiaNhap = 120000, GiaBan = 150000, TonKho = 30, LoaiHang = "Giống", NgayTao = DateTime.Now.AddDays(-15), GhiChu = "" },
                    new Product { Id = 7, MaHang = "TA003", TenHang = "Thức ăn Vietthang VT-55", DonViTinh = "Bao", QuyDongGoi = "1 bao = 50kg", GiaNhap = 800000, GiaBan = 850000, TonKho = 180, LoaiHang = "Thức ăn", NgayTao = DateTime.Now.AddMonths(-2), GhiChu = "" },
                    new Product { Id = 8, MaHang = "TH003", TenHang = "Probiotics thủy sản", DonViTinh = "Kg", QuyDongGoi = "1 thùng = 10kg", GiaNhap = 450000, GiaBan = 500000, TonKho = 60, LoaiHang = "Thuốc", NgayTao = DateTime.Now.AddDays(-20), GhiChu = "Cải thiện môi trường nước" },
                    new Product { Id = 9, MaHang = "TH004", TenHang = "Thuốc tẩy đường ruột", DonViTinh = "Chai", QuyDongGoi = "1 thùng = 20 chai", GiaNhap = 95000, GiaBan = 120000, TonKho = 100, LoaiHang = "Thuốc", NgayTao = DateTime.Now.AddDays(-25), GhiChu = "" },
                    new Product { Id = 10, MaHang = "TA004", TenHang = "Thức ăn Cargill C-80", DonViTinh = "Bao", QuyDongGoi = "1 bao = 50kg", GiaNhap = 880000, GiaBan = 930000, TonKho = 140, LoaiHang = "Thức ăn", NgayTao = DateTime.Now.AddMonths(-1), GhiChu = "Hàng mới về" }
                };
            }
            return _products;
        }

        public static int GetNextId()
        {
            return _nextId++;
        }

        public static void AddProduct(Product product)
        {
            product.Id = GetNextId();
            _products.Add(product);
        }

        public static void UpdateProduct(Product updatedProduct)
        {
            var product = _products.FirstOrDefault(p => p.Id == updatedProduct.Id);
            if (product != null)
            {
                product.MaHang = updatedProduct.MaHang;
                product.TenHang = updatedProduct.TenHang;
                product.DonViTinh = updatedProduct.DonViTinh;
                product.QuyDongGoi = updatedProduct.QuyDongGoi;
                product.GiaNhap = updatedProduct.GiaNhap;
                product.GiaBan = updatedProduct.GiaBan;
                product.TonKho = updatedProduct.TonKho;
                product.LoaiHang = updatedProduct.LoaiHang;
                product.GhiChu = updatedProduct.GhiChu;
            }
        }

        public static void DeleteProduct(int id)
        {
            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product != null)
            {
                _products.Remove(product);
            }
        }
    }
}