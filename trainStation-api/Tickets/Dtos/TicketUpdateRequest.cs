namespace trainStation_api.Tickets.Dtos
{
    public class TicketUpdateRequest
    {
        public int? TrainId { get; set; }
        public int? SeatNumber { get; set; }
        public int? Price { get; set; }
        public string? Status { get; set; }
    }
}
