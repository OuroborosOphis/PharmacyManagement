using AutoMapper;

namespace PTITJS.PharmacyManagement.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Domain.Entities.Medicine, Dtos.MedicineDto>().ReverseMap();
            CreateMap<Domain.Entities.User, Dtos.UserDto>().ReverseMap();
        }
    }
}
