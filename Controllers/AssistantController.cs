using ClinicManagement.DTOs;
using ClinicManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagement.Controllers
{
    [Authorize]
    public class AssistantController : Controller
    {
        private readonly GeminiAssistantServices _assistantServices;
        private readonly ILogger<AssistantController> _logger;

        public AssistantController(
            GeminiAssistantServices assistantServices,
            ILogger<AssistantController> logger)
        {
            _assistantServices = assistantServices;
            _logger = logger;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendMessage(
            [FromBody] AssistantChatRequestDto request,
            CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    reply = "Gönderilen mesaj geçersiz."
                });
            }

            try
            {
                string reply = await _assistantServices.SendMessageAsync(
                    request.Message,
                    request.History,
                    cancellationToken
                );

                return Ok(new { reply });
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Gemini API bağlantısı başarısız.");

                return StatusCode(502, new
                {
                    reply = "Yapay zekâ servisine şu anda ulaşılamıyor."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Asistan mesajı işlenirken hata oluştu.");

                return StatusCode(500, new
                {
                    reply = "Mesajınız işlenirken bir hata oluştu."
                });
            }
        }
    }
}
