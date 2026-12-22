using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TrakiaTechnology.Models;
using TrakiaTechnology.Services;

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
        public async Task<IActionResult> Contact(
            ContactViewModel model)
        {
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
                    "Unable to send your message. Please try again later.");

                return View(model);
            }

            TempData["SuccessMessage"] =
                "Thank you for contacting Trakia Technology. " +
                "We will get back to you shortly.";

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