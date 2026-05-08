using Microsoft.EntityFrameworkCore;
using HotelManagementAPI.Models;

namespace HotelManagementAPI.Data
{
    public class HotelDbContext : DbContext
    {
        public HotelDbContext(DbContextOptions<HotelDbContext> options) : base(options)
        {
        }

        public DbSet<Address>? Addresses { get; set; }
        public DbSet<Admin>? Admins { get; set; }
        public DbSet<Hotel>? Hotels { get; set; }
        public DbSet<HotelAdmin>? HotelAdmins { get; set; }
        public DbSet<Room>? Rooms { get; set; }
        public DbSet<RoomType>? RoomTypes { get; set; }
        public DbSet<Guest>? Guests { get; set; }
        public DbSet<Booking>? Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Address
            modelBuilder.Entity<Address>()
                .HasMany(a => a.Hotels)
                .WithOne(h => h.Address)
                .HasForeignKey(h => h.AddressId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Hotel
            modelBuilder.Entity<Hotel>()
                .HasMany(h => h.Rooms)
                .WithOne(r => r.Hotel)
                .HasForeignKey(r => r.HotelId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Room
            modelBuilder.Entity<Room>()
                .HasMany(r => r.Bookings)
                .WithOne(b => b.Room)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Room>()
                .HasOne(r => r.RoomType)
                .WithMany(rt => rt.Rooms)
                .HasForeignKey(r => r.RoomTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure Guest
            modelBuilder.Entity<Guest>()
                .HasMany(g => g.Bookings)
                .WithOne(b => b.Guest)
                .HasForeignKey(b => b.GuestId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Booking
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Guest)
                .WithMany(g => g.Bookings)
                .HasForeignKey(b => b.GuestId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Room)
                .WithMany(r => r.Bookings)
                .HasForeignKey(b => b.RoomId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure HotelAdmin (Many-to-Many)
            modelBuilder.Entity<HotelAdmin>()
                .HasOne(ha => ha.Admin)
                .WithMany(a => a.HotelAdmins)
                .HasForeignKey(ha => ha.AdminId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<HotelAdmin>()
                .HasOne(ha => ha.Hotel)
                .WithMany(h => h.HotelAdmins)
                .HasForeignKey(ha => ha.HotelId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure composite key for HotelAdmin
            modelBuilder.Entity<HotelAdmin>()
                .HasKey(ha => new { ha.AdminId, ha.HotelId });

            // Seed data
            modelBuilder.Entity<RoomType>().HasData(
                new RoomType { Id = 1, Name = "Single", Description = "Cozy room for one person", MaxOccupancy = 1 },
                new RoomType { Id = 2, Name = "Double", Description = "Spacious room for two people", MaxOccupancy = 2 },
                new RoomType { Id = 3, Name = "Suite", Description = "Luxury suite with extra amenities", MaxOccupancy = 4 }
            );
            
            modelBuilder.Entity<Address>().HasData(
                new Address { Id = 1, Street = "123 Main Street", City = "Hanoi", State = "Hanoi", Country = "Vietnam", PostalCode = "100000", CreatedAt = DateTime.UtcNow },
                new Address { Id = 2, Street = "456 Beach Road", City = "Da Nang", State = "Da Nang", Country = "Vietnam", PostalCode = "550000", CreatedAt = DateTime.UtcNow }
            );
            
            modelBuilder.Entity<Admin>().HasData(
                new Admin { Id = 1, FirstName = "Super", LastName = "Admin", Email = "superadmin@example.com", Phone = "0123456789", Password = "hashedpassword", Role = "SuperAdmin", IsActive = true, CreatedAt = DateTime.UtcNow },
                new Admin { Id = 2, FirstName = "Hotel", LastName = "Manager", Email = "manager@example.com", Phone = "0987654321", Password = "hashedpassword", Role = "Manager", IsActive = true, CreatedAt = DateTime.UtcNow }
            );
            
            modelBuilder.Entity<Hotel>().HasData(
                new Hotel { Id = 1, Name = "Hotel Paradise", AddressId = 1, Phone = "0243-123-4567", Email = "info@paradise.com", StarRating = 5, CreatedAt = DateTime.UtcNow },
                new Hotel { Id = 2, Name = "Sunshine Resort", AddressId = 2, Phone = "0236-456-7890", Email = "info@sunshine.com", StarRating = 4, CreatedAt = DateTime.UtcNow }
            );
            
            modelBuilder.Entity<HotelAdmin>().HasData(
                new HotelAdmin { AdminId = 1, HotelId = 1 },
                new HotelAdmin { AdminId = 2, HotelId = 2 }
            );
            
            modelBuilder.Entity<Room>().HasData(
                new Room { Id = 1, HotelId = 1, RoomTypeId = 1, RoomNumber = "101", PricePerNight = 50.9m, IsAvailable = true, Description = "Cozy Single Room", CreatedAt = DateTime.UtcNow },
                new Room { Id = 2, HotelId = 1, RoomTypeId = 1, RoomNumber = "102", PricePerNight = 50.1m, IsAvailable = true, Description = "Cozy Single Room", CreatedAt = DateTime.UtcNow },
                new Room { Id = 3, HotelId = 1, RoomTypeId = 2, RoomNumber = "201", PricePerNight = 80.2m, IsAvailable = true, Description = "Spacious Double Room", CreatedAt = DateTime.UtcNow },
                new Room { Id = 4, HotelId = 1, RoomTypeId = 2, RoomNumber = "202", PricePerNight = 80.0m, IsAvailable = true, Description = "Spacious Double Room", CreatedAt = DateTime.UtcNow },
                new Room { Id = 5, HotelId = 1, RoomTypeId = 3, RoomNumber = "301", PricePerNight = 150.0m, IsAvailable = true, Description = "Luxury Suite with Ocean View", CreatedAt = DateTime.UtcNow },
                new Room { Id = 6, HotelId = 2, RoomTypeId = 1, RoomNumber = "S101", PricePerNight = 45.0m, IsAvailable = true, Description = "Beach Single Room", CreatedAt = DateTime.UtcNow },
                new Room { Id = 7, HotelId = 2, RoomTypeId = 2, RoomNumber = "S201", PricePerNight = 75.0m, IsAvailable = true, Description = "Beach Double Room", CreatedAt = DateTime.UtcNow },
                new Room { Id = 8, HotelId = 2, RoomTypeId = 3, RoomNumber = "S301", PricePerNight = 130.0m, IsAvailable = true, Description = "Beachfront Suite", CreatedAt = DateTime.UtcNow }
            );
            
            modelBuilder.Entity<Guest>().HasData(
                new Guest { Id = 1, FirstName = "John", LastName = "Doe", Email = "john@example.com", Phone = "0901234567", Address = "789 Oak Avenue", City = "Hanoi", Country = "Vietnam", PassportNumber = "E12345678", CreatedAt = DateTime.UtcNow },
                new Guest { Id = 2, FirstName = "Jane", LastName = "Smith", Email = "jane@example.com", Phone = "0912345678", Address = "321 Elm Street", City = "Ho Chi Minh", Country = "Vietnam", PassportNumber = "E87654321", CreatedAt = DateTime.UtcNow },
                new Guest { Id = 3, FirstName = "Michael", LastName = "Johnson", Email = "michael@example.com", Phone = "0923456789", Address = "654 Pine Road", City = "Da Nang", Country = "Vietnam", PassportNumber = "E11223344", CreatedAt = DateTime.UtcNow }
            );
            
            modelBuilder.Entity<Booking>().HasData(
                new Booking { Id = 1, GuestId = 1, RoomId = 3, CheckInDate = new DateTime(2026, 4, 28), CheckOutDate = new DateTime(2026, 5, 1), NumberOfGuests = 2, TotalPrice = 2403.3m, Status = "Confirmed", Notes = "Special request for late checkout", CreatedAt = DateTime.UtcNow },
                new Booking { Id = 2, GuestId = 2, RoomId = 1, CheckInDate = new DateTime(2026, 4, 26), CheckOutDate = new DateTime(2026, 4, 28), NumberOfGuests = 1, TotalPrice = 100.0m, Status = "Confirmed", Notes = "Non-smoking room", CreatedAt = DateTime.UtcNow },
                new Booking { Id = 3, GuestId = 3, RoomId = 5, CheckInDate = new DateTime(2026, 5, 3), CheckOutDate = new DateTime(2026, 5, 6), NumberOfGuests = 4, TotalPrice = 450.0m, Status = "Pending", Notes = "Honeymoon suite request", CreatedAt = DateTime.UtcNow }
            );
        }
    }
}
