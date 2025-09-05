using Bakery.ViewModels;

public class CheckoutVM
{
    // Thông tin khách hàng
    public string NguoiNhan { get; set; }
    public string DiaChiNhan { get; set; }
    public string SoDienThoai { get; set; }

    // Thông tin giỏ hàng
    public List<CartItem> CartItems { get; set; } = new List<CartItem>();

    // Tổng tiền
    public decimal TongTien => (decimal)CartItems.Sum(p => p.ThanhTien);
}

