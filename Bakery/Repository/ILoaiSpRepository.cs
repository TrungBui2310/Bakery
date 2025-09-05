using Bakery.Models;
namespace Bakery.Repository
{
    public interface ILoaiSpRepository
    {
        Theloai Add(Theloai loaiSp);
        Theloai Update(Theloai loaiSp);
        Theloai Delete(String maloaiSp);
        Theloai GetLoaiSp(String maloaiSp);
        IEnumerable<Theloai> GetAllLoaiSp();
    }
}
