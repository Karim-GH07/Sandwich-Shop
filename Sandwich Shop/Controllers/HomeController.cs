using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Sandwich_Shop.Models;

namespace Sandwich_Shop.Controllers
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
            return View();
        }

        public IActionResult Privacy()
        {
            return View();

        }

        public IActionResult Shop()
        {
            return View();
        }

        [HttpPost]

        public IActionResult Shop(Order order)
        {
            if (order.SandwichName == "Beef"|| order.SandwichName =="beef" || order.SandwichName =="BEEF")
            {
                order.TotalPrice = (decimal)(4.50 * order.Quantity);

            }

            if (order.SandwichName == "Chicken" || order.SandwichName == "chicken" || order.SandwichName == "CHICKEN")
            {
                order.TotalPrice = (decimal)(4.00 * order.Quantity);

            }

            if (order.SandwichName == "Vegetarian" || order.SandwichName == "vegetarian" || order.SandwichName == "VEGETARIAN")
            {
                order.TotalPrice = (decimal)(3.00 * order.Quantity);

            }

             return View("Receipt",order);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
