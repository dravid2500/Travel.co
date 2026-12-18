
using assignment.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace assignment.Data;

public class ApplicationDbContext : IdentityDbContext<IdentityUser>
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Flight> Flights { get; set; }
    public DbSet<Hotel> Hotels { get; set; }
    public DbSet<CarRental> CarRentals { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<HotelReview> HotelReviews { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<HotelReview>()
            .HasIndex(r => new { r.HotelId, r.UserId })
            .IsUnique();

        modelBuilder.Entity<HotelReview>()
            .HasOne(r => r.Hotel)
            .WithMany()
            .HasForeignKey(r => r.HotelId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Hotel>()
            .PrimitiveCollection(h => h.Amenities)
            .Metadata.SetValueComparer(
                new Microsoft.EntityFrameworkCore.ChangeTracking.ValueComparer<List<string>>(
                    (a, b) => a != null && b != null && a.SequenceEqual(b),
                    a => a == null ? 0 : a.Aggregate(0, (hash, item) => HashCode.Combine(hash, item)),
                    a => a == null ? new List<string>() : a.ToList()
                )
            );

        // Seed 5 flights
        modelBuilder.Entity<Flight>().HasData(
            new Flight
            {
                Id = 1,
                Airline = "Fly Regular",
                DepartureCity = "Ordinarius",
                ArrivalCity = "Maltor",
                DepartureTime = new DateTime(2027, 1, 10, 9, 0, 0, DateTimeKind.Utc),
                ArrivalTime = new DateTime(2027, 1, 10, 12, 0, 0, DateTimeKind.Utc),
                Price = 350,
                AvailableSeats = 120
            },
            new Flight
            {
                Id = 2,
                Airline = "Humming Bird",
                DepartureCity = "Ordinarius",
                ArrivalCity = "Tropical Central",
                DepartureTime = new DateTime(2027, 1, 12, 10, 0, 0, DateTimeKind.Utc),
                ArrivalTime = new DateTime(2027, 1, 12, 12, 0, 0, DateTimeKind.Utc),
                Price = 280,
                AvailableSeats = 100
            },
            new Flight
            {
                Id = 3,
                Airline = "Portal Skylines",
                DepartureCity = "Ordinarius",
                ArrivalCity = "Square 5",
                DepartureTime = new DateTime(2027, 1, 15, 8, 0, 0, DateTimeKind.Utc),
                ArrivalTime = new DateTime(2027, 1, 15, 9, 15, 0, DateTimeKind.Utc),
                Price = 160,
                AvailableSeats = 80
            },
            new Flight
            {
                Id = 4,
                Airline = "Fly Regular",
                DepartureCity = "Maltor",
                ArrivalCity = "Ordinarius",
                DepartureTime = new DateTime(2027, 1, 18, 11, 0, 0, DateTimeKind.Utc),
                ArrivalTime = new DateTime(2027, 1, 18, 18, 0, 0, DateTimeKind.Utc),
                Price = 370,
                AvailableSeats = 110
            },
            new Flight
            {
                Id = 5,
                Airline = "Humming Bird",
                DepartureCity = "Tropical Central",
                ArrivalCity = "Plateau",
                DepartureTime = new DateTime(2027, 1, 20, 14, 0, 0, DateTimeKind.Utc),
                ArrivalTime = new DateTime(2027, 1, 20, 15, 0, 0, DateTimeKind.Utc),
                Price = 130,
                AvailableSeats = 90
            }
        );

        // Seed 5 hotels
        modelBuilder.Entity<Hotel>().HasData(
            new Hotel
            {
                Id = 1,
                Name = "Regular Hotel",
                City = "Ordinarius",
                Address = "98 Commoner Street",
                ImageUrl = "https://images.unsplash.com/photo-1551882547-ff40c63fe5fa",
                PricePerNight = 150,
                AvailableRooms = 20,
                Rating = 4,
                Amenities = new List<string> { "Wi-Fi", "Pool" }
            },
            new Hotel
            {
                Id = 2,
                Name = "Mount Inn",
                City = "Plateau",
                Address = "25 Mountain Climb",
                ImageUrl = "https://images.unsplash.com/photo-1455587734955-081b22074882",
                PricePerNight = 120,
                AvailableRooms = 15,
                Rating = 3,
                Amenities = new List<string> { "Wi-Fi", "Parking" }
            },
            new Hotel
            {
                Id = 3,
                Name = "La costa pacífica",
                City = "Tropical Central",
                Address = "50 Sand Avenue",
                ImageUrl = "https://images.unsplash.com/photo-1584132967334-10e028bd69f7",
                PricePerNight = 210,
                AvailableRooms = 12,
                Rating = 5,
                Amenities = new List<string> { "Wi-Fi", "Pool", "Gym" }
            },
            new Hotel
            {
                Id = 4,
                Name = "Great Suites",
                City = "Maltor",
                Address = "12 Old Street",
                ImageUrl = "https://images.unsplash.com/photo-1690314749019-2754cc7bfac9",
                PricePerNight = 175,
                AvailableRooms = 10,
                Rating = 4,
                Amenities = new List<string> { "Wi-Fi", "Restaurant" }
            },
            new Hotel
            {
                Id = 5,
                Name = "ThePrairie Comfort Hotel",
                City = "Square 5",
                Address = "30 Street Avenue",
                ImageUrl = "https://images.unsplash.com/photo-1670915198844-51975abf6955?q=80&w=1110&auto=format&fit=crop",
                PricePerNight = 110,
                AvailableRooms = 18,
                Rating = 3,
                Amenities = new List<string> { "Parking", "Breakfast" }
            }
        );

        // Seed 6 car rentals
        modelBuilder.Entity<CarRental>().HasData(
            new CarRental
            {
                CarRentalId = 1,
                RentalCompany = "Regular Rentals",
                CarModel = "Toyota Corolla",
                CarType = "Economy",
                PickupLocation = "Ordinarius",
                PricePerDay = 45,
                CarsAvailable = 10,
                ImageUrl = null
            },
            new CarRental
            {
                CarRentalId = 2,
                RentalCompany = "Hummingbird Cars",
                CarModel = "Honda Civic",
                CarType = "Compact",
                PickupLocation = "Maltor",
                PricePerDay = 55,
                CarsAvailable = 8,
                ImageUrl = null
            },
            new CarRental
            {
                CarRentalId = 3,
                RentalCompany = "Portal Auto Rentals",
                CarModel = "Ford Explorer",
                CarType = "SUV",
                PickupLocation = "Tropical Central",
                PricePerDay = 85,
                CarsAvailable = 5,
                ImageUrl = null
            },
            new CarRental
            {
                CarRentalId = 4,
                RentalCompany = "Regular Rentals",
                CarModel = "BMW 3 Series",
                CarType = "Luxury",
                PickupLocation = "Plateau",
                PricePerDay = 110,
                CarsAvailable = 3,
                ImageUrl = null
            },
            new CarRental
            {
                CarRentalId = 5,
                RentalCompany = "Hummingbird Cars",
                CarModel = "Jeep Wrangler",
                CarType = "SUV",
                PickupLocation = "Square 5",
                PricePerDay = 95,
                CarsAvailable = 4,
                ImageUrl = null
            },
            new CarRental
            {
                CarRentalId = 6,
                RentalCompany = "Portal Auto Rentals",
                CarModel = "Mazda",
                CarType = "Compact",
                PickupLocation = "Ordinarius",
                PricePerDay = 60,
                CarsAvailable = 6,
                ImageUrl = "https://images.unsplash.com/photo-1643142311296-304953706775?q=80&w=1170&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=NHwxMjA3fDA%3D"
            }
        );
    }
}
