namespace Bakery.ViewModels
{
    public class CartItem
    {
        public int MaSanPham {  get; set; } 
        public string AnhMinhHoa { get; set; }
        public string TenSanPham { get; set;}
        public double GiaBan {  get; set; }
        public int SoLuong { get; set; }
        public double ThanhTien => GiaBan * SoLuong;
    }
}
