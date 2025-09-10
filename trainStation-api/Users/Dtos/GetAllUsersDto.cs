namespace trainStation_api.Users.Dtos
{
    public class GetAllUsersDto
    {
        public List<UserResponse> ListUsers { get; set; } = new();
    }
}
