using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CalauanBookNet.Data;
using System.Security.Claims;

namespace CalauanBookNet.ViewComponents
{
    public class UnreadMessagesBadgeViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public UnreadMessagesBadgeViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            if (!User.Identity.IsAuthenticated)
                return Content(string.Empty);

            // Ensure we have a ClaimsPrincipal for FindFirstValue
            var claimsPrincipal = User as ClaimsPrincipal;
            if (claimsPrincipal == null)
                return Content(string.Empty);

            var userId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Content(string.Empty);

            var unreadCount = await _context.Messages
                .CountAsync(m => m.ReceiverId == userId && !m.IsRead);

            return View(unreadCount);
        }
    }
}
