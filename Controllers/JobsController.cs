using FciSohag.Application.DTOs;
using FciSohag.Domain.Entities;
using FciSohag.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FCI_Sohag.Controllers;

[Authorize]
public class JobsController : Controller
{
    private readonly IJobOpportunityRepository _jobRepository;
    private readonly IUserRepository _userRepository;
    private readonly UserManager<ApplicationUser> _userManager;

    public JobsController(
        IJobOpportunityRepository jobRepository, 
        IUserRepository userRepository,
        UserManager<ApplicationUser> userManager)
    {
        _jobRepository = jobRepository;
        _userRepository = userRepository;
        _userManager = userManager;
    }

    public async Task<IActionResult> MyJobs()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null || user.AccountStatus != AccountStatus.Approved)
            return RedirectToAction("Pending", "Account");

        var jobs = await _jobRepository.GetByReceiverIdAsync(user.Id);
        
        // Mark all as read when viewed
        foreach (var job in jobs.Where(j => !j.IsRead))
        {
            await _jobRepository.MarkAsReadAsync(job.Id);
        }

        return View(jobs);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> SendJob(string receiverId)
    {
        var receiver = await _userRepository.GetByIdAsync(receiverId);
        if (receiver == null || receiver.AccountStatus != AccountStatus.Approved)
            return NotFound("User not found or not approved.");

        ViewBag.ReceiverName = receiver.Profile?.FullName ?? receiver.Email;
        ViewBag.ReceiverId = receiver.Id;

        return View();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> SendJob(string receiverId, JobOpportunity model)
    {
        var sender = await _userManager.GetUserAsync(User);
        var receiver = await _userRepository.GetByIdAsync(receiverId);

        if (sender == null || receiver == null || receiver.AccountStatus != AccountStatus.Approved)
            return BadRequest("Invalid receiver.");

        var job = new JobOpportunity
        {
            SenderId = sender.Id,
            ReceiverId = receiverId,
            Title = model.Title,
            Company = model.Company,
            Description = model.Description,
            Requirements = model.Requirements,
            Location = model.Location,
            SalaryRange = model.SalaryRange,
            ContactEmail = model.ContactEmail,
            SentAt = DateTime.UtcNow,
            IsRead = false
        };

        await _jobRepository.AddAsync(job);

        TempData["SuccessMessage"] = "Job opportunity sent successfully!";
        return RedirectToAction("Details", "Members", new { id = receiver.Profile!.Id });
    }
}
