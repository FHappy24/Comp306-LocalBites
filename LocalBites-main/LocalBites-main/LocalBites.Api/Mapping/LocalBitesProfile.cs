using AutoMapper;
using LocalBites.Api.Models;
using LocalBites.Api.DTOs;

namespace LocalBites.Api.Mapping;

public sealed class LocalBitesProfile : Profile
{
    public LocalBitesProfile()
    {
        CreateMap<Restaurant, RestaurantDto>();
        CreateMap<CreateRestaurantDto, Restaurant>()
            .ForMember(x => x.Id, o => o.Ignore());
        CreateMap<ReplaceRestaurantDto, Restaurant>()
            .ForMember(x => x.Id, o => o.Ignore());
        CreateMap<Location, LocationDto>();
        CreateMap<CreateLocationDto, Location>()
            .ForMember(x => x.Id, o => o.Ignore());
        CreateMap<ReplaceLocationDto, Location>()
            .ForMember(x => x.Id, o => o.Ignore());
        CreateMap<Inspection, InspectionDto>();
        CreateMap<CreateInspectionDto, Inspection>()
            .ForMember(x => x.Id, o => o.Ignore());
        CreateMap<ReplaceInspectionDto, Inspection>()
            .ForMember(x => x.Id, o => o.Ignore());
    }
}
