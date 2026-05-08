using Microsoft.AspNetCore.Mvc;
using HotelManagementAPI.Models;
using HotelManagementAPI.Services;
using HotelManagementAPI.Dtos;

namespace HotelManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomsController : ControllerBase
    {
        private readonly IRoomService _roomService;

        public RoomsController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoomDto>>> GetRooms()
        {
            Console.WriteLine($"Fetching all rooms"); // debug

            var rooms = await _roomService.GetAllRoomsAsync();
            return Ok(rooms);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Room>> GetRoom(int id)
        {
            var room = await _roomService.GetRoomByIdAsync(id);
            if (room == null)
                return NotFound();
            return Ok(room);
        }

        [HttpGet("available")]
        public async Task<ActionResult<IEnumerable<AvailableRoomDto>>> GetAvailableRooms([FromQuery] DateTime checkIn, [FromQuery] DateTime checkOut)
        {
            var availableRooms = await _roomService.GetAvailableRoomsAsync(checkIn, checkOut);
            return Ok(availableRooms);
        }

        [HttpPost("filter")]
        public async Task<ActionResult<IEnumerable<RoomDto>>> FilterRooms([FromBody] FilterRoomDto filter)
        {
            var filteredRooms = await _roomService.FilterRoomsAsync(filter);
            return Ok(filteredRooms);
        }

        [HttpPost("{id}/check")]
        public async Task<ActionResult<RoomDto>> CheckRoomAvailability(int id, [FromBody] DateRangesDto dateRangesDto)
        {
            var availableRoom = await _roomService.checkRoomExistByDay(id, dateRangesDto);
            if (availableRoom.IsAvailable) {
                return Ok(availableRoom);
            }
            return Ok(false);
        }

        [HttpPost]
        public async Task<ActionResult<Room>> CreateRoom(Room room)
        {
            var createdRoom = await _roomService.AddRoomAsync(room);
            return CreatedAtAction(nameof(GetRoom), new { id = createdRoom.Id }, createdRoom);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoom(int id, Room room)
        {
            var existingRoom = await _roomService.GetRoomByIdAsync(id);
            if (existingRoom == null)
                return NotFound();

            existingRoom.RoomNumber = room.RoomNumber;
            existingRoom.PricePerNight = room.PricePerNight;
            existingRoom.IsAvailable = room.IsAvailable;
            existingRoom.Description = room.Description;

            await _roomService.UpdateRoomAsync(existingRoom);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoom(int id)
        {
            await _roomService.DeleteRoomAsync(id);
            return NoContent();
        }
    }
}
