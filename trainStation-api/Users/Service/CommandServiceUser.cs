using AutoMapper;
using trainStation_api.Users.Dtos;
using trainStation_api.Users.Exceptions;
using trainStation_api.Users.Repository;
using trainStation_api.Tickets.Dtos;
using trainStation_api.Tickets.Exceptions;

namespace trainStation_api.Users.Service
{
    public class CommandServiceUser : ICommandServiceUser
    {
        private readonly IUserRepo _userRepo;
        private readonly IMapper _mapper;

        public CommandServiceUser(IUserRepo userRepo, IMapper mapper)
        {
            _userRepo = userRepo;
            _mapper = mapper;
        }

        // USER CRUD

        public async Task<UserResponse> CreateAsync(UserRequest user)
        {
            var exists = await _userRepo.FindUserByNameAsync(user.FullName);
            if (exists == null)
                return await _userRepo.CreateUserAsync(user);
            throw new UserAlreadyExistException();
        }

        public async Task<UserResponse> UpdateUser(int id, UserUpdateRequest update)
        {
            var current = await _userRepo.FindUserByIdAsync(id);
            if (current != null)
                return await _userRepo.UpdateUserAsync(id, update);
            throw new UserNotFoundException();
        }

        public async Task<UserResponse> DeleteUser(int id)
        {
            var current = await _userRepo.FindUserByIdAsync(id);
            if (current != null)
                return await _userRepo.DeleteUserAsync(id);
            throw new UserNotFoundException();
        }

        // Tickets (Update, Delete)
        public async Task<TicketResponse> CreateTicket(int userId, TicketCreateRequest request)
        {
            var user = await _userRepo.FindUserByIdAsync(userId);
            if (user == null) throw new UserNotFoundException();
            return await _userRepo.CreateTicketAsync(userId, request);
        }
        public async Task<TicketResponse> UpdateTicket(int id, TicketUpdateRequest update)
        {
            var ticket = await _userRepo.FindTicketByIdAsync(id);
            if (ticket != null)
                return await _userRepo.UpdateTicketAsync(id, update);
            throw new TicketNotFoundException();
        }

        public async Task<TicketResponse> DeleteTicket(int id)
        {
            var ticket = await _userRepo.FindTicketByIdAsync(id);
            if (ticket != null)
                return await _userRepo.DeleteTicketAsync(id);
            throw new TicketNotFoundException();
        }

        // Admin

        public async Task<UserResponse> DisableUser(int id)
        {
            var existing = await _userRepo.FindUserByIdAsync(id);
            if (existing == null) throw new UserNotFoundException();
            return await _userRepo.DisableUserAsync(id);
        }

        public async Task<UserResponse> EnableUser(int id)
        {
            var existing = await _userRepo.FindUserByIdAsync(id);
            if (existing == null) throw new UserNotFoundException();
            return await _userRepo.EnableUserAsync(id);
        }
    }
}
