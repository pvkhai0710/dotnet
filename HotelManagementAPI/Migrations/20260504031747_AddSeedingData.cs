using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelManagementAPI.Migrations
{
    public partial class AddSeedingData : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Addresses",
                columns: new[] { "Id", "City", "Country", "CreatedAt", "PostalCode", "State", "Street" },
                values: new object[,]
                {
                    { 1, "Hanoi", "Vietnam", new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1763), "100000", "Hanoi", "123 Main Street" },
                    { 2, "Da Nang", "Vietnam", new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1765), "550000", "Da Nang", "456 Beach Road" }
                });

            migrationBuilder.InsertData(
                table: "Admins",
                columns: new[] { "Id", "CreatedAt", "Email", "FirstName", "IsActive", "LastName", "Password", "Phone", "Role" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1787), "superadmin@example.com", "Super", true, "Admin", "hashedpassword", "0123456789", "SuperAdmin" },
                    { 2, new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1789), "manager@example.com", "Hotel", true, "Manager", "hashedpassword", "0987654321", "Manager" }
                });

            migrationBuilder.InsertData(
                table: "Guests",
                columns: new[] { "Id", "Address", "City", "Country", "CreatedAt", "Email", "FirstName", "LastName", "PassportNumber", "Phone" },
                values: new object[,]
                {
                    { 1, "789 Oak Avenue", "Hanoi", "Vietnam", new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1916), "john@example.com", "John", "Doe", "E12345678", "0901234567" },
                    { 2, "321 Elm Street", "Ho Chi Minh", "Vietnam", new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1962), "jane@example.com", "Jane", "Smith", "E87654321", "0912345678" },
                    { 3, "654 Pine Road", "Da Nang", "Vietnam", new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1965), "michael@example.com", "Michael", "Johnson", "E11223344", "0923456789" }
                });

            migrationBuilder.InsertData(
                table: "RoomTypes",
                columns: new[] { "Id", "Description", "MaxOccupancy", "Name" },
                values: new object[,]
                {
                    { 1, "Cozy room for one person", 1, "Single" },
                    { 2, "Spacious room for two people", 2, "Double" },
                    { 3, "Luxury suite with extra amenities", 4, "Suite" }
                });

            migrationBuilder.InsertData(
                table: "Hotels",
                columns: new[] { "Id", "AddressId", "CreatedAt", "Email", "Name", "Phone", "StarRating" },
                values: new object[] { 1, 1, new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1814), "info@paradise.com", "Hotel Paradise", "0243-123-4567", 5 });

            migrationBuilder.InsertData(
                table: "Hotels",
                columns: new[] { "Id", "AddressId", "CreatedAt", "Email", "Name", "Phone", "StarRating" },
                values: new object[] { 2, 2, new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1816), "info@sunshine.com", "Sunshine Resort", "0236-456-7890", 4 });

            migrationBuilder.InsertData(
                table: "HotelAdmins",
                columns: new[] { "AdminId", "HotelId", "AssignedAt" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1837) },
                    { 2, 2, new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1839) }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "CreatedAt", "Description", "HotelId", "IsAvailable", "PricePerNight", "RoomNumber", "RoomTypeId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1864), "Cozy Single Room", 1, true, 50.9m, "101", 1 },
                    { 2, new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1868), "Cozy Single Room", 1, true, 50.1m, "102", 1 },
                    { 3, new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1870), "Spacious Double Room", 1, true, 80.2m, "201", 2 },
                    { 4, new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1872), "Spacious Double Room", 1, true, 80.0m, "202", 2 },
                    { 5, new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1874), "Luxury Suite with Ocean View", 1, true, 150.0m, "301", 3 },
                    { 6, new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1876), "Beach Single Room", 2, true, 45.0m, "S101", 1 },
                    { 7, new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1878), "Beach Double Room", 2, true, 75.0m, "S201", 2 },
                    { 8, new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1880), "Beachfront Suite", 2, true, 130.0m, "S301", 3 }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "CheckInDate", "CheckOutDate", "CreatedAt", "GuestId", "Notes", "NumberOfGuests", "RoomId", "Status", "TotalPrice" },
                values: new object[] { 1, new DateTime(2026, 4, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(2002), 1, "Special request for late checkout", 2, 3, "Confirmed", 2403.3m });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "CheckInDate", "CheckOutDate", "CreatedAt", "GuestId", "Notes", "NumberOfGuests", "RoomId", "Status", "TotalPrice" },
                values: new object[] { 2, new DateTime(2026, 4, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 4, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(2006), 2, "Non-smoking room", 1, 1, "Confirmed", 100.0m });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "CheckInDate", "CheckOutDate", "CreatedAt", "GuestId", "Notes", "NumberOfGuests", "RoomId", "Status", "TotalPrice" },
                values: new object[] { 3, new DateTime(2026, 5, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 5, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(2009), 3, "Honeymoon suite request", 4, 5, "Pending", 450.0m });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "HotelAdmins",
                keyColumns: new[] { "AdminId", "HotelId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "HotelAdmins",
                keyColumns: new[] { "AdminId", "HotelId" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Admins",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Admins",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "RoomTypes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
