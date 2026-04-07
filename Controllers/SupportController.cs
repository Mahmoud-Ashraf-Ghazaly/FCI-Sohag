using FciSohag.Domain.Entities;
using FciSohag.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace FciSohag.Presentation.Controllers
{
    [Authorize]
    public class SupportController : Controller
    {
        private readonly ISupportMessageRepository _messageRepository;

        public SupportController(ISupportMessageRepository messageRepository)
        {
            _messageRepository = messageRepository;
        }

        [HttpGet]
        public IActionResult ContactAdmin()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ContactAdmin(string subject, string content)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var message = new SupportMessage
            {
                SenderId = userId,
                Subject = subject,
                Content = content
            };

            await _messageRepository.AddAsync(message);
            TempData["SuccessMessage"] = "Your message has been sent to the administration successfully.";
            return RedirectToAction("Index", "Home");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Inbox()
        {
            var messages = await _messageRepository.GetMessagesForAdminAsync();
            return View(messages);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var message = await _messageRepository.GetByIdAsync(id);
            if (message != null)
            {
                message.IsRead = true;
                await _messageRepository.UpdateAsync(message);
            }
            return RedirectToAction(nameof(Inbox));
        }
    }
}
