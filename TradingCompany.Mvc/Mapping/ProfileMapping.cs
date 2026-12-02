
using AutoMapper;
using TradingCompany.Dto;
using TradingCompany.Mvc.Models;

namespace TradingCompany.Mvc.Mapping
{
    public class ProfileMapping : Profile
    {
        public ProfileMapping()
        {
            CreateMap<UserDto, ProfileEditViewModel>();

            CreateMap<ProfileEditViewModel, UpdateProfileDto>()
                .ForMember(
                    destination => destination.PhotoPath,
                    options => options.Ignore());
        }
    }
}

