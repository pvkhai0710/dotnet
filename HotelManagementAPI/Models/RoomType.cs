namespace HotelManagementAPI.Models
{
    public class RoomType
    {
        public int Id { get; set; }
        public string? Name { get; set; } // Single, Double, Suite, etc.
        public string? Description { get; set; }
        public int MaxOccupancy { get; set; }
        
        // Navigation
        public ICollection<Room>? Rooms { get; set; }
    }
}
