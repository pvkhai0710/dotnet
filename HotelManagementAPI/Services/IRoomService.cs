using HotelManagementAPI.Models;
using HotelManagementAPI.Dtos;

namespace HotelManagementAPI.Services
{
    public interface IRoomService
    {
        Task<IEnumerable<RoomDto>> GetAllRoomsAsync();
        Task<Room?> GetRoomByIdAsync(int id);
        Task<IEnumerable<AvailableRoomDto>> GetAvailableRoomsAsync(DateTime checkIn, DateTime checkOut);
        Task<IEnumerable<RoomDto>> FilterRoomsAsync(FilterRoomDto filter);
        Task<RoomDto> checkRoomExistByDay(int id, DateRangesDto dateRangesDto);
        Task<Room> AddRoomAsync(Room room);
        Task UpdateRoomAsync(Room room);
        Task DeleteRoomAsync(int id);
    }
}
