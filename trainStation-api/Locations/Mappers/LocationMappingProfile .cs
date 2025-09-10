using AutoMapper;
using trainStation_api.Locations.Dtos;
using trainStation_api.Locations.Models;

namespace trainStation_api.Locations.Mappers
{
    public class LocationMappingProfile:Profile
    {
        public LocationMappingProfile()
        {
            CreateMap<LocationRequest, Location>();
            CreateMap<Location, LocationResponse>();
        }
    }
}
