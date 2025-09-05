using Bakery.Models;
using Bakery.Repository;
using Microsoft.AspNetCore.Mvc;
namespace Bakery.ViewComponents
{
    public class LoaiSpMenuViewComponent : ViewComponent
    {
        private readonly ILoaiSpRepository _loaiSp;
        public LoaiSpMenuViewComponent(ILoaiSpRepository loaiSpRepository)
        {
            _loaiSp = loaiSpRepository;
        }
        public IViewComponentResult Invoke()
        {
            var loaisp = _loaiSp.GetAllLoaiSp().OrderBy(x => x.TenTheLoai);
            return View(loaisp);
        }

    }
}
