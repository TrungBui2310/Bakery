using Bakery.Models;
namespace Bakery.Repository
{
    public class LoaiSpRepository : ILoaiSpRepository
    {
        private readonly QlbbContext _context;
        public LoaiSpRepository(QlbbContext context)
        {
            _context = context;
        }
        public Theloai Add(Theloai loaiSp)
        {
            _context.Theloais.Add(loaiSp);
            _context.SaveChanges();
            return loaiSp;
        }

        public Theloai Delete(string maloaiSp)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Theloai> GetAllLoaiSp()
        {
            return _context.Theloais;
        }

        public Theloai GetLoaiSp(string maloaiSp)
        {
            return _context.Theloais.Find(maloaiSp);
        }

        public Theloai Update(Theloai loaiSp)
        {
            _context.Update(loaiSp);
            _context.SaveChanges();
            return loaiSp;
        }
    }
}
