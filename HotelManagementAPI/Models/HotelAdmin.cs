namespace HotelManagementAPI.Models
{
    public class HotelAdmin
    {
        public int AdminId { get; set; }
        public int HotelId { get; set; }
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
        
        // Foreign Keys with navigation
        public Admin? Admin { get; set; }
        public Hotel? Hotel { get; set; }
    }
}
