using FluentMigrator;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using trainStation_api.Trains;
using trainStation_api.Users;

namespace trainStation_api.Tickets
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
        [Column("price")]
        public int Price { get; set; }

                //        .WithColumn("ticketNumber").AsString(50).NotNullable().Unique()
                //.WithColumn("userId").AsInt32().NotNullable()
                //.WithColumn("trainId").AsInt32().NotNullable()
                //.WithColumn("seatNumber").AsString(10).Nullable()
                //.WithColumn("price").AsDecimal(10, 2).NotNullable()
                //.WithColumn("status").AsString(20).NotNullable().WithDefaultValue("active")
                //.WithColumn("purchaseDate").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentDateTime)
                //.WithColumn("createdAt").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentDateTime)
                //.WithColumn("updatedAt").AsDateTime().Nullable();

    }
}
