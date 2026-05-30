    using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using CalauanBookNet.Data;
using CalauanBookNet.Models;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace CalauanBookNet.Controllers
{
    [Authorize]
    [Route("Messages")]
    public class MessagesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public MessagesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Messages
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.IsInRole("Admin") ? "Admin" : "User";

            List<ApplicationUser> contacts;

            if (role == "Admin")
            {
                contacts = await _userManager.Users
                    .Where(u => u.Id != userId)
                    .OrderBy(u => u.FirstName)
                    .ToListAsync();
            }
            else
            {
                var adminUsers = await _userManager.GetUsersInRoleAsync("Admin");
                contacts = adminUsers.ToList();
            }

            return View(contacts);
        }

        // GET: /Messages/Chat/{contactId}
        [HttpGet("Chat/{contactId}")]
        public async Task<IActionResult> Chat(string contactId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var contact = await _userManager.FindByIdAsync(contactId);
            if (contact == null) return NotFound();

            var messages = await _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Receiver)
                .Where(m => (m.SenderId == userId && m.ReceiverId == contactId) ||
                            (m.SenderId == contactId && m.ReceiverId == userId))
                .OrderBy(m => m.SentAt)
                .ToListAsync();

            // Mark received messages as read
            var unreadMessages = messages
                .Where(m => m.ReceiverId == userId && !m.IsRead);
            foreach (var msg in unreadMessages)
            {
                msg.IsRead = true;
            }
            await _context.SaveChangesAsync();

            ViewBag.ContactName = $"{contact.FirstName} {contact.LastName}";
            ViewBag.ContactId = contactId;

            return View(messages);
        }

        // POST: /Messages/Send
        [HttpPost("Send")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(string receiverId, string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                return RedirectToAction("Chat", new { contactId = receiverId });

            var senderId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var message = new Message
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                Content = content.Trim(),
                SentAt = DateTime.UtcNow
            };

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            return RedirectToAction("Chat", new { contactId = receiverId });
        }

        // GET: /Messages/Search?term=...
        [HttpGet("Search")]
        public async Task<IActionResult> Search(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return Json(new List<object>());

            var users = await _userManager.Users
                .Where(u => (u.FirstName + " " + u.LastName).Contains(term) ||
                            u.Email.Contains(term))
                .Select(u => new { u.Id, Name = u.FirstName + " " + u.LastName, u.Email })
                .Take(10)
                .ToListAsync();

            return Json(users);
        }
    }
}