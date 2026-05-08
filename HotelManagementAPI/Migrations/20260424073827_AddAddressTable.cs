using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelManagementAPI.Migrations
{
    public partial class AddAddressTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropColumn(
                name: "Address",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "City",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "Country",
                table: "Hotels");

            migrationBuilder.AddColumn<int>(
                name: "AddressId",
                table: "Hotels",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Addresses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Street = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostalCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Addresses", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Hotels_AddressId",
                table: "Hotels",
                column: "AddressId");

            migrationBuilder.AddForeignKey(
                name: "FK_Hotels_Addresses_AddressId",
                table: "Hotels",
                column: "AddressId",
                principalTable: "Addresses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Hotels_Addresses_AddressId",
                table: "Hotels");

            migrationBuilder.DropTable(
                name: "Addresses");

            migrationBuilder.DropIndex(
                name: "IX_Hotels_AddressId",
                table: "Hotels");

            migrationBuilder.DropColumn(
                name: "AddressId",
                table: "Hotels");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Hotels",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "Hotels",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Country",
                table: "Hotels",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.InsertData(
                table: "Guests",
                columns: new[] { "Id", "Address", "City", "Country", "CreatedAt", "Email", "FirstName", "LastName", "PassportNumber", "Phone" },
                values: new object[,]
                {
                    { 1, "789 Oak Avenue", "Hanoi", "Vietnam", new DateTime(2026, 4, 23, 3, 44, 32, 684, DateTimeKind.Utc).AddTicks(2142), "john@example.com", "John", "Doe", "E12345678", "0901234567" },
                    { 2, "321 Elm Street", "Ho Chi Minh", "Vietnam", new DateTime(2026, 4, 23, 3, 44, 32, 684, DateTimeKind.Utc).AddTicks(2144), "jane@example.com", "Jane", "Smith", "E87654321", "0912345678" },
                    { 3, "654 Pine Road", "Da Nang", "Vietnam", new DateTime(2026, 4, 23, 3, 44, 32, 684, DateTimeKind.Utc).AddTicks(2146), "michael@example.com", "Michael", "Johnson", "E11223344", "0923456789" }
                });

            migrationBuilder.InsertData(
                table: "Hotels",
                columns: new[] { "Id", "Address", "City", "Country", "CreatedAt", "Email", "Name", "Phone", "StarRating" },
                values: new object[,]
                {
                    { 1, "123 Main Street", "Hanoi", "Vietnam", new DateTime(2026, 4, 23, 3, 44, 32, 684, DateTimeKind.Utc).AddTicks(2063), "info@paradise.com", "Hotel Paradise", "0243-123-4567", 5 },
                    { 2, "456 Beach Road", "Da Nang", "Vietnam", new DateTime(2026, 4, 23, 3, 44, 32, 684, DateTimeKind.Utc).AddTicks(2065), "info@sunshine.com", "Sunshine Resort", "0236-456-7890", 4 }
                });

            migrationBuilder.InsertData(
                table: "RoomTypes",
                columns: new[] { "Id", "Description", "MaxOccupancy", "Name" },
                values: new object[,]
                {
                    { 1, "Single Bed Room", 1, "Single" },
                    { 2, "Double Bed Room", 2, "Double" },
                    { 3, "Luxury Suite", 4, "Suite" }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "CreatedAt", "Description", "HotelId", "IsAvailable", "PricePerNight", "RoomNumber", "RoomTypeId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 4, 23, 3, 44, 32, 684, DateTimeKind.Utc).AddTicks(2098), "Cozy Single Room", 1, true, 50m, "101", 1 },
                    { 2, new DateTime(2026, 4, 23, 3, 44, 32, 684, DateTimeKind.Utc).AddTicks(2100), "Cozy Single Room", 1, true, 50m, "102", 1 },
                    { 3, new DateTime(2026, 4, 23, 3, 44, 32, 684, DateTimeKind.Utc).AddTicks(2102), "Spacious Double Room", 1, true, 80m, "201", 2 },
                    { 4, new DateTime(2026, 4, 23, 3, 44, 32, 684, DateTimeKind.Utc).AddTicks(2104), "Spacious Double Room", 1, true, 80m, "202", 2 },
                    { 5, new DateTime(2026, 4, 23, 3, 44, 32, 684, DateTimeKind.Utc).AddTicks(2106), "Luxury Suite with Ocean View", 1, true, 150m, "301", 3 },
                    { 6, new DateTime(2026, 4, 23, 3, 44, 32, 684, DateTimeKind.Utc).AddTicks(2107), "Beach Single Room", 2, true, 45m, "S101", 1 },
                    { 7, new DateTime(2026, 4, 23, 3, 44, 32, 684, DateTimeKind.Utc).AddTicks(2109), "Beach Double Room", 2, true, 75m, "S201", 2 },
                    { 8, new DateTime(2026, 4, 23, 3, 44, 32, 684, DateTimeKind.Utc).AddTicks(2111), "Beachfront Suite", 2, true, 130m, "S301", 3 }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "CheckInDate", "CheckOutDate", "CreatedAt", "GuestId", "Notes", "NumberOfGuests", "RoomId", "Status", "TotalPrice" },
                values: new object[] { 1, new DateTime(2026, 4, 28, 3, 44, 32, 684, DateTimeKind.Utc).AddTicks(2169), new DateTime(2026, 5, 1, 3, 44, 32, 684, DateTimeKind.Utc).AddTicks(2182), new DateTime(2026, 4, 23, 3, 44, 32, 684, DateTimeKind.Utc).AddTicks(2188), 1, "Special request for late checkout", 2, 3, "Confirmed", 240m });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "CheckInDate", "CheckOutDate", "CreatedAt", "GuestId", "Notes", "NumberOfGuests", "RoomId", "Status", "TotalPrice" },
                values: new object[] { 2, new DateTime(2026, 4, 26, 3, 44, 32, 684, DateTimeKind.Utc).AddTicks(2190), new DateTime(2026, 4, 28, 3, 44, 32, 684, DateTimeKind.Utc).AddTicks(2191), new DateTime(2026, 4, 23, 3, 44, 32, 684, DateTimeKind.Utc).AddTicks(2192), 2, "Non-smoking room", 1, 1, "Confirmed", 100m });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "CheckInDate", "CheckOutDate", "CreatedAt", "GuestId", "Notes", "NumberOfGuests", "RoomId", "Status", "TotalPrice" },
                values: new object[] { 3, new DateTime(2026, 5, 3, 3, 44, 32, 684, DateTimeKind.Utc).AddTicks(2193), new DateTime(2026, 5, 6, 3, 44, 32, 684, DateTimeKind.Utc).AddTicks(2194), new DateTime(2026, 4, 23, 3, 44, 32, 684, DateTimeKind.Utc).AddTicks(2195), 3, "Honeymoon suite request", 4, 5, "Pending", 450m });
        }
    }
}
