using Microsoft.AspNetCore.Mvc;
using HotelManagementAPI.Models;
using HotelManagementAPI.Repositories;

namespace HotelManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HotelsController : ControllerBase
    {
        private readonly IRepository<Hotel> _hotelRepository;

        public HotelsController(IRepository<Hotel> hotelRepository)
        {
            _hotelRepository = hotelRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Hotel>>> GetHotels()
        {
            var hotels = await _hotelRepository.GetAllAsync();
            return Ok(hotels);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Hotel>> GetHotel(int id)
        {
            var hotel = await _hotelRepository.GetByIdAsync(id);
            if (hotel == null)
                return NotFound();
            return Ok(hotel);
        }

        [HttpPost]
        public async Task<ActionResult<Hotel>> CreateHotel(Hotel hotel)
        {
            await _hotelRepository.AddAsync(hotel);
            await _hotelRepository.SaveAsync();
            return CreatedAtAction(nameof(GetHotel), new { id = hotel.Id }, hotel);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateHotel(int id, Hotel hotel)
        {
            var existingHotel = await _hotelRepository.GetByIdAsync(id);
            if (existingHotel == null)
                return NotFound();

            existingHotel.Name = hotel.Name;
            existingHotel.AddressId = hotel.AddressId;
            existingHotel.Phone = hotel.Phone;
            existingHotel.Email = hotel.Email;
            existingHotel.StarRating = hotel.StarRating;

            await _hotelRepository.UpdateAsync(existingHotel);
            await _hotelRepository.SaveAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHotel(int id)
        {
            var hotel = await _hotelRepository.GetByIdAsync(id);
            if (hotel == null)
                return NotFound();

            await _hotelRepository.DeleteAsync(id);
            await _hotelRepository.SaveAsync();
            return NoContent();
        }
    }
}
