namespace trainStation_api.Trains.Dtos
{
    public class TrainUpdateRequest
    {
        public string? TrainCode { get; set; }
        public DateTime? DepartureTime { get; set; }
        public DateTime? ArrivalTime { get; set; }
        public int? DepartureLocationId { get; set; }
        public int? ArrivalLocationId { get; set; }
    }
}
