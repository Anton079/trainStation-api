using trainStation_api.Users.Dtos;
using trainStation_api.Users.Models;
using trainStation_api.Tickets.Dtos;
using trainStation_api.Tickets.Dtos;

namespace trainStation_api.Users.Repository
{
    public interface IUserRepo
    {
        Task<GetAllUsersDto> GetAllUsersAsync();
        Task<UserResponse> FindUserByNameAsync(string fullName);
        Task<UserResponse> FindUserByIdAsync(int id);
        Task<UserResponse> CreateUserAsync(UserRequest request);
        Task<UserResponse> UpdateUserAsync(int id, UserUpdateRequest update);
        Task<UserResponse> DeleteUserAsync(int id);

        Task<User> FindIfUserExistsAsync(int userId);
        Task<List<UserResponse>> GetAllDisabledAsync();
        Task<UserResponse> DisableUserAsync(int id);
        Task<UserResponse> EnableUserAsync(int id);

        Task<TicketResponse> CreateTicketAsync(int userId, TicketCreateRequest request);
        Task<TicketResponse> FindTicketByIdAsync(int id);
        Task<TicketResponse> UpdateTicketAsync(int id, TicketUpdateRequest update);
        Task<TicketResponse> DeleteTicketAsync(int id);
    }
}
