using AutoMapper;
using Clinc_Api.DTOs.Clinics;
using Clinc_Api.Entities;

namespace Clinc_Api.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapClinincs();
        }

        private void MapClinincs()
        {
            CreateMap<Clinic,ClincDto>();
            CreateMap<CreateClinicDto,Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();
            CreateMap<UpdateClinicStatusDto, Clinic>();
        }
    }
    
}
