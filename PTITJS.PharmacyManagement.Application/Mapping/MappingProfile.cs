using AutoMapper;

namespace PTITJS.PharmacyManagement.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Add your mappings here, for example:
            CreateMap<Domain.Entities.Medicine, Dtos.MedicineDto>().ReverseMap();
        }
    }
}
