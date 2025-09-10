using trainStation_api.Tickets.Dtos;
using trainStation_api.Users.Dtos;

namespace trainStation_api.Users.Service
{
    public interface ICommandServiceUser
    {
        //crud user
        Task<UserResponse> CreateAsync(UserRequest user);
        Task<UserResponse> UpdateUser(int id, UserUpdateRequest update);
        Task<UserResponse> DeleteUser(int id);

        //update delete tickets
        Task<TicketResponse> CreateTicket(int userId, TicketCreateRequest request);
        Task<TicketResponse> UpdateTicket(int id, TicketUpdateRequest update);
        Task<TicketResponse> DeleteTicket(int id);

        Task<UserResponse> DisableUser(int id);
        Task<UserResponse> EnableUser(int id);
    }
}
