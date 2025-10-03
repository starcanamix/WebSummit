using AutoMapper;
using Inovatec.WebSummit.Models.Entity;
using Inovatec.WebSummit.Models.ViewModels;

namespace Inovatec.WebSummit.ServiceInitializer
{
    public class AutoMapping : Profile
    {
        public AutoMapping()
        {
            CreateMap<User, UserViewModel>().ReverseMap();
            CreateMap<User, UserProfileModel>().ReverseMap();
        }
    }
}