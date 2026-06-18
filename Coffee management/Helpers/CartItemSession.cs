namespace Coffee_management.Helpers
{
    public class CartItemSession
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public int SoLuong { get; set; }
        public decimal GiaBan { get; set; }
        public int? MaSize { get; set; }
        public decimal ThanhTien => GiaBan * SoLuong; // Thêm thuộc tính ThanhTien
    }
}
