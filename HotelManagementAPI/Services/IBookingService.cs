using HotelManagementAPI.Models;

namespace HotelManagementAPI.Services
{
    public interface IBookingService
    {
        Task<IEnumerable<Booking>> GetAllBookingsAsync();
        Task<Booking?> GetBookingByIdAsync(int id);
        /*
        Task<IEnumerable<Booking>> GetBookingsByGuestIdAsync(int guestId);
        Task<Booking> AddBookingAsync(Booking booking);
        Task UpdateBookingAsync(Booking booking);
        Task DeleteBookingAsync(int id);
        Task CancelBookingAsync(int id);
        */
    }
}
