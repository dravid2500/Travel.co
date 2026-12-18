using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace assignment.Migrations
{
    /// <inheritdoc />
    public partial class AddHotelImageUrl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Hotels",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "Flights",
                columns: new[] { "Id", "Airline", "ArrivalCity", "ArrivalTime", "AvailableSeats", "DepartureCity", "DepartureTime", "Price" },
                values: new object[,]
                {
                    { 1, "Fly Regular", "Maltor", new DateTime(2027, 1, 10, 12, 0, 0, 0, DateTimeKind.Utc), 120, "Ordinarius", new DateTime(2027, 1, 10, 9, 0, 0, 0, DateTimeKind.Utc), 350m },
                    { 2, "Humming Bird", "Tropical Central", new DateTime(2027, 1, 12, 12, 0, 0, 0, DateTimeKind.Utc), 100, "Ordinarius", new DateTime(2027, 1, 12, 10, 0, 0, 0, DateTimeKind.Utc), 280m },
                    { 3, "Portal Skylines", "Square 5", new DateTime(2027, 1, 15, 9, 15, 0, 0, DateTimeKind.Utc), 80, "Ordinarius", new DateTime(2027, 1, 15, 8, 0, 0, 0, DateTimeKind.Utc), 160m },
                    { 4, "Fly Regular", "Ordinarius", new DateTime(2027, 1, 18, 18, 0, 0, 0, DateTimeKind.Utc), 110, "Maltor", new DateTime(2027, 1, 18, 11, 0, 0, 0, DateTimeKind.Utc), 370m },
                    { 5, "Humming Bird", "Plateau", new DateTime(2027, 1, 20, 15, 0, 0, 0, DateTimeKind.Utc), 90, "Tropical Central", new DateTime(2027, 1, 20, 14, 0, 0, 0, DateTimeKind.Utc), 130m }
                });

            migrationBuilder.InsertData(
                table: "Hotels",
                columns: new[] { "Id", "Address", "Amenities", "AvailableRooms", "City", "ImageUrl", "Name", "PricePerNight", "Rating" },
                values: new object[,]
                {
                    { 1, "98 Commoner Street", new List<string> { "Wi-Fi", "Pool" }, 20, "Ordinarius", "https://images.unsplash.com/photo-1551882547-ff40c63fe5fa", "Regular Hotel", 150m, 4 },
                    { 2, "25 Mountain Climb", new List<string> { "Wi-Fi", "Parking" }, 15, "Plateau", "https://images.unsplash.com/photo-1455587734955-081b22074882", "Mount Inn", 120m, 3 },
                    { 3, "50 Sand Avenue", new List<string> { "Wi-Fi", "Pool", "Gym" }, 12, "Tropical Central", "https://images.unsplash.com/photo-1584132967334-10e028bd69f7", "La costa pacífica", 210m, 5 },
                    { 4, "12 Old Street", new List<string> { "Wi-Fi", "Restaurant" }, 10, "Maltor", "https://images.unsplash.com/photo-1690314749019-2754cc7bfac9", "Great Suites", 175m, 4 },
                    { 5, "30 Street Avenue", new List<string> { "Parking", "Breakfast" }, 18, "Square 5", "https://images.unsplash.com/photo-1670915198844-51975abf6955?q=80&w=1110&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=NHwxMjA3fDA%3D", "ThePrairie Comfort Hotel", 110m, 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Flights",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Hotels");
        }
    }
}
