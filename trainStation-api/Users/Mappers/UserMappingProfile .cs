using AutoMapper;
using trainStation_api.Users.Dtos;

namespace trainStation_api.Users.Mappers
{
    public class UserMappingProfile:Profile
    {
        public UserMappingProfile()
        {
            CreateMap<UserRequest, User>();
            CreateMap<User, UserResponse>();
        }
    }
}
