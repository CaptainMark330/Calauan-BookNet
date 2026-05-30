using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CalauanBookNet.Data;
using CalauanBookNet.Models;
using System.Security.Claims;

namespace CalauanBookNet.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Dashboard");
            }

            // Landing page stats
            ViewBag.TotalBooks = await _context.Books.CountAsync();
            ViewBag.ActiveUsers = await _context.Users.CountAsync();
            ViewBag.Categories = await _context.Categories.CountAsync();
            ViewBag.BooksBorrowed = await _context.BorrowRecords.CountAsync(b => b.ReturnDate == null);
            
            // Featured books for carousel
            ViewBag.FeaturedBooks = await _context.Books
                .Include(b => b.Category)
                .OrderByDescending(b => b.Id)
                .Take(8)
                .ToListAsync();

            return View("Landing");
        }

        public async Task<IActionResult> Dashboard()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index");
            }

            // Basic stats
            ViewBag.TotalBooks = await _context.Books.CountAsync();
            ViewBag.AvailableBooks = await _context.Books.SumAsync(b => b.AvailableCopies);
            ViewBag.TotalCategories = await _context.Categories.CountAsync();
            
            // Recent books
            ViewBag.RecentBooks = await _context.Books
                .Include(b => b.Category)
                .OrderByDescending(b => b.Id)
                .Take(6)
                .ToListAsync();

            // Borrowing statistics for charts
            ViewBag.TotalBorrows = await _context.BorrowRecords.CountAsync();
            ViewBag.ActiveBorrowsCount = await _context.BorrowRecords.CountAsync(b => b.ReturnDate == null);
            ViewBag.ReturnedCount = await _context.BorrowRecords.CountAsync(b => b.ReturnDate != null);
            ViewBag.OverdueCount = await _context.BorrowRecords.CountAsync(b => b.ReturnDate == null && b.DueDate < DateTime.UtcNow);

            if (User.IsInRole("Admin"))
            {
                ViewBag.TotalUsers = await _context.Users.CountAsync();
                
                // Books by category for chart
                var categoryStats = await _context.Categories
                    .Include(c => c.Books)
                    .Select(c => new {
                        CategoryName = c.Name,
                        BookCount = c.Books.Count
                    })
                    .ToListAsync();
                
                ViewBag.CategoryLabels = categoryStats.Select(c => c.CategoryName).ToArray();
                ViewBag.CategoryData = categoryStats.Select(c => c.BookCount).ToArray();
                
                // Monthly borrowing trends
                var sixMonthsAgo = DateTime.UtcNow.AddMonths(-6);
                var monthlyBorrows = await _context.BorrowRecords
                    .Where(b => b.BorrowDate >= sixMonthsAgo)
                    .ToListAsync();
                
                var groupedMonthly = monthlyBorrows
                    .GroupBy(b => new { b.BorrowDate.Year, b.BorrowDate.Month })
                    .Select(g => new {
                        Month = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"),
                        Count = g.Count()
                    })
                    .OrderBy(x => x.Month)
                    .ToList();
                
                ViewBag.MonthlyLabels = groupedMonthly.Select(m => m.Month).ToArray();
                ViewBag.MonthlyData = groupedMonthly.Select(m => m.Count).ToArray();

                // Recent borrows
                ViewBag.RecentBorrows = await _context.BorrowRecords
                    .Include(b => b.Book)
                    .Include(b => b.User)
                    .OrderByDescending(b => b.BorrowDate)
                    .Take(10)
                    .ToListAsync();
            }
            else
            {
                // Get current user ID properly
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                
                // User's personal stats
                var userBorrows = await _context.BorrowRecords
                    .Where(b => b.UserId == userId)
                    .ToListAsync();
                
                ViewBag.MyActiveBorrows = userBorrows.Count(b => b.ReturnDate == null);
                ViewBag.MyTotalBorrows = userBorrows.Count;
                ViewBag.MyReturned = userBorrows.Count(b => b.ReturnDate != null);
                ViewBag.MyOverdue = userBorrows.Count(b => b.ReturnDate == null && b.DueDate < DateTime.UtcNow);
                
                // User's borrowing history for chart
                ViewBag.UserBorrowLabels = new[] { "Active", "Overdue", "Returned" };
                ViewBag.UserBorrowData = new[] { 
                    ViewBag.MyActiveBorrows, 
                    ViewBag.MyOverdue, 
                    ViewBag.MyReturned 
                };
            }

            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        public IActionResult Blogs()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}