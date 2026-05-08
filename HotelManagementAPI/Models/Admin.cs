namespace HotelManagementAPI.Models
{
    public class Admin
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Password { get; set; } // Should be hashed in production
        public string? Role { get; set; } // Admin, SuperAdmin, etc.
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation - many-to-many relationship
        public ICollection<HotelAdmin>? HotelAdmins { get; set; }
    }
}
