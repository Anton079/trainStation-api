using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using trainStation_api.Locations.Models;
using trainStation_api.Tickets.Models;

namespace trainStation_api.Trains.Models
{
    [Table("trains")]
    public class Train
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("trainCode")]
        public string TrainCode { get; set; }

        [Required]
        [Column("departureTime")]
        public DateTime DepartureTime { get; set; }

        [Required]
        [Column("arrivalTime")]
        public DateTime ArrivalTime { get; set; }

        [Required]
        [Column("departureLocationId")]
        public int DepartureLocationId { get; set; }
        public Location DepartureLocation { get; set; }

        [Required]
        [Column("arrivalLocationId")]
        public int ArrivalLocationId { get; set; }
        public Location ArrivalLocation { get; set; }

        [Required]
        [Column("totalSeats")]
        public int TotalSeats { get; set; }

        [Required]
        [Column("availableSeats")]
        public int AvailableSeats { get; set; }

        [Required]
        [Column("status")]
        public string Status { get; set; }

        [Required]
        [Column("createdAt")]
        public DateTime CreatedAt { get; set; }

        [Required]
        [Column("updatedAt")]
        public DateTime UpdatedAt { get; set; }



        public List<Ticket> Tickets { get; set; } = new();

    }
}
