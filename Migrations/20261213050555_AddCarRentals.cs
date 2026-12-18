using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace assignment.Migrations
{
    /// <inheritdoc />
    public partial class AddCarRentals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CarRentals",
                columns: table => new
                {
                    CarRentalId = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RentalCompany = table.Column<string>(type: "text", nullable: false),
                    CarModel = table.Column<string>(type: "text", nullable: false),
                    CarType = table.Column<string>(type: "text", nullable: false),
                    PickupLocation = table.Column<string>(type: "text", nullable: false),
                    PricePerDay = table.Column<decimal>(type: "numeric", nullable: false),
                    CarsAvailable = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarRentals", x => x.CarRentalId);
                });

            migrationBuilder.InsertData(
                table: "CarRentals",
                columns: new[] { "CarRentalId", "CarModel", "CarType", "CarsAvailable", "PickupLocation", "PricePerDay", "RentalCompany" },
                values: new object[,]
                {
                    { 1, "Toyota Corolla", "Economy", 10, "Ordinarius", 45m, "Regular Rentals" },
                    { 2, "Honda Civic", "Compact", 8, "Maltor", 55m, "Hummingbird Cars" },
                    { 3, "Ford Explorer", "SUV", 5, "Tropical Central", 85m, "Portal Auto Rentals" },
                    { 4, "BMW 3 Series", "Luxury", 3, "Plateau", 110m, "Regular Rentals" },
                    { 5, "Jeep Wrangler", "SUV", 4, "Square 5", 95m, "Hummingbird Cars" }
                });

            migrationBuilder.UpdateData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImageUrl",
                value: "https://images.unsplash.com/photo-1670915198844-51975abf6955?q=80&w=1110&auto=format&fit=crop");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CarRentals");

            migrationBuilder.UpdateData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 1,
                column: "Amenities",
                value: new List<string> { "Wi-Fi", "Pool" });

            migrationBuilder.UpdateData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 2,
                column: "Amenities",
                value: new List<string> { "Wi-Fi", "Parking" });

            migrationBuilder.UpdateData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 3,
                column: "Amenities",
                value: new List<string> { "Wi-Fi", "Pool", "Gym" });

            migrationBuilder.UpdateData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 4,
                column: "Amenities",
                value: new List<string> { "Wi-Fi", "Restaurant" });

            migrationBuilder.UpdateData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Amenities", "ImageUrl" },
                values: new object[] { new List<string> { "Parking", "Breakfast" }, "https://images.unsplash.com/photo-1670915198844-51975abf6955?q=80&w=1110&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=NHwxMjA3fDA%3D" });
        }
    }
}
