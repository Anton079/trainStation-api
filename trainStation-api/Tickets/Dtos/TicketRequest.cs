namespace trainStation_api.Tickets.Dtos
{
    public class TicketRequest
    {
        public int UserId { get; set; }
        public int TrainId { get; set; }
        public int Price { get; set; }
    }
}
