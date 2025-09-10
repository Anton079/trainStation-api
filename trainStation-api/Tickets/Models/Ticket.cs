using FluentMigrator;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using trainStation_api.Trains.Models;
using trainStation_api.Users.Models;

namespace trainStation_api.Tickets.Models
{
    [Table("tickets")]
    public class Ticket
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("ticketNumber")]
        public int TicketNumber { get; set; }

        [Required]
        [Column("userId")]
        public int UserId { get; set; }
        public User User { get; set; }

        [Required]
        [Column("trainId")]
        public int TrainId { get; set; }
        public Train Train { get; set; }

        [Required]
        [Column("seatNumber")]
        public int SeatNumber { get; set; }

        [Required]
        [Column("price")]
        public int Price { get; set; }

        [Required]
        [Column("status")]
        public string Status { get; set; }

        [Required]
        [Column("purchaseDate")]
        public DateTime PurchaseDate { get; set; }

        [Required]
        [Column("createdAt")]
        public DateTime CreatedAt { get; set; }

        [Required]
        [Column("updatedAt")]
        public DateTime UpdatedAt { get; set; }

    }
}
