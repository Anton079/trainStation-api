using FluentMigrator;
using System.Data;

namespace trainStation_api.Data.Migrations
{
    [Migration(20250903001)]
    public class CreateSchema : Migration
    {
        public override void Up()
        {
            Create.Table("users")
                .WithColumn("id").AsInt32().PrimaryKey().Identity()
                .WithColumn("fullName").AsString(255).NotNullable()
                .WithColumn("email").AsString(255).NotNullable().Unique()
                .WithColumn("password").AsString(500).NotNullable()
                .WithColumn("phone").AsString(20).Nullable()
                .WithColumn("createdAt").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentDateTime)
                .WithColumn("updatedAt").AsDateTime().Nullable();

            Create.Table("locations")
                .WithColumn("id").AsInt32().PrimaryKey().Identity()
                .WithColumn("stationName").AsString(255).NotNullable()
                .WithColumn("city").AsString(100).Nullable()
                .WithColumn("createdAt").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentDateTime);

            Create.Index("IX_Locations_StationCode")
                .OnTable("locations")
                .OnColumn("stationCode")
                .Unique();

            Create.Table("trains")
                .WithColumn("id").AsInt32().PrimaryKey().Identity()
                .WithColumn("trainCode").AsString(50).NotNullable().Unique()
                .WithColumn("trainName").AsString(255).Nullable()
                .WithColumn("departureTime").AsDateTime().NotNullable()
                .WithColumn("arrivalTime").AsDateTime().NotNullable()
                .WithColumn("departureLocationId").AsInt32().NotNullable()
                .WithColumn("arrivalLocationId").AsInt32().NotNullable()
                .WithColumn("totalSeats").AsInt32().NotNullable().WithDefaultValue(100)
                .WithColumn("availableSeats").AsInt32().NotNullable().WithDefaultValue(100)
                .WithColumn("status").AsString(20).NotNullable().WithDefaultValue("active")
                .WithColumn("createdAt").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentDateTime)
                .WithColumn("updatedAt").AsDateTime().Nullable();

            Create.ForeignKey("FK_Trains_DepartureLocation")
                .FromTable("trains").ForeignColumn("departureLocationId")
                .ToTable("locations").PrimaryColumn("id")
                .OnDelete(Rule.None);

            Create.ForeignKey("FK_Trains_ArrivalLocation")
                .FromTable("trains").ForeignColumn("arrivalLocationId")
                .ToTable("locations").PrimaryColumn("id")
                .OnDelete(Rule.None);

            Create.Index("IX_Trains_DepartureLocation")
                .OnTable("trains")
                .OnColumn("departureLocationId");

            Create.Index("IX_Trains_ArrivalLocation")
                .OnTable("trains")
                .OnColumn("arrivalLocationId");

            Create.Index("IX_Trains_DepartureTime")
                .OnTable("trains")
                .OnColumn("departureTime");

            Create.Table("tickets")
                .WithColumn("id").AsInt32().PrimaryKey().Identity()
                .WithColumn("ticketNumber").AsString(50).NotNullable().Unique()
                .WithColumn("userId").AsInt32().NotNullable()
                .WithColumn("trainId").AsInt32().NotNullable()
                .WithColumn("seatNumber").AsString(10).Nullable()
                .WithColumn("price").AsDecimal(10, 2).NotNullable()
                .WithColumn("status").AsString(20).NotNullable().WithDefaultValue("active")
                .WithColumn("purchaseDate").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentDateTime)
                .WithColumn("createdAt").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentDateTime)
                .WithColumn("updatedAt").AsDateTime().Nullable();

            Create.ForeignKey("FK_Tickets_User")
                .FromTable("tickets").ForeignColumn("userId")
                .ToTable("users").PrimaryColumn("id")
                .OnDelete(Rule.None);

            Create.ForeignKey("FK_Tickets_Train")
                .FromTable("tickets").ForeignColumn("trainId")
                .ToTable("trains").PrimaryColumn("id")
                .OnDelete(Rule.None);

            Create.Index("IX_Tickets_UserId")
                .OnTable("tickets")
                .OnColumn("userId");

            Create.Index("IX_Tickets_TrainId")
                .OnTable("tickets")
                .OnColumn("trainId");
        }

        public override void Down()
        {
            Delete.Index("IX_Tickets_TrainId").OnTable("tickets");
            Delete.Index("IX_Tickets_UserId").OnTable("tickets");
            Delete.Index("IX_Trains_DepartureTime").OnTable("trains");
            Delete.Index("IX_Trains_ArrivalLocation").OnTable("trains");
            Delete.Index("IX_Trains_DepartureLocation").OnTable("trains");
            Delete.Index("IX_Locations_StationCode").OnTable("locations");

            Delete.ForeignKey("FK_Tickets_Train").OnTable("tickets");
            Delete.ForeignKey("FK_Tickets_User").OnTable("tickets");
            Delete.ForeignKey("FK_Trains_ArrivalLocation").OnTable("trains");
            Delete.ForeignKey("FK_Trains_DepartureLocation").OnTable("trains");

            Delete.Table("tickets");
            Delete.Table("trains");
            Delete.Table("locations");
            Delete.Table("users");
        }
    }
}