using AutoMapper;
using trainStation_api.Users.Dtos;
using trainStation_api.Users.Models;

namespace trainStation_api.Users.Mappers
{
    public class UserMappingProfile:Profile
    {
        public UserMappingProfile()
        {
            CreateMap<UserRequest, User>();
            CreateMap<User, UserResponse>();

            CreateMap<UserUpdateRequest, User>()
               .ForAllMembers(opt => opt.Condition((src, dest, member) => member != null));
        }
    }
}
