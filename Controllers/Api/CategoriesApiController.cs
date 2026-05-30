using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CalauanBookNet.Data;
using CalauanBookNet.Models;

namespace CalauanBookNet.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class CategoriesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Get all categories
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetCategories()
        {
            var categories = await _context.Categories
                .Include(c => c.Books)
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Description,
                    BookCount = c.Books.Count
                })
                .ToListAsync();

            return Ok(categories);
        }

        /// <summary>
        /// Get category by ID with its books
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetCategory(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Books)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return NotFound(new { message = "Category not found" });

            return Ok(new
            {
                category.Id,
                category.Name,
                category.Description,
                Books = category.Books.Select(b => new
                {
                    b.Id,
                    b.Title,
                    b.Author,
                    b.IsAvailable
                })
            });
        }

        /// <summary>
        /// Create a new category
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<Category>> CreateCategory([FromBody] Category category)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, category);
        }

        /// <summary>
        /// Update a category
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] Category category)
        {
            if (id != category.Id)
                return BadRequest(new { message = "ID mismatch" });

            var existingCategory = await _context.Categories.FindAsync(id);
            if (existingCategory == null)
                return NotFound(new { message = "Category not found" });

            existingCategory.Name = category.Name;
            existingCategory.Description = category.Description;

            await _context.SaveChangesAsync();
            return Ok(existingCategory);
        }

        /// <summary>
        /// Delete a category
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return NotFound(new { message = "Category not found" });

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Category deleted successfully" });
        }
    }
}