using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelManagementAPI.Migrations
{
    public partial class UpdateBooking : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "NumberOfNights",
                table: "Bookings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Rating",
                table: "Bookings",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Review",
                table: "Bookings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "expectedCheckOutDate",
                table: "Bookings",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 6, 2, 43, 32, 675, DateTimeKind.Utc).AddTicks(7822));

            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 6, 2, 43, 32, 675, DateTimeKind.Utc).AddTicks(7824));

            migrationBuilder.UpdateData(
                table: "Admins",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 6, 2, 43, 32, 675, DateTimeKind.Utc).AddTicks(7844));

            migrationBuilder.UpdateData(
                table: "Admins",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 6, 2, 43, 32, 675, DateTimeKind.Utc).AddTicks(7846));

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 6, 2, 43, 32, 675, DateTimeKind.Utc).AddTicks(7970));

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 6, 2, 43, 32, 675, DateTimeKind.Utc).AddTicks(7974));

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 6, 2, 43, 32, 675, DateTimeKind.Utc).AddTicks(7978));

            migrationBuilder.UpdateData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 6, 2, 43, 32, 675, DateTimeKind.Utc).AddTicks(7942));

            migrationBuilder.UpdateData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 6, 2, 43, 32, 675, DateTimeKind.Utc).AddTicks(7945));

            migrationBuilder.UpdateData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 6, 2, 43, 32, 675, DateTimeKind.Utc).AddTicks(7947));

            migrationBuilder.UpdateData(
                table: "HotelAdmins",
                keyColumns: new[] { "AdminId", "HotelId" },
                keyValues: new object[] { 1, 1 },
                column: "AssignedAt",
                value: new DateTime(2026, 5, 6, 2, 43, 32, 675, DateTimeKind.Utc).AddTicks(7885));

            migrationBuilder.UpdateData(
                table: "HotelAdmins",
                keyColumns: new[] { "AdminId", "HotelId" },
                keyValues: new object[] { 2, 2 },
                column: "AssignedAt",
                value: new DateTime(2026, 5, 6, 2, 43, 32, 675, DateTimeKind.Utc).AddTicks(7886));

            migrationBuilder.UpdateData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 6, 2, 43, 32, 675, DateTimeKind.Utc).AddTicks(7867));

            migrationBuilder.UpdateData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 6, 2, 43, 32, 675, DateTimeKind.Utc).AddTicks(7869));

            migrationBuilder.UpdateData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 6, 2, 43, 32, 675, DateTimeKind.Utc).AddTicks(7906));

            migrationBuilder.UpdateData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 6, 2, 43, 32, 675, DateTimeKind.Utc).AddTicks(7908));

            migrationBuilder.UpdateData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 6, 2, 43, 32, 675, DateTimeKind.Utc).AddTicks(7910));

            migrationBuilder.UpdateData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 6, 2, 43, 32, 675, DateTimeKind.Utc).AddTicks(7912));

            migrationBuilder.UpdateData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 6, 2, 43, 32, 675, DateTimeKind.Utc).AddTicks(7913));

            migrationBuilder.UpdateData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 6, 2, 43, 32, 675, DateTimeKind.Utc).AddTicks(7915));

            migrationBuilder.UpdateData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 6, 2, 43, 32, 675, DateTimeKind.Utc).AddTicks(7917));

            migrationBuilder.UpdateData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 6, 2, 43, 32, 675, DateTimeKind.Utc).AddTicks(7918));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NumberOfNights",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "Rating",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "Review",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "expectedCheckOutDate",
                table: "Bookings");

            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1763));

            migrationBuilder.UpdateData(
                table: "Addresses",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1765));

            migrationBuilder.UpdateData(
                table: "Admins",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1787));

            migrationBuilder.UpdateData(
                table: "Admins",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1789));

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(2002));

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(2006));

            migrationBuilder.UpdateData(
                table: "Bookings",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(2009));

            migrationBuilder.UpdateData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1916));

            migrationBuilder.UpdateData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1962));

            migrationBuilder.UpdateData(
                table: "Guests",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1965));

            migrationBuilder.UpdateData(
                table: "HotelAdmins",
                keyColumns: new[] { "AdminId", "HotelId" },
                keyValues: new object[] { 1, 1 },
                column: "AssignedAt",
                value: new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1837));

            migrationBuilder.UpdateData(
                table: "HotelAdmins",
                keyColumns: new[] { "AdminId", "HotelId" },
                keyValues: new object[] { 2, 2 },
                column: "AssignedAt",
                value: new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1839));

            migrationBuilder.UpdateData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1814));

            migrationBuilder.UpdateData(
                table: "Hotels",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1816));

            migrationBuilder.UpdateData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1864));

            migrationBuilder.UpdateData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1868));

            migrationBuilder.UpdateData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1870));

            migrationBuilder.UpdateData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1872));

            migrationBuilder.UpdateData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1874));

            migrationBuilder.UpdateData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1876));

            migrationBuilder.UpdateData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1878));

            migrationBuilder.UpdateData(
                table: "Rooms",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2026, 5, 4, 3, 17, 46, 996, DateTimeKind.Utc).AddTicks(1880));
        }
    }
}
