using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace trainStation_api.Locations.Models
{
    [Table("locations")]
    public class Location
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("stationName")]
        public string StationName { get; set; }

        [Required]
        [Column("city")]
        public string City { get; set; }

        [Required]
        [Column("createdAt")]
        public DateTime CreatedAt { get; set; }
    }
}
