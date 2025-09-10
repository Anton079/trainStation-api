using trainStation_api.System.Exceptions;

namespace trainStation_api.Users.Exceptions
{
    public class UserNotFoundException:Exception
    {
        public UserNotFoundException():base(ExceptionMessage.UserNotFoundException) { }
    }
}
