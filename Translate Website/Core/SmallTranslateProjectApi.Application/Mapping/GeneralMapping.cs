using AutoMapper;
using SmallTranslateProjectApi.Application.DtoforUI;
using SmallTranslateProjectApi.Domain.Entities;
using SmallTranslateProjectAPI.API.DtoforUI;

namespace SmallTranslateProjectAPI.API.Mapping
{
    public class GeneralMapping:Profile
    {
        public GeneralMapping()
        {
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<Translate,TranslateDto>().ReverseMap();
        }
    }
}
