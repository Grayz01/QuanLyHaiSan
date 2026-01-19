using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace QLHaiSan.Models
{
    // Đơn vị tính cơ bản
    public class Unit
    {
        public int Id { get; set; }
        public string TenDonVi { get; set; }
        public string MoTa { get; set; }
    }

    // Quy đổi giữa các đơn vị
    public class UnitConversion
    {
        public int Id { get; set; }
        public int DonViLonId { get; set; }      // Đơn vị lớn (VD: Thùng)
        public string TenDonViLon { get; set; }
        public int DonViNhoId { get; set; }      // Đơn vị nhỏ (VD: Hộp)
        public string TenDonViNho { get; set; }
        public decimal TyLeQuyDoi { get; set; }  // 1 Thùng = ? Hộp
        public string MoTa { get; set; }
    }

    // Bộ đơn vị tính hoàn chỉnh cho sản phẩm
    public class ProductUnitSet
    {
        public int Id { get; set; }
        public string TenBoQuyDoi { get; set; }          // VD: "Bộ Thùng-Hộp-Chai"
        public int DonViCoBanId { get; set; }            // Đơn vị nhỏ nhất (Chai)
        public string TenDonViCoBan { get; set; }
        public ObservableCollection<UnitLevel> CacCapDonVi { get; set; }  // Các cấp quy đổi
        public string MoTaDayDu { get; set; }            // VD: "1 Thùng = 20 Hộp = 80 Chai"
    }

    // Một cấp trong bộ đơn vị
    public class UnitLevel
    {
        public int CapBac { get; set; }           // 1: Thùng, 2: Hộp, 3: Chai
        public int DonViId { get; set; }
        public string TenDonVi { get; set; }
        public decimal QuyDoiVeDonViCoBan { get; set; }  // Quy đổi về đơn vị cơ bản (Chai)
    }

    // Class chứa dữ liệu mẫu
    public static class UnitData
    {
        private static ObservableCollection<Unit> _units;
        private static ObservableCollection<UnitConversion> _conversions;
        private static ObservableCollection<ProductUnitSet> _productUnitSets;
        private static int _nextUnitId = 11;
        private static int _nextConversionId = 11;
        private static int _nextSetId = 6;

        // Danh sách đơn vị cơ bản
        public static ObservableCollection<Unit> GetUnits()
        {
            if (_units == null)
            {
                _units = new ObservableCollection<Unit>
                {
                    new Unit { Id = 1, TenDonVi = "Thùng", MoTa = "Đơn vị lớn nhất" },
                    new Unit { Id = 2, TenDonVi = "Hộp", MoTa = "Đơn vị trung bình" },
                    new Unit { Id = 3, TenDonVi = "Chai", MoTa = "Đơn vị nhỏ nhất" },
                    new Unit { Id = 4, TenDonVi = "Bao", MoTa = "Bao thức ăn" },
                    new Unit { Id = 5, TenDonVi = "Kg", MoTa = "Kilogram" },
                    new Unit { Id = 6, TenDonVi = "Lít", MoTa = "Đơn vị thể tích" },
                    new Unit { Id = 7, TenDonVi = "Túi", MoTa = "Túi nhỏ" },
                    new Unit { Id = 8, TenDonVi = "Gói", MoTa = "Gói sản phẩm" },
                    new Unit { Id = 9, TenDonVi = "Viên", MoTa = "Đơn vị nhỏ" },
                    new Unit { Id = 10, TenDonVi = "Cái", MoTa = "Đơn vị đếm" }
                };
            }
            return _units;
        }

        // Danh sách quy đổi
        public static ObservableCollection<UnitConversion> GetConversions()
        {
            if (_conversions == null)
            {
                _conversions = new ObservableCollection<UnitConversion>
                {
                    new UnitConversion { Id = 1, DonViLonId = 1, TenDonViLon = "Thùng", DonViNhoId = 2, TenDonViNho = "Hộp", TyLeQuyDoi = 20, MoTa = "1 Thùng = 20 Hộp" },
                    new UnitConversion { Id = 2, DonViLonId = 2, TenDonViLon = "Hộp", DonViNhoId = 3, TenDonViNho = "Chai", TyLeQuyDoi = 4, MoTa = "1 Hộp = 4 Chai" },
                    new UnitConversion { Id = 3, DonViLonId = 4, TenDonViLon = "Bao", DonViNhoId = 5, TenDonViNho = "Kg", TyLeQuyDoi = 50, MoTa = "1 Bao = 50 Kg" },
                    new UnitConversion { Id = 4, DonViLonId = 1, TenDonViLon = "Thùng", DonViNhoId = 7, TenDonViNho = "Túi", TyLeQuyDoi = 24, MoTa = "1 Thùng = 24 Túi" },
                    new UnitConversion { Id = 5, DonViLonId = 7, TenDonViLon = "Túi", DonViNhoId = 8, TenDonViNho = "Gói", TyLeQuyDoi = 10, MoTa = "1 Túi = 10 Gói" }
                };
            }
            return _conversions;
        }

        // Danh sách bộ đơn vị sản phẩm
        public static ObservableCollection<ProductUnitSet> GetProductUnitSets()
        {
            if (_productUnitSets == null)
            {
                _productUnitSets = new ObservableCollection<ProductUnitSet>
                {
                    new ProductUnitSet
                    {
                        Id = 1,
                        TenBoQuyDoi = "Bộ Thùng-Hộp-Chai",
                        DonViCoBanId = 3,
                        TenDonViCoBan = "Chai",
                        MoTaDayDu = "1 Thùng = 20 Hộp = 80 Chai",
                        CacCapDonVi = new ObservableCollection<UnitLevel>
                        {
                            new UnitLevel { CapBac = 1, DonViId = 1, TenDonVi = "Thùng", QuyDoiVeDonViCoBan = 80 },
                            new UnitLevel { CapBac = 2, DonViId = 2, TenDonVi = "Hộp", QuyDoiVeDonViCoBan = 4 },
                            new UnitLevel { CapBac = 3, DonViId = 3, TenDonVi = "Chai", QuyDoiVeDonViCoBan = 1 }
                        }
                    },
                    new ProductUnitSet
                    {
                        Id = 2,
                        TenBoQuyDoi = "Bộ Bao-Kg",
                        DonViCoBanId = 5,
                        TenDonViCoBan = "Kg",
                        MoTaDayDu = "1 Bao = 50 Kg",
                        CacCapDonVi = new ObservableCollection<UnitLevel>
                        {
                            new UnitLevel { CapBac = 1, DonViId = 4, TenDonVi = "Bao", QuyDoiVeDonViCoBan = 50 },
                            new UnitLevel { CapBac = 2, DonViId = 5, TenDonVi = "Kg", QuyDoiVeDonViCoBan = 1 }
                        }
                    },
                    new ProductUnitSet
                    {
                        Id = 3,
                        TenBoQuyDoi = "Bộ Thùng-Túi-Gói",
                        DonViCoBanId = 8,
                        TenDonViCoBan = "Gói",
                        MoTaDayDu = "1 Thùng = 24 Túi = 240 Gói",
                        CacCapDonVi = new ObservableCollection<UnitLevel>
                        {
                            new UnitLevel { CapBac = 1, DonViId = 1, TenDonVi = "Thùng", QuyDoiVeDonViCoBan = 240 },
                            new UnitLevel { CapBac = 2, DonViId = 7, TenDonVi = "Túi", QuyDoiVeDonViCoBan = 10 },
                            new UnitLevel { CapBac = 3, DonViId = 8, TenDonVi = "Gói", QuyDoiVeDonViCoBan = 1 }
                        }
                    },
                    new ProductUnitSet
                    {
                        Id = 4,
                        TenBoQuyDoi = "Đơn vị đơn - Chai",
                        DonViCoBanId = 3,
                        TenDonViCoBan = "Chai",
                        MoTaDayDu = "Bán lẻ theo Chai",
                        CacCapDonVi = new ObservableCollection<UnitLevel>
                        {
                            new UnitLevel { CapBac = 1, DonViId = 3, TenDonVi = "Chai", QuyDoiVeDonViCoBan = 1 }
                        }
                    },
                    new ProductUnitSet
                    {
                        Id = 5,
                        TenBoQuyDoi = "Đơn vị đơn - Lít",
                        DonViCoBanId = 6,
                        TenDonViCoBan = "Lít",
                        MoTaDayDu = "Bán theo Lít",
                        CacCapDonVi = new ObservableCollection<UnitLevel>
                        {
                            new UnitLevel { CapBac = 1, DonViId = 6, TenDonVi = "Lít", QuyDoiVeDonViCoBan = 1 }
                        }
                    }
                };
            }
            return _productUnitSets;
        }

        // CRUD cho Unit
        public static void AddUnit(Unit unit)
        {
            unit.Id = _nextUnitId++;
            _units.Add(unit);
        }

        public static void UpdateUnit(Unit updatedUnit)
        {
            var unit = _units.FirstOrDefault(u => u.Id == updatedUnit.Id);
            if (unit != null)
            {
                unit.TenDonVi = updatedUnit.TenDonVi;
                unit.MoTa = updatedUnit.MoTa;
            }
        }

        public static void DeleteUnit(int id)
        {
            var unit = _units.FirstOrDefault(u => u.Id == id);
            if (unit != null) _units.Remove(unit);
        }

        // CRUD cho UnitConversion
        public static void AddConversion(UnitConversion conversion)
        {
            conversion.Id = _nextConversionId++;
            _conversions.Add(conversion);
        }

        public static void UpdateConversion(UnitConversion updatedConversion)
        {
            var conversion = _conversions.FirstOrDefault(c => c.Id == updatedConversion.Id);
            if (conversion != null)
            {
                conversion.DonViLonId = updatedConversion.DonViLonId;
                conversion.TenDonViLon = updatedConversion.TenDonViLon;
                conversion.DonViNhoId = updatedConversion.DonViNhoId;
                conversion.TenDonViNho = updatedConversion.TenDonViNho;
                conversion.TyLeQuyDoi = updatedConversion.TyLeQuyDoi;
                conversion.MoTa = updatedConversion.MoTa;
            }
        }

        public static void DeleteConversion(int id)
        {
            var conversion = _conversions.FirstOrDefault(c => c.Id == id);
            if (conversion != null) _conversions.Remove(conversion);
        }

        // CRUD cho ProductUnitSet
        public static void AddProductUnitSet(ProductUnitSet set)
        {
            set.Id = _nextSetId++;
            _productUnitSets.Add(set);
        }

        public static void UpdateProductUnitSet(ProductUnitSet updatedSet)
        {
            var set = _productUnitSets.FirstOrDefault(s => s.Id == updatedSet.Id);
            if (set != null)
            {
                set.TenBoQuyDoi = updatedSet.TenBoQuyDoi;
                set.DonViCoBanId = updatedSet.DonViCoBanId;
                set.TenDonViCoBan = updatedSet.TenDonViCoBan;
                set.MoTaDayDu = updatedSet.MoTaDayDu;
                set.CacCapDonVi = updatedSet.CacCapDonVi;
            }
        }

        public static void DeleteProductUnitSet(int id)
        {
            var set = _productUnitSets.FirstOrDefault(s => s.Id == id);
            if (set != null) _productUnitSets.Remove(set);
        }

        // Helper: Tính toán quy đổi
        public static decimal ConvertToBaseUnit(int productUnitSetId, int fromUnitId, decimal quantity)
        {
            var set = _productUnitSets.FirstOrDefault(s => s.Id == productUnitSetId);
            if (set == null) return quantity;

            var level = set.CacCapDonVi.FirstOrDefault(l => l.DonViId == fromUnitId);
            return level != null ? quantity * level.QuyDoiVeDonViCoBan : quantity;
        }

        public static decimal ConvertFromBaseUnit(int productUnitSetId, int toUnitId, decimal baseQuantity)
        {
            var set = _productUnitSets.FirstOrDefault(s => s.Id == productUnitSetId);
            if (set == null) return baseQuantity;

            var level = set.CacCapDonVi.FirstOrDefault(l => l.DonViId == toUnitId);
            return level != null ? baseQuantity / level.QuyDoiVeDonViCoBan : baseQuantity;
        }
    }
}