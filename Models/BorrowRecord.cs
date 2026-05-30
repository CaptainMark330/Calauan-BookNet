using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CalauanBookNet.Models
{
    public class BorrowRecord
    {
        public int Id { get; set; }

        [Display(Name = "Borrow Date")]
        public DateTime BorrowDate { get; set; } = DateTime.UtcNow;

        [Display(Name = "Due Date")]
        public DateTime DueDate { get; set; }

        [Display(Name = "Return Date")]
        public DateTime? ReturnDate { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Borrowed"; // Borrowed, Returned, Overdue

        // Foreign Keys
        public int BookId { get; set; }
        public string UserId { get; set; } = string.Empty;

        // Navigation Properties
        [ForeignKey("BookId")]
        public Book? Book { get; set; }

        [ForeignKey("UserId")]
        public ApplicationUser? User { get; set; }
    }
}