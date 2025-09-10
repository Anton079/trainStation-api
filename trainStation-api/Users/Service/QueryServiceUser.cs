using AutoMapper;
using trainStation_api.Users.Dtos;
using trainStation_api.Users.Exceptions;
using trainStation_api.Users.Repository;

namespace trainStation_api.Users.Service
{
    public class QueryServiceUser : IQueryServiceUser
    {
        private readonly IUserRepo _repo;
        private readonly IMapper _mapper;

        public QueryServiceUser(IUserRepo repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<GetAllUsersDto> GetAllAsync()
        {
            var response = await _repo.GetAllUsersAsync();
            if (response != null)
                return response;

            throw new UserNotFoundException();
        }

        public async Task<UserResponse> GetByIdAsync(int id)
        {
            var user = await _repo.FindUserByIdAsync(id);
            if (user == null) throw new UserNotFoundException();
            return user;
        }

        public async Task<UserResponse> FindIfUserIsDisabled(int userId)
        {
            var user = await _repo.FindIfUserExistsAsync(userId);
            if (user == null)
                throw new UserNotFoundException();

            return _mapper.Map<UserResponse>(user);
        }

        public async Task<List<UserResponse>> GetAllDisabledUsers()
        {
            var result = await _repo.GetAllDisabledAsync();
            if (result == null || !result.Any())
                throw new UserNotFoundException();

            return result;
        }
    }
}
