using Microsoft.AspNetCore.Identity;

namespace CalauanBookNet.Models
{
    // ApplicationUser inherits from IdentityUser
    // IdentityUser already provides: Id, UserName, Email, PasswordHash, etc.
    public class ApplicationUser : IdentityUser
    {
        // Add custom properties for our library system
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime DateRegistered { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;

        public string? ProfilePicture { get; set; }  // Stores the file path/name

        // Navigation property - allows us to access user's borrow records
        public ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();
    }
}