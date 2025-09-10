namespace trainStation_api.Tickets.Dtos
{
    public class TicketRequest
    {
        public int TicketNumber { get; set; }
        public int UserId { get; set; }
        public int TrainId { get; set; }
        public int SeatNumber { get; set; }
        public int Price { get; set; }
        public string Status { get; set; }
    }
}
