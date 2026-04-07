using FciSohag.Application.DTOs;
using FciSohag.Application.Interfaces;
using FciSohag.Domain.Entities;
using FciSohag.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FCI_Sohag.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IProfileRepository _profileRepository;
    private readonly IFileService _fileService;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IProfileRepository profileRepository,
        IFileService fileService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _profileRepository = profileRepository;
        _fileService = fileService;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginDto model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await _userManager.FindByEmailAsync(model.Email);
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return View(model);
        }

        if (user.AccountStatus == AccountStatus.Pending)
        {
            return RedirectToAction("Pending");
        }
        
        if (user.AccountStatus == AccountStatus.Rejected)
        {
            ModelState.AddModelError(string.Empty, "Your account has been rejected.");
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);
        if (result.Succeeded)
        {
            var isUserAdmin = await _userManager.IsInRoleAsync(user, "Admin");
            return isUserAdmin ? RedirectToAction("Dashboard", "Admin") : RedirectToAction("Index", "Members");
        }

        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
        return View(model);
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterDto model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var existingUser = await _userManager.FindByEmailAsync(model.Email);
        if (existingUser != null)
        {
            ModelState.AddModelError("Email", "Email is already taken.");
            return View(model);
        }

        var personalPhotoPath = await _fileService.SaveFileAsync(model.PersonalPhoto, "uploads/personal");
        var idCardPhotoPath = await _fileService.SaveFileAsync(model.IdCardPhoto, "uploads/idcards");

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            AccountStatus = AccountStatus.Pending
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, "Member");

            var profile = new Profile
            {
                UserId = user.Id,
                FullName = model.FullName,
                NationalId = model.NationalId,
                Phone = model.Phone,
                Department = model.Department,
                GraduationYear = model.GraduationYear,
                PersonalPhotoPath = personalPhotoPath,
                IdCardPhotoPath = idCardPhotoPath,
                EmploymentStatus = EmploymentStatus.Student,
                UpdatedAt = DateTime.UtcNow
            };

            await _profileRepository.AddAsync(profile);

            return RedirectToAction("Pending");
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(model);
    }

    public IActionResult Pending()
    {
        return View();
    }

    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Login");
    }
}
