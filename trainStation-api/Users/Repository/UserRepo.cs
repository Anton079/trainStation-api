using AutoMapper;
using Microsoft.EntityFrameworkCore;
using trainStation_api.Data;
using trainStation_api.Users.Dtos;
using trainStation_api.Users.Models;
using trainStation_api.Tickets.Models;
using trainStation_api.Tickets.Dtos;

namespace trainStation_api.Users.Repository
{
    public class UserRepo : IUserRepo
    {
        private readonly AppDbContext _ctx;
        private readonly IMapper _mapper;

        public UserRepo(AppDbContext ctx, IMapper mapper)
        {
            _ctx = ctx;
            _mapper = mapper;
        }

        public async Task<GetAllUsersDto> GetAllUsersAsync()
        {
            var users = await _ctx.Users
                                  .AsNoTracking()
                                  .ToListAsync();

            var mapped = _mapper.Map<List<UserResponse>>(users);
            return new GetAllUsersDto { ListUsers = mapped };
        }

        public async Task<UserResponse> FindUserByNameAsync(string fullName)
        {
            var user = await _ctx.Users
                                 .AsNoTracking()
                                 .FirstOrDefaultAsync(u => u.FullName == fullName);

            return _mapper.Map<UserResponse>(user);
        }

        public async Task<UserResponse> FindUserByIdAsync(int id)
        {
            var user = await _ctx.Users
                                 .AsNoTracking()
                                 .FirstOrDefaultAsync(u => u.Id == id);

            return _mapper.Map<UserResponse>(user);
        }

        public async Task<UserResponse> CreateUserAsync(UserRequest request)
        {
            var entity = _mapper.Map<User>(request);

            await _ctx.Users.AddAsync(entity);
            await _ctx.SaveChangesAsync();

            return _mapper.Map<UserResponse>(entity);
        }

        public async Task<UserResponse> UpdateUserAsync(int id, UserUpdateRequest update)
        {
            var exist = await _ctx.Users.FindAsync(id);
            if (exist == null) return null!;

            if (!string.IsNullOrWhiteSpace(update.FullName))
                exist.FullName = update.FullName;

            if (!string.IsNullOrWhiteSpace(update.Email))
                exist.Email = update.Email;

            if (!string.IsNullOrWhiteSpace(update.Password))
                exist.Password = update.Password;

            if (!string.IsNullOrWhiteSpace(update.Phone))
                exist.Phone = update.Phone;

            _ctx.Users.Update(exist);
            await _ctx.SaveChangesAsync();

            return _mapper.Map<UserResponse>(exist);
        }

        public async Task<UserResponse> DeleteUserAsync(int id)
        {
            var user = await _ctx.Users.FindAsync(id);
            if (user == null) return null!;

            _ctx.Users.Remove(user);
            await _ctx.SaveChangesAsync();

            return _mapper.Map<UserResponse>(user);
        }

        public async Task<User> FindIfUserExistsAsync(int userId)
        {
            return await _ctx.Users.FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<List<UserResponse>> GetAllDisabledAsync()
        {
            var users = await _ctx.Users
                                  .Where(u => !u.IsActive)
                                  .AsNoTracking()
                                  .ToListAsync();

            return _mapper.Map<List<UserResponse>>(users);
        }

        public async Task<UserResponse> DisableUserAsync(int id)
        {
            var user = await _ctx.Users.FindAsync(id);
            if (user == null) return null!;

            user.IsActive = false;

            _ctx.Users.Update(user);
            await _ctx.SaveChangesAsync();

            return _mapper.Map<UserResponse>(user);
        }

        public async Task<UserResponse> EnableUserAsync(int id)
        {
            var user = await _ctx.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (user == null) return null!;

            user.IsActive = true;

            _ctx.Users.Update(user);
            await _ctx.SaveChangesAsync();

            return _mapper.Map<UserResponse>(user);
        }

        public async Task<TicketResponse> FindTicketByIdAsync(int id)
        {
            var ticket = await _ctx.Tickets
                                   .Include(t => t.User)
                                   .Include(t => t.Train)
                                   .AsNoTracking()
                                   .FirstOrDefaultAsync(t => t.Id == id);

            return _mapper.Map<TicketResponse>(ticket);
        }

        public async Task<TicketResponse> CreateTicketAsync(int userId, TicketCreateRequest request)
        {
            var ticket = new Ticket
            {
                TicketNumber = 0,
                UserId = userId,
                TrainId = request.TrainId,
                SeatNumber = request.SeatNumber ?? 0,
                Price = request.Price,
                Status = string.IsNullOrWhiteSpace(request.Status) ? "active" : request.Status,
                PurchaseDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var lastNumber = await _ctx.Tickets
                .OrderByDescending(t => t.TicketNumber)
                .Select(t => (int?)t.TicketNumber)
                .FirstOrDefaultAsync() ?? 0;
            ticket.TicketNumber = lastNumber + 1;

            await _ctx.Tickets.AddAsync(ticket);
            await _ctx.SaveChangesAsync();

            return _mapper.Map<TicketResponse>(ticket);
        }

        public async Task<TicketResponse> UpdateTicketAsync(int id, TicketUpdateRequest update)
        {
            var exist = await _ctx.Tickets.FindAsync(id);
            if (exist == null) return null!;

            if (update.TrainId.HasValue)
                exist.TrainId = update.TrainId.Value;

            if (update.SeatNumber.HasValue)
                exist.SeatNumber = update.SeatNumber.Value;

            if (update.Price.HasValue)
                exist.Price = update.Price.Value;

            if (!string.IsNullOrWhiteSpace(update.Status))
                exist.Status = update.Status;

            _ctx.Tickets.Update(exist);
            await _ctx.SaveChangesAsync();

            return _mapper.Map<TicketResponse>(exist);
        }

        public async Task<TicketResponse> DeleteTicketAsync(int id)
        {
            var ticket = await _ctx.Tickets.FindAsync(id);
            if (ticket == null) return null!;

            _ctx.Tickets.Remove(ticket);
            await _ctx.SaveChangesAsync();

            return _mapper.Map<TicketResponse>(ticket);
        }
    }
}
