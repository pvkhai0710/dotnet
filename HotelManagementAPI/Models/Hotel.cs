namespace HotelManagementAPI.Models
{
    public class Hotel
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int AddressId { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public int StarRating { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Foreign Keys
        public Address? Address { get; set; }
        
        // Navigation
        public ICollection<Room>? Rooms { get; set; }
        public ICollection<HotelAdmin>? HotelAdmins { get; set; }
    }
}
