using Microsoft.AspNetCore.Mvc;
using HotelManagementAPI.Models;
using HotelManagementAPI.Repositories;

namespace HotelManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GuestsController : ControllerBase
    {
        private readonly IRepository<Guest> _guestRepository;

        public GuestsController(IRepository<Guest> guestRepository)
        {
            _guestRepository = guestRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Guest>>> GetGuests()
        {
            var guests = await _guestRepository.GetAllAsync();
            return Ok(guests);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Guest>> GetGuest(int id)
        {
            var guest = await _guestRepository.GetByIdAsync(id);
            if (guest == null)
                return NotFound();
            return Ok(guest);
        }

        [HttpPost]
        public async Task<ActionResult<Guest>> CreateGuest(Guest guest)
        {
            await _guestRepository.AddAsync(guest);
            await _guestRepository.SaveAsync();
            return CreatedAtAction(nameof(GetGuest), new { id = guest.Id }, guest);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGuest(int id, Guest guest)
        {
            var existingGuest = await _guestRepository.GetByIdAsync(id);
            if (existingGuest == null)
                return NotFound();

            existingGuest.FirstName = guest.FirstName;
            existingGuest.LastName = guest.LastName;
            existingGuest.Email = guest.Email;
            existingGuest.Phone = guest.Phone;
            existingGuest.Address = guest.Address;
            existingGuest.City = guest.City;
            existingGuest.Country = guest.Country;
            existingGuest.PassportNumber = guest.PassportNumber;

            await _guestRepository.UpdateAsync(existingGuest);
            await _guestRepository.SaveAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGuest(int id)
        {
            await _guestRepository.DeleteAsync(id);
            await _guestRepository.SaveAsync();
            return NoContent();
        }
    }
}
