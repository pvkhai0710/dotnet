//order service implementation of order service interface
using HotelManagementAPI.Data;
using HotelManagementAPI.Models;
using HotelManagementAPI.Repositories;
using HotelManagementAPI.Dtos;

namespace HotelManagementAPI.Services
{
    public class OrderService : IOrderService
    {
        private readonly IRepository<Room> _roomRepository;
        private readonly IRepository<Booking> _bookingRepository;
        private readonly HotelDbContext _context;

        public OrderService(IRepository<Room> roomRepository, IRepository<Booking> bookingRepository, HotelDbContext context)
        {
            _roomRepository = roomRepository;
            _bookingRepository = bookingRepository;
            _context = context;
        }

        public async Task<OrderResponseDto> CreateOrderAsync(OrderDto orderDto)
        {
            var orderResponse = new OrderResponseDto();
            var bookings = new List<Booking>();

            if (orderDto?.OrderRoomsDto == null || orderDto.OrderRoomsDto.Count == 0)
            {
                return orderResponse;
            }

            if (orderDto.DateRanges?.StartDate == null || orderDto.DateRanges.EndDate == null || orderDto.DateRanges.EndDate <= orderDto.DateRanges.StartDate)
            {
                return orderResponse;
            }

            var checkInDate = orderDto.DateRanges.StartDate.Value;
            var checkOutDate = orderDto.DateRanges.EndDate.Value;
            var numberOfNights = (int)(checkOutDate - checkInDate).TotalDays;

            // Get room IDs to fetch prices from DB
            var roomIds = orderDto.OrderRoomsDto.Select(r => r.Id).ToList();
            var roomsFromDb = await _roomRepository.GetAllAsync();
            var roomsDict = roomsFromDb.Where(r => roomIds.Contains(r.Id)).ToDictionary(r => r.Id, r => r);

            decimal totalOrderPrice = 0;

            foreach (var orderRoom in orderDto.OrderRoomsDto)
            {
                if (!roomsDict.TryGetValue(orderRoom.Id, out var roomFromDb))
                {
                    continue; // Skip if room not found
                }

                var totalPrice = roomFromDb.PricePerNight * numberOfNights;
                totalOrderPrice += totalPrice;

                var booking = new Booking
                {
                    GuestId = orderDto.GuestId,
                    RoomId = orderRoom.Id,
                    CheckInDate = checkInDate,
                    CheckOutDate = checkOutDate,
                    NumberOfGuests = orderDto.NumberOfGuests,
                    TotalPrice = totalPrice,
                    Status = "Pending",
                    NumberOfNights = numberOfNights,
                    CreatedAt = DateTime.UtcNow
                };

                await _bookingRepository.AddAsync(booking);
                bookings.Add(booking);
            }

            await _bookingRepository.SaveAsync();

            // Map bookings to DTO
            orderResponse.Bookings = bookings.Select(b => new BookingResponseDto
            {
                Id = b.Id,
                GuestId = b.GuestId,
                RoomId = b.RoomId,
                CheckInDate = b.CheckInDate,
                CheckOutDate = b.CheckOutDate,
                NumberOfGuests = b.NumberOfGuests,
                TotalPrice = b.TotalPrice,
                Status = b.Status,
                NumberOfNights = b.NumberOfNights,
                CreatedAt = b.CreatedAt
            }).ToList();

            orderResponse.TotalOrderPrice = totalOrderPrice;

            return orderResponse;
        }
    }
}