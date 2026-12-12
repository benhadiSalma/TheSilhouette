using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TheSilhouette.Models;
using Microsoft.AspNetCore.Diagnostics;

namespace TheSilhouette.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        // Toont de startpagina.
        public IActionResult Index()
        {
            return View();
        }

        // Toont het privacybeleid.
        public IActionResult Privacy()
        {
            return View();
        }

        [AllowAnonymous]
        [IgnoreAntiforgeryToken]
        [ResponseCache(
    Duration = 0,
    Location = ResponseCacheLocation.None,
    NoStore = true)]
        public IActionResult Error()
        {
            var exception = HttpContext.Features
                .Get<IExceptionHandlerPathFeature>();

            // Geeft JSON-fouten terug voor API-aanvragen.
            if (exception != null &&
                new PathString(exception.Path).StartsWithSegments("/api"))
            {
                return Problem(
                    title: "Er is een onverwachte fout opgetreden.",
                    statusCode: 500);
            }

            if (Response.StatusCode < 400)
            {
                Response.StatusCode = 500;
            }

            return View(new ErrorViewModel
            {
                RequestId = HttpContext.TraceIdentifier
            });
        }
    }
}
