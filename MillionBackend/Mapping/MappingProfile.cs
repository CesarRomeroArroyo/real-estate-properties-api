using AutoMapper;
using MillionBackend.Dtos;
using MillionBackend.Models;

namespace MillionBackend.Mapping;

/// <summary>
/// AutoMapper profile for mapping between models and DTOs
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Property, PropertyListDto>()
            .ForMember(dest => dest.IdOwner, opt => opt.MapFrom(src => src.Owner.IdOwner))
            .ForMember(dest => dest.OwnerName, opt => opt.MapFrom(src => src.Owner.Name))
            .ForMember(dest => dest.Image, opt => opt.MapFrom(src => 
                src.PropertyImages.FirstOrDefault(img => img.Enabled) != null 
                    ? src.PropertyImages.First(img => img.Enabled).File 
                    : null));

        CreateMap<Property, PropertyDetailDto>()
            .ForMember(dest => dest.Image, opt => opt.MapFrom(src => 
                src.PropertyImages.FirstOrDefault(img => img.Enabled) != null 
                    ? src.PropertyImages.First(img => img.Enabled).File 
                    : null));

        CreateMap<Owner, OwnerDto>();

        CreateMap<PropertyTrace, PropertyTraceDto>();

        CreateMap<CreatePropertyDto, Property>()
            .ForMember(dest => dest.IdProperty, opt => opt.Ignore())
            .ForMember(dest => dest.PropertyImages, opt => opt.MapFrom(src => 
                string.IsNullOrEmpty(src.Image) 
                    ? new List<PropertyImage>() 
                    : new List<PropertyImage> 
                    { 
                        new PropertyImage { File = src.Image, Enabled = true } 
                    }))
            .ForMember(dest => dest.PropertyTraces, opt => opt.MapFrom(src => new List<PropertyTrace>()));

        CreateMap<CreateOwnerDto, Owner>()
            .ForMember(dest => dest.IdOwner, opt => opt.Ignore());

        CreateMap<UpdatePropertyDto, Property>()
            .ForMember(dest => dest.IdProperty, opt => opt.Ignore())
            .ForMember(dest => dest.PropertyImages, opt => opt.MapFrom(src => 
                string.IsNullOrEmpty(src.Image) 
                    ? new List<PropertyImage>() 
                    : new List<PropertyImage> 
                    { 
                        new PropertyImage { File = src.Image, Enabled = true } 
                    }))
            .ForMember(dest => dest.PropertyTraces, opt => opt.Ignore());

        CreateMap<UpdateOwnerDto, Owner>()
            .ForMember(dest => dest.IdOwner, opt => opt.Ignore());
    }
}

