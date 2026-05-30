using System.ComponentModel.DataAnnotations;

namespace CalauanBookNet.Models
{
    public class Category
    {
        // Primary Key - unique identifier for each category
        public int Id { get; set; }

        // [Required] means this field cannot be null in the database
        [Required]
        [StringLength(100)]
        [Display(Name = "Category Name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        // Navigation property - a category can have many books
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}