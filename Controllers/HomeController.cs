using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TheSilhouette.Models;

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

        // Toont een veilige foutpagina zonder technische details.
        [AllowAnonymous]
        [IgnoreAntiforgeryToken]
        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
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
