using FciSohag.Domain.Entities;
using FciSohag.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using FciSohag.Application.Interfaces;

namespace FCI_Sohag.Controllers;

[Authorize]
public class MembersController : Controller
{
    private readonly IProfileRepository _profileRepository;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IFileService _fileService;

    public MembersController(IProfileRepository profileRepository, UserManager<ApplicationUser> userManager, IFileService fileService)
    {
        _profileRepository = profileRepository;
        _userManager = userManager;
        _fileService = fileService;
    }

    [HttpGet]
    public async Task<IActionResult> MyProfile()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null || user.AccountStatus != AccountStatus.Approved)
            return RedirectToAction("Pending", "Account");

        var profile = await _profileRepository.GetByUserIdAsync(user.Id);
        if (profile == null)
        {
            profile = new Profile
            {
                UserId = user.Id,
                FullName = user.Email?.Split('@')[0] ?? "Admin",
                Department = "Management",
                UpdatedAt = System.DateTime.UtcNow
            };
            await _profileRepository.AddAsync(profile);
        }

        var dto = new FciSohag.Application.DTOs.UpdateProfileDto
        {
            FullName = profile.FullName,
            Phone = profile.Phone,
            Department = profile.Department,
            GraduationYear = profile.GraduationYear,
            Skills = profile.Skills,
            Bio = profile.Bio,
            EmploymentStatus = profile.EmploymentStatus,
            CurrentCompany = profile.CurrentCompany,
            JobTitle = profile.JobTitle,
            LinkedInUrl = profile.LinkedInUrl,
            GitHubUrl = profile.GitHubUrl,
            CvPath = profile.CvPath
        };

        return View(dto);
    }

    [HttpPost]
    public async Task<IActionResult> MyProfile(FciSohag.Application.DTOs.UpdateProfileDto model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Unauthorized();

        var profile = await _profileRepository.GetByUserIdAsync(user.Id);
        if (profile == null) return NotFound();

        profile.FullName = model.FullName;
        profile.Phone = model.Phone;
        profile.Department = model.Department;
        profile.GraduationYear = model.GraduationYear;
        profile.Skills = model.Skills;
        profile.Bio = model.Bio;
        profile.EmploymentStatus = model.EmploymentStatus;
        profile.CurrentCompany = model.CurrentCompany;
        profile.JobTitle = model.JobTitle;
        profile.LinkedInUrl = model.LinkedInUrl;
        profile.GitHubUrl = model.GitHubUrl;

        if (model.CvFile != null)
        {
            if (!string.IsNullOrEmpty(profile.CvPath))
            {
                _fileService.DeleteFile(profile.CvPath);
            }
            profile.CvPath = await _fileService.SaveFileAsync(model.CvFile, "uploads/cvs");
        }

        profile.UpdatedAt = System.DateTime.UtcNow;

        await _profileRepository.UpdateAsync(profile);

        TempData["SuccessMessage"] = "Profile updated successfully!";
        return RedirectToAction(nameof(MyProfile));
    }

    public async Task<IActionResult> Index(EmploymentStatus? statusFilter)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user!.AccountStatus != AccountStatus.Approved)
            return RedirectToAction("Pending", "Account");

        IEnumerable<Profile> profiles;

        if (statusFilter.HasValue)
        {
            profiles = await _profileRepository.GetByStatusAsync(statusFilter.Value);
        }
        else
        {
            profiles = await _profileRepository.GetAllAsync();
        }

        ViewBag.CurrentFilter = statusFilter;
        return View(profiles);
    }

    public async Task<IActionResult> Details(string id)
    {
        Profile? profile = null;

        if (int.TryParse(id, out int intId))
        {
            profile = await _profileRepository.GetByIdAsync(intId);
        }

        if (profile == null)
        {
            profile = await _profileRepository.GetByUserIdAsync(id);
        }

        if (profile == null)
            return NotFound();

        return View(profile);
    }
}
