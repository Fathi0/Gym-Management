using Gym_Management.Models;
using Gym_Management.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Gym_Management.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IAnalyticService _analyticService;

        public HomeController(ILogger<HomeController> logger,
            IAnalyticService analyticService
            
            )
        {
            _logger = logger;
            this._analyticService = analyticService;
        }

        public async Task<IActionResult> Index(CancellationToken ct =default)
        {
            var result = await _analyticService.GetAnalyticsDataAsync(ct);
            return View(result);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
