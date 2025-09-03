namespace trainStation_api.Tickets.Dtos
{
    public class TicketResponse
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int TrainId { get; set; }
        public int Price { get; set; }
    }
}
