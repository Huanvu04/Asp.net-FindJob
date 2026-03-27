using Microsoft.AspNetCore.Mvc;
using FindJob.Models;
using FindJob.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FindJob.Controllers
{
    public class ContactController : Controller
    {
        private readonly EmailService? _emailService;
        private readonly ILogger<ContactController> _logger;

        public ContactController(IServiceProvider serviceProvider, ILogger<ContactController> logger)
        {
            _emailService = serviceProvider.GetService<EmailService>();
            _logger = logger;
        }

        // GET: Contact
        public IActionResult Index()
        {
            return View(new Contact());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Contact model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    if (_emailService != null)
                    {
                        await _emailService.SendContactEmailAsync(model.Name, model.Email, model.Message);
                        _logger.LogInformation("Contact email sent to Aleyphuc@gmail.com from {Name} ({UserEmail})", model.Name, model.Email);
                        TempData["SuccessMessage"] = "Cảm ơn bạn đã liên hệ. Chúng tôi đã nhận được thông tin và sẽ trả lời bạn sớm nhất!";
                    }
                    else
                    {
                        _logger.LogWarning("EmailService is not available. Contact form submitted but email not sent.");
                        TempData["SuccessMessage"] = "Cảm ơn bạn đã liên hệ. Chúng tôi sẽ trả lời bạn sớm!";
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error sending contact email from {Name} ({Email})", model.Name, model.Email);
                    TempData["ErrorMessage"] = "Có lỗi xảy ra khi gửi thông tin liên hệ. Vui lòng thử lại sau hoặc liên hệ trực tiếp qua email: Aleyphuc@gmail.com";
                }
                
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }
    }
}
