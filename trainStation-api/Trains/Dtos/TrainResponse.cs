namespace trainStation_api.Trains.Dtos
{
    public class TrainResponse
    {
        public int Id { get; set; }
        public string TrainCode { get; set; }
        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }

        public int DepartureLocationId { get; set; }
        public int ArrivalLocationId { get; set; }

        public string? DepartureStationName { get; set; }
        public string? ArrivalStationName { get; set; }
    }
}
