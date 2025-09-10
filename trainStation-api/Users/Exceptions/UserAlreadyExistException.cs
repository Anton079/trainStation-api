using trainStation_api.System.Exceptions;

namespace trainStation_api.Users.Exceptions
{
    public class UserAlreadyExistException:Exception
    {
        public UserAlreadyExistException():base(ExceptionMessage.UserAlreadyExistException) { }
    }
}
