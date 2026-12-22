using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Globalization;
using TrakiaTechnology.Models;
using TrakiaTechnology.Services;
using Microsoft.AspNetCore.RateLimiting;

namespace TrakiaTechnology.Controllers
{
    public class HomeController : Controller
    {
        private readonly IEmailService _emailService;

        public HomeController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Services()
        {
            return View();
        }

        public IActionResult Projects()
        {
            return View();
        }

        public IActionResult Technology()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Contact()
        {
            return View(new ContactViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("ContactForm")]
        public async Task<IActionResult> Contact(
            ContactViewModel model)
        {
            bool isBulgarian = CultureInfo.CurrentUICulture
                .TwoLetterISOLanguageName == "bg";

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool emailSent =
                await _emailService.SendContactEmailAsync(model);

            if (!emailSent)
            {
                ModelState.AddModelError(
                    string.Empty,
                    isBulgarian
                        ? "Неуспешно изпращане на съобщението. Моля, опитайте отново по-късно."
                        : "Unable to send your message. Please try again later.");

                return View(model);
            }

            TempData["SuccessMessage"] = isBulgarian
                ? "Благодарим ви, че се свързахте с Trakia Technology. Ще се свържем с вас възможно най-скоро."
                : "Thank you for contacting Trakia Technology. We will get back to you shortly.";

            return RedirectToAction(nameof(Contact));
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id
                    ?? HttpContext.TraceIdentifier
            });
        }
    }
}