using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CalauanBookNet.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Author { get; set; } = string.Empty;

        [Required]
        [StringLength(13)]
        public string ISBN { get; set; } = string.Empty;

        [Display(Name = "Publication Year")]
        public int PublicationYear { get; set; }

        [StringLength(100)]
        public string? Publisher { get; set; }

        [Display(Name = "Total Copies")]
        public int TotalCopies { get; set; } = 1;

        [Display(Name = "Available Copies")]
        public int AvailableCopies { get; set; } = 1;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Display(Name = "Cover Image URL")]
        public string? CoverImageUrl { get; set; }

        // Foreign Key relationship
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        // Navigation property - allows us to access the category
        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        // A book can have many borrow records
        public ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();

        // Helper property to check availability
        [NotMapped] // This won't be stored in database
        public bool IsAvailable => AvailableCopies > 0;
    }
}