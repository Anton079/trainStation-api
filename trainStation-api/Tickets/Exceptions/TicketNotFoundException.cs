using trainStation_api.System.Exceptions;

namespace trainStation_api.Tickets.Exceptions
{
    public class TicketNotFoundException:Exception
    {
        public TicketNotFoundException() : base(ExceptionMessage.TicketNotFoundException) { }
    }
}
