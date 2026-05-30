using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using CalauanBookNet.Data;
using CalauanBookNet.Models;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using CalauanBookNet.ViewModels;

namespace CalauanBookNet.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Admin/Users
        [HttpGet("Users")]
        public async Task<IActionResult> Users()
        {
            var users = await _userManager.Users
                .OrderByDescending(u => u.DateRegistered)
                .ToListAsync();

            var userList = new List<UserViewModel>();
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userList.Add(new UserViewModel
                {
                    Id = user.Id,
                    FullName = $"{user.FirstName} {user.LastName}",
                    Email = user.Email ?? "",
                    PhoneNumber = user.PhoneNumber,
                    Role = roles.FirstOrDefault() ?? "User",
                    DateRegistered = user.DateRegistered,
                    IsActive = user.IsActive
                });
            }

            return View(userList);
        }

        // GET: /Admin/UserDetails/{id}
        [HttpGet("UserDetails/{id}")]
        public async Task<IActionResult> UserDetails(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var borrowRecords = await _context.BorrowRecords
                .Include(b => b.Book)
                .ThenInclude(b => b.Category)
                .Where(b => b.UserId == id)
                .OrderByDescending(b => b.BorrowDate)
                .Take(20)
                .ToListAsync();

            var roles = await _userManager.GetRolesAsync(user);

            var model = new UserDetailsViewModel
            {
                Id = user.Id,
                FullName = $"{user.FirstName} {user.LastName}",
                Email = user.Email ?? "",
                PhoneNumber = user.PhoneNumber,
                Role = roles.FirstOrDefault() ?? "User",
                DateRegistered = user.DateRegistered,
                IsActive = user.IsActive,
                TotalBorrows = await _context.BorrowRecords.CountAsync(b => b.UserId == id),
                ActiveBorrows = await _context.BorrowRecords.CountAsync(b => b.UserId == id && b.ReturnDate == null),
                OverdueBorrows = await _context.BorrowRecords.CountAsync(b => b.UserId == id && b.ReturnDate == null && b.DueDate < DateTime.UtcNow),
                RecentBorrows = borrowRecords
            };

            return View(model);
        }

        // POST: /Admin/ToggleUserStatus
        [HttpPost("ToggleUserStatus")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserStatus(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            user.IsActive = !user.IsActive;
            await _userManager.UpdateAsync(user);

            TempData["Success"] = $"User {(user.IsActive ? "activated" : "deactivated")} successfully.";
            return RedirectToAction(nameof(Users));
        }

        // GET: /Admin/Reports
        [HttpGet("Reports")]
        public async Task<IActionResult> Reports()
        {
            // General stats
            ViewBag.TotalBooks = await _context.Books.CountAsync();
            ViewBag.TotalUsers = await _context.Users.CountAsync();
            ViewBag.TotalBorrows = await _context.BorrowRecords.CountAsync();
            ViewBag.ActiveBorrows = await _context.BorrowRecords.CountAsync(b => b.ReturnDate == null);
            ViewBag.OverdueBorrows = await _context.BorrowRecords.CountAsync(b => b.ReturnDate == null && b.DueDate < DateTime.UtcNow);
            ViewBag.AvailableBooks = await _context.Books.SumAsync(b => b.AvailableCopies);

            // Books by category for chart
            var categoryData = await _context.Categories
                .Include(c => c.Books)
                .Select(c => new { c.Name, Count = c.Books.Count })
                .OrderByDescending(x => x.Count)
                .ToListAsync();

            ViewBag.CategoryLabels = categoryData.Select(x => x.Name).ToArray();
            ViewBag.CategoryCounts = categoryData.Select(x => x.Count).ToArray();

            // Monthly borrowing trends (last 6 months) - FIXED
            var sixMonthsAgo = DateTime.UtcNow.AddMonths(-6);
            var rawBorrows = await _context.BorrowRecords
                .Where(b => b.BorrowDate >= sixMonthsAgo)
                .ToListAsync(); // fetch data first

            var monthlyBorrows = rawBorrows
                .GroupBy(b => new { b.BorrowDate.Year, b.BorrowDate.Month })
                .Select(g => new {
                    MonthDate = new DateTime(g.Key.Year, g.Key.Month, 1),
                    Count = g.Count()
                })
                .OrderBy(x => x.MonthDate)
                .Select(x => new {
                    Month = x.MonthDate.ToString("MMM yyyy"),
                    x.Count
                })
                .ToList();

            ViewBag.MonthlyLabels = monthlyBorrows.Select(x => x.Month).ToArray();
            ViewBag.MonthlyCounts = monthlyBorrows.Select(x => x.Count).ToArray();

            // Top borrowers (top 5)
            var topBorrowers = await _context.BorrowRecords
                .Include(b => b.User)
                .GroupBy(b => new { b.UserId, b.User.FirstName, b.User.LastName, b.User.Email })
                .Select(g => new {
                    Name = g.Key.FirstName + " " + g.Key.LastName,
                    Email = g.Key.Email,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToListAsync();

            ViewBag.TopBorrowerNames = topBorrowers.Select(x => x.Name).ToArray();
            ViewBag.TopBorrowerCounts = topBorrowers.Select(x => x.Count).ToArray();

            // Popular books (top 5)
            var popularBooks = await _context.BorrowRecords
                .Include(b => b.Book)
                .GroupBy(b => new { b.BookId, b.Book.Title })
                .Select(g => new {
                    Title = g.Key.Title,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToListAsync();

            ViewBag.PopularBookTitles = popularBooks.Select(x => x.Title).ToArray();
            ViewBag.PopularBookCounts = popularBooks.Select(x => x.Count).ToArray();

            return View();
        }
    }
}