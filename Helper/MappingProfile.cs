// Helpers/MappingProfile.cs
using AutoMapper;
using DuyBranch.Models.DTO;
using DuyBranch.Models.Entities;

namespace DuyBranch.Helper;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<DonationProcess, RecentDonationDto>()
            .ForMember(dest => dest.DonorName,
                       opt => opt.MapFrom(src => src.Donor.FullName))
            .ForMember(dest => dest.BloodType,
                       opt => opt.MapFrom(src => src.Donor.Donor.BloodType))   // <── thêm .Donor
            .ForMember(dest => dest.VolumeMl,
                       opt => opt.MapFrom(src => src.Volume))
            .ForMember(dest => dest.DonationDate,
                       opt => opt.MapFrom(src => src.DonationDate
                                                   .ToDateTime(TimeOnly.MinValue)));
    }
}
