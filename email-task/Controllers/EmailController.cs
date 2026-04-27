using email_task.DTOs;
using email_task.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace email_task.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmailController : Controller
    {
        private readonly IEmailService _emailService;

        public EmailController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpGet("send-smtp")]
        public async Task<IActionResult> SendTest()
        {
            await _emailService.SendEmailAsync(
                "Mostafa.Maghrabi@summit-mea.com",
                "ولعه",
                "<h2>الحق حريقه يامصطفي 🔥 😱</h2>");

            return Ok("Email sent!");
        }

        [HttpPost("send-grid")]
        public async Task<IActionResult> Send([FromBody] EmailRequest request)
        {
            await _emailService.SendEmailAsync(
                request.To,
                request.Subject,
                request.Body);

            return Ok("Email sent!");
        }
    }
}
