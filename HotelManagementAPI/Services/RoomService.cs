using HotelManagementAPI.Data;
using HotelManagementAPI.Models;
using HotelManagementAPI.Repositories;
using HotelManagementAPI.Dtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace HotelManagementAPI.Services
{
    public class RoomService : IRoomService
    {
        private readonly IRepository<Room> _roomRepository;
        private readonly IRepository<Booking> _bookingRepository;
        private readonly HotelDbContext _context;

        public RoomService(IRepository<Room> roomRepository, IRepository<Booking> bookingRepository, HotelDbContext context)
        {
            _roomRepository = roomRepository;
            _bookingRepository = bookingRepository;
            _context = context;
        }

        public async Task<IEnumerable<RoomDto>> GetAllRoomsAsync()
        {
            Console.WriteLine($"RoomService: Fetching all rooms from repository"); // debug
            var rooms = await _roomRepository.GetAllAsync();
            return rooms.Select(room => new RoomDto
            {
                Id = room.Id,
                HotelId = room.HotelId,
                RoomTypeId = room.RoomTypeId,
                RoomNumber = room.RoomNumber,
                PricePerNight = room.PricePerNight,
                IsAvailable = room.IsAvailable,
                Description = room.Description,
                CreatedAt = room.CreatedAt
            });
        }

        public async Task<Room?> GetRoomByIdAsync(int id)
        {
            return await _roomRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<AvailableRoomDto>> GetAvailableRoomsAsync(DateTime checkIn, DateTime checkOut)
        {
            Console.WriteLine($"RoomService: Fetching available rooms for check-in: {checkIn}, check-out: {checkOut}"); // debug
            var allRooms = await _roomRepository.GetAllAsync();
            var bookings = await _bookingRepository.GetAllAsync();

            var bookedRoomIds = bookings
                .Where(b => b.Status != "Cancelled" && 
                           checkIn < b.CheckOutDate && 
                           checkOut > b.CheckInDate)
                .Select(b => b.RoomId)
                .ToList();

            var availableRooms = allRooms.Where(r => r.IsAvailable && !bookedRoomIds.Contains(r.Id));

            return availableRooms.Select(room => new AvailableRoomDto
            {
                Id = room.Id,
                HotelId = room.HotelId,
                RoomTypeId = room.RoomTypeId,
                RoomNumber = room.RoomNumber,
                PricePerNight = room.PricePerNight,
                IsAvailable = room.IsAvailable,
                Description = room.Description,
                CreatedAt = room.CreatedAt,
                Bookings = bookings
                    .Where(b => b.RoomId == room.Id)
                    .Select(b => new BookingInfoDto
                    {
                        RoomId = b.RoomId,
                        CheckInDate = b.CheckInDate,
                        CheckOutDate = b.CheckOutDate,
                        NumberOfGuests = b.NumberOfGuests,
                        Status = b.Status,
                        CreatedAt = b.CreatedAt
                    })
                    .ToList()
            });
        }

        public async Task<IEnumerable<RoomDto>> FilterRoomsAsync(FilterRoomDto filter)
        {
            var allRooms = await _roomRepository.GetAllAsync();
            var bookings = await _bookingRepository.GetAllAsync();

            var filteredRooms = allRooms.Where(room => room.IsAvailable);

            if (filter?.HotelId.HasValue == true)
            {
                filteredRooms = filteredRooms.Where(r => r.HotelId == filter.HotelId.Value);
            }

            if (filter?.RoomTypeId.HasValue == true)
            {
                filteredRooms = filteredRooms.Where(r => r.RoomTypeId == filter.RoomTypeId.Value);
            }

            if (filter?.Prices != null)
            {
                if (filter.Prices.MinPrice.HasValue)
                    filteredRooms = filteredRooms.Where(r => r.PricePerNight >= filter.Prices.MinPrice.Value);

                if (filter.Prices.MaxPrice.HasValue)
                    filteredRooms = filteredRooms.Where(r => r.PricePerNight <= filter.Prices.MaxPrice.Value);
            }

            if (filter?.Dates?.StartDate.HasValue == true && filter.Dates.EndDate.HasValue)
            {
                var checkIn = filter.Dates.StartDate.Value;
                var checkOut = filter.Dates.EndDate.Value;

                if (checkOut <= checkIn)
                {
                    return Enumerable.Empty<RoomDto>();
                }

                var bookedRoomIds = bookings
                    .Where(b => b.Status != "Cancelled" &&
                               checkIn < b.CheckOutDate &&
                               checkOut > b.CheckInDate)
                    .Select(b => b.RoomId)
                    .ToHashSet();

                filteredRooms = filteredRooms.Where(r => !bookedRoomIds.Contains(r.Id));
            }

            var pageNumber = filter?.PageNumber.GetValueOrDefault(1) ?? 1;
            if (pageNumber < 1)
                pageNumber = 1;

            var pageSize = filter?.PageSize.GetValueOrDefault(10) ?? 10;
            if (pageSize < 1)
                pageSize = 10;

            var pagedRooms = filteredRooms
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize);

            return pagedRooms.Select(room => new RoomDto
            {
                Id = room.Id,
                HotelId = room.HotelId,
                RoomTypeId = room.RoomTypeId,
                RoomNumber = room.RoomNumber,
                PricePerNight = room.PricePerNight,
                IsAvailable = room.IsAvailable,
                Description = room.Description,
                CreatedAt = room.CreatedAt
            });
        }

        public async Task<RoomDto> checkRoomExistByDay(int id, DateRangesDto dateRangesDto)
        {
            if (dateRangesDto?.StartDate == null || dateRangesDto.EndDate == null || dateRangesDto.EndDate <= dateRangesDto.StartDate)
            {
                return new RoomDto { Id = id, IsAvailable = false };
            }

            var room = await _context.Rooms
                .FromSqlRaw("SELECT * FROM Rooms WHERE Id = @id", new SqlParameter("@id", id))
                .AsNoTracking()
                .FirstOrDefaultAsync();

            if (room == null)
            {
                return new RoomDto { Id = id, IsAvailable = false };
            }

            var conflictCount = await _context.Bookings
                .FromSqlRaw("SELECT * FROM Bookings WHERE RoomId = @roomId AND Status != @status AND @startDate < CheckOutDate AND @endDate > CheckInDate",
                    new SqlParameter("@roomId", id),
                    new SqlParameter("@status", "Cancelled"),
                    new SqlParameter("@startDate", dateRangesDto.StartDate.Value),
                    new SqlParameter("@endDate", dateRangesDto.EndDate.Value))
                .AsNoTracking()
                .CountAsync();

            var conflictExists = conflictCount > 0;

            return new RoomDto
            {
                Id = room.Id,
                HotelId = room.HotelId,
                RoomTypeId = room.RoomTypeId,
                RoomNumber = room.RoomNumber,
                PricePerNight = room.PricePerNight,
                IsAvailable = room.IsAvailable && !conflictExists,
                Description = room.Description,
                CreatedAt = room.CreatedAt
            };
        }

        public async Task<Room> AddRoomAsync(Room room)
        {
            await _roomRepository.AddAsync(room);
            await _roomRepository.SaveAsync();
            return room;
        }

        public async Task UpdateRoomAsync(Room room)
        {
            await _roomRepository.UpdateAsync(room);
            await _roomRepository.SaveAsync();
        }

        public async Task DeleteRoomAsync(int id)
        {
            await _roomRepository.DeleteAsync(id);
            await _roomRepository.SaveAsync();
        }
    }
}
