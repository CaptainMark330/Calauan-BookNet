using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using CalauanBookNet.Data;
using CalauanBookNet.Models;
using System.Security.Claims;

namespace CalauanBookNet.Controllers
{
    [Authorize]
    public class BorrowController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BorrowController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Borrow/MyBorrows
        public async Task<IActionResult> MyBorrows()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            var borrowRecords = await _context.BorrowRecords
                .Include(b => b.Book)
                .ThenInclude(b => b.Category)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BorrowDate)
                .ToListAsync();

            return View(borrowRecords);
        }

        // POST: /Borrow/Borrow
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Borrow(int bookId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            var book = await _context.Books.FindAsync(bookId);
            
            if (book == null)
            {
                TempData["Error"] = "Book not found.";
                return RedirectToAction("Index", "Books");
            }

            if (!book.IsAvailable)
            {
                TempData["Error"] = $"'{book.Title}' is currently not available. All copies are borrowed.";
                return RedirectToAction("Details", "Books", new { id = bookId });
            }

            // Check if user already has this book borrowed
            var existingBorrow = await _context.BorrowRecords
                .AnyAsync(b => b.BookId == bookId && b.UserId == userId && b.ReturnDate == null);
                
            if (existingBorrow)
            {
                TempData["Error"] = "You already have this book borrowed. Please return it first.";
                return RedirectToAction("Details", "Books", new { id = bookId });
            }

            // Check borrowing limit (max 3 books at a time)
            var activeBorrows = await _context.BorrowRecords
                .CountAsync(b => b.UserId == userId && b.ReturnDate == null);
                
            if (activeBorrows >= 3)
            {
                TempData["Error"] = "You have reached the maximum limit of 3 borrowed books. Please return some books first.";
                return RedirectToAction("Details", "Books", new { id = bookId });
            }

            var borrowRecord = new BorrowRecord
            {
                BookId = bookId,
                UserId = userId,
                BorrowDate = DateTime.UtcNow,
                DueDate = DateTime.UtcNow.AddDays(14), // 14 days borrowing period
                Status = "Borrowed"
            };

            _context.BorrowRecords.Add(borrowRecord);
            
            // Update available copies
            book.AvailableCopies--;
            _context.Books.Update(book);
            
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Successfully borrowed '{book.Title}'! Due date: {borrowRecord.DueDate:MMM dd, yyyy}";
            return RedirectToAction("MyBorrows");
        }

        // POST: /Borrow/Return
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int borrowId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            var borrowRecord = await _context.BorrowRecords
                .Include(b => b.Book)
                .FirstOrDefaultAsync(b => b.Id == borrowId && b.UserId == userId);

            if (borrowRecord == null || borrowRecord.ReturnDate != null)
            {
                TempData["Error"] = "Invalid borrow record or book already returned.";
                return RedirectToAction("MyBorrows");
            }

            // Update borrow record
            borrowRecord.ReturnDate = DateTime.UtcNow;
            borrowRecord.Status = "Returned";
            
            // Update available copies
            borrowRecord.Book.AvailableCopies++;
            
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Successfully returned '{borrowRecord.Book.Title}'. Thank you!";
            return RedirectToAction("MyBorrows");
        }

        // GET: /Borrow/History
        public async Task<IActionResult> History()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            var borrowRecords = await _context.BorrowRecords
                .Include(b => b.Book)
                .ThenInclude(b => b.Category)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BorrowDate)
                .ToListAsync();

            // Calculate statistics
            ViewBag.TotalBorrowed = borrowRecords.Count;
            ViewBag.ActiveBorrows = borrowRecords.Count(b => b.ReturnDate == null);
            ViewBag.ReturnedBooks = borrowRecords.Count(b => b.ReturnDate != null);
            ViewBag.OverdueBooks = borrowRecords.Count(b => b.ReturnDate == null && b.DueDate < DateTime.UtcNow);

            return View(borrowRecords);
        }
    }
}