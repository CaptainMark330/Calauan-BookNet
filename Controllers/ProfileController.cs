using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using CalauanBookNet.Data;
using CalauanBookNet.Models;
using CalauanBookNet.ViewModels;
using CalauanBookNet.Services;
using System.Security.Claims;

namespace CalauanBookNet.Controllers
{
    [Authorize]
    [Route("Profile")]
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly FileService _fileService;

        public ProfileController(
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context,
            FileService fileService)
        {
            _userManager = userManager;
            _context = context;
            _fileService = fileService;
        }

        // GET: /Profile
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return NotFound();

            var borrowCount = await _context.BorrowRecords
                .CountAsync(b => b.UserId == userId);

            var activeBorrows = await _context.BorrowRecords
                .CountAsync(b => b.UserId == userId && b.ReturnDate == null);

            var model = new ProfileViewModel
            {
                FirstName = user.FirstName ?? "",
                LastName = user.LastName ?? "",
                Email = user.Email ?? "",
                PhoneNumber = user.PhoneNumber,
                Address = "",
                DateRegistered = user.DateRegistered,
                TotalBorrowed = borrowCount,
                CurrentlyBorrowed = activeBorrows,
                ProfilePicture = user.ProfilePicture
            };

            return View(model);
        }

        // GET: /Profile/Edit
        [HttpGet("Edit")]
        public async Task<IActionResult> Edit()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return NotFound();

            var model = new EditProfileViewModel
            {
                FirstName = user.FirstName ?? "",
                LastName = user.LastName ?? "",
                PhoneNumber = user.PhoneNumber,
                Address = "",
                CurrentProfilePicture = user.ProfilePicture
            };

            return View(model);
        }

        // POST: /Profile/Edit
        [HttpPost("Edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return NotFound();

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.PhoneNumber = model.PhoneNumber;

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                TempData["Success"] = "Profile updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        // POST: /Profile/UploadPicture
        [HttpPost("UploadPicture")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadPicture(IFormFile profilePicture)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return NotFound();

            if (profilePicture == null || profilePicture.Length == 0)
            {
                TempData["Error"] = "Please select a file to upload.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                // Delete old profile picture if exists
                if (!string.IsNullOrEmpty(user.ProfilePicture))
                {
                    _fileService.DeleteProfilePicture(user.ProfilePicture);
                }

                // Save new profile picture
                var filePath = await _fileService.SaveProfilePictureAsync(profilePicture, userId);
                user.ProfilePicture = filePath;

                await _userManager.UpdateAsync(user);

                TempData["Success"] = "Profile picture updated successfully!";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while uploading the picture.";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: /Profile/RemovePicture
        [HttpPost("RemovePicture")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemovePicture()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return NotFound();

            _fileService.DeleteProfilePicture(user.ProfilePicture);
            user.ProfilePicture = null;

            await _userManager.UpdateAsync(user);

            TempData["Success"] = "Profile picture removed successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Profile/ChangePassword
        [HttpGet("ChangePassword")]
        public IActionResult ChangePassword()
        {
            return View();
        }

        // POST: /Profile/ChangePassword
        [HttpPost("ChangePassword")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return NotFound();

            var changePasswordResult = await _userManager.ChangePasswordAsync(
                user, model.CurrentPassword, model.NewPassword);

            if (changePasswordResult.Succeeded)
            {
                TempData["Success"] = "Password changed successfully!";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in changePasswordResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        // GET: /Profile/BorrowingHistory
        [HttpGet("BorrowingHistory")]
        public async Task<IActionResult> BorrowingHistory()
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
    }
}