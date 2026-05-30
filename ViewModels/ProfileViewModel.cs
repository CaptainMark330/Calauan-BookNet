using System.ComponentModel.DataAnnotations;

namespace CalauanBookNet.ViewModels
{
    public class ProfileViewModel
    {
        [Required]
        [Display(Name = "First Name")]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Last Name")]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Phone Number")]
        [Phone]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Address")]
        [StringLength(200)]
        public string? Address { get; set; }

        [Display(Name = "Member Since")]
        public DateTime DateRegistered { get; set; }

        [Display(Name = "Total Books Borrowed")]
        public int TotalBorrowed { get; set; }

        [Display(Name = "Currently Borrowed")]
        public int CurrentlyBorrowed { get; set; }

        // Add Profile Picture property
        public string? ProfilePicture { get; set; }
    }
}