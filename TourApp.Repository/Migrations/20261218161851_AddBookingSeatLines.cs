using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TourApp.Repository.Migrations
{
    /// <inheritdoc />
    public partial class AddBookingSeatLines : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Bookings_PricePerSeat",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "PricePerSeat",
                table: "Bookings");

            migrationBuilder.CreateTable(
                name: "BookingSeatLines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    SeatCount = table.Column<int>(type: "int", nullable: false),
                    PricePerSeat = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookingSeatLines", x => x.Id);
                    table.CheckConstraint("CK_BookingSeatLines_PricePerSeat", "[PricePerSeat] > 0 AND [PricePerSeat] <= 100000");
                    table.CheckConstraint("CK_BookingSeatLines_SeatCount", "[SeatCount] > 0 AND [SeatCount] <= 1000");
                    table.ForeignKey(
                        name: "FK_BookingSeatLines_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookingSeatLines_BookingId",
                table: "BookingSeatLines",
                column: "BookingId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BookingSeatLines");

            migrationBuilder.AddColumn<decimal>(
                name: "PricePerSeat",
                table: "Bookings",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Bookings_PricePerSeat",
                table: "Bookings",
                sql: "[PricePerSeat] > 0 AND [PricePerSeat] <= 100000");
        }
    }
}
