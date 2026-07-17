using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using NugetPackage.Demo.Models;
using NugetPackage.Library;
using System.Diagnostics;

namespace NugetPackage.Demo.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var sum = new MathHelper();
            var result = sum.Factorial(10);
            var j = JsonConvert.SerializeObject(result);
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
