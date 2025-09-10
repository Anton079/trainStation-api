using trainStation_api.Users.Dtos;

namespace trainStation_api.Users.Service
{
    public interface IQueryServiceUser
    {
        Task<GetAllUsersDto> GetAllAsync();
        Task<UserResponse> FindIfUserIsDisabled(int userId);
        Task<List<UserResponse>> GetAllDisabledUsers();
        Task<UserResponse> GetByIdAsync(int id);
    }
}
