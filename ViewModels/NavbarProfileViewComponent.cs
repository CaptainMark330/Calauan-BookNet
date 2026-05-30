using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using CalauanBookNet.Models;
using CalauanBookNet.ViewModels;
using System.Security.Claims;

namespace CalauanBookNet.ViewComponents
{
    public class NavbarProfileViewComponent : ViewComponent
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public NavbarProfileViewComponent(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
                var user = await _userManager.FindByIdAsync(userId);
                
                if (user != null)
                {
                    var model = new NavbarProfileViewModel
                    {
                        FullName = $"{user.FirstName} {user.LastName}",
                        Email = user.Email ?? "",
                        ProfilePicture = user.ProfilePicture,
                        Role = User.IsInRole("Admin") ? "Administrator" : "Member"
                    };
                    
                    return View(model);
                }
            }
            
            // Return empty content if not authenticated
            return Content(string.Empty);
        }
    }
}