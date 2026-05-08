using HotelManagementAPI.Models;
using HotelManagementAPI.Repositories;

namespace HotelManagementAPI.Services
{
    public class BookingService : IBookingService
    {
        private readonly IRepository<Booking> _bookingRepository;

        public BookingService(IRepository<Booking> bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        public async Task<IEnumerable<Booking>> GetAllBookingsAsync()
        {
            return await _bookingRepository.GetAllAsync();
        }

        public async Task<Booking?> GetBookingByIdAsync(int id)
        {
            return await _bookingRepository.GetByIdAsync(id);
        }
        
        /*
        public async Task<IEnumerable<Booking>> GetBookingsByGuestIdAsync(int guestId)
        {
            var bookings = await _bookingRepository.GetAllAsync();
            return bookings.Where(b => b.GuestId == guestId);
        }

        public async Task<Booking> AddBookingAsync(Booking booking)
        {
            booking.CreatedAt = DateTime.UtcNow;
            await _bookingRepository.AddAsync(booking);
            await _bookingRepository.SaveAsync();
            return booking;
        }

        public async Task UpdateBookingAsync(Booking booking)
        {
            await _bookingRepository.UpdateAsync(booking);
            await _bookingRepository.SaveAsync();
        }

        public async Task DeleteBookingAsync(int id)
        {
            await _bookingRepository.DeleteAsync(id);
            await _bookingRepository.SaveAsync();
        }

        public async Task CancelBookingAsync(int id)
        {
            var booking = await _bookingRepository.GetByIdAsync(id);
            if (booking != null)
            {
                booking.Status = "Cancelled";
                await _bookingRepository.UpdateAsync(booking);
                await _bookingRepository.SaveAsync();
            }
        }
        */
    }
}
