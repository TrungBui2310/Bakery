using AutoMapper;
using Bakery.Models;
using Bakery.ViewModels;

namespace Bakery.Helpers
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile() 
        {
            CreateMap<RegisterVM, Taikhoan>();
        
        }
    }
}
