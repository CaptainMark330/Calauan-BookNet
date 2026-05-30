    using CalauanBookNet.Models;

namespace CalauanBookNet.ViewModels
{
    public class UserDetailsViewModel
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string Role { get; set; } = "User";
        public DateTime DateRegistered { get; set; }
        public bool IsActive { get; set; }
        public int TotalBorrows { get; set; }
        public int ActiveBorrows { get; set; }
        public int OverdueBorrows { get; set; }
        public List<BorrowRecord> RecentBorrows { get; set; } = new();
    }
}