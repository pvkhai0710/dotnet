using Microsoft.AspNetCore.Mvc;
using HotelManagementAPI.Models;
using HotelManagementAPI.Repositories;

namespace HotelManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomTypesController : ControllerBase
    {
        private readonly IRepository<RoomType> _roomTypeRepository;

        public RoomTypesController(IRepository<RoomType> roomTypeRepository)
        {
            _roomTypeRepository = roomTypeRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RoomType>>> GetRoomTypes()
        {
            var roomTypes = await _roomTypeRepository.GetAllAsync();
            return Ok(roomTypes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RoomType>> GetRoomType(int id)
        {
            var roomType = await _roomTypeRepository.GetByIdAsync(id);
            if (roomType == null)
                return NotFound();
            return Ok(roomType);
        }

        [HttpPost]
        public async Task<ActionResult<RoomType>> CreateRoomType(RoomType roomType)
        {
            await _roomTypeRepository.AddAsync(roomType);
            await _roomTypeRepository.SaveAsync();
            return CreatedAtAction(nameof(GetRoomType), new { id = roomType.Id }, roomType);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoomType(int id, RoomType roomType)
        {
            var existingRoomType = await _roomTypeRepository.GetByIdAsync(id);
            if (existingRoomType == null)
                return NotFound();

            existingRoomType.Name = roomType.Name;
            existingRoomType.Description = roomType.Description;
            existingRoomType.MaxOccupancy = roomType.MaxOccupancy;

            await _roomTypeRepository.UpdateAsync(existingRoomType);
            await _roomTypeRepository.SaveAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoomType(int id)
        {
            await _roomTypeRepository.DeleteAsync(id);
            await _roomTypeRepository.SaveAsync();
            return NoContent();
        }
    }
}
