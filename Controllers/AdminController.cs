using FciSohag.Domain.Entities;
using FciSohag.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FCI_Sohag.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IUserRepository _userRepository;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminController(IUserRepository userRepository, UserManager<ApplicationUser> userManager)
    {
        _userRepository = userRepository;
        _userManager = userManager;
    }

    public async Task<IActionResult> Dashboard()
    {
        var pendingUsers = await _userRepository.GetPendingUsersAsync();
        return View(pendingUsers);
    }

    [HttpPost]
    public async Task<IActionResult> ApproveUser(string id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user != null && user.AccountStatus == AccountStatus.Pending)
        {
            user.AccountStatus = AccountStatus.Approved;
            await _userRepository.UpdateAsync(user);
        }
        return RedirectToAction(nameof(Dashboard));
    }

    [HttpPost]
    public async Task<IActionResult> RejectUser(string id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user != null && user.AccountStatus == AccountStatus.Pending)
        {
            user.AccountStatus = AccountStatus.Rejected;
            await _userRepository.UpdateAsync(user);
        }
        return RedirectToAction(nameof(Dashboard));
    }

    [HttpPost]
    public async Task<IActionResult> DeleteMember(string id)
    {
        var user = await _userRepository.GetByIdAsync(id);
        if (user != null)
        {
            // Don't allow admin to delete themselves
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser?.Id == id)
            {
                TempData["ErrorMessage"] = "You cannot delete your own admin account.";
                return RedirectToAction("Index", "Members");
            }

            await _userRepository.DeleteAsync(id);
            TempData["SuccessMessage"] = "Member removed successfully.";
        }
        return RedirectToAction("Index", "Members");
    }
}
