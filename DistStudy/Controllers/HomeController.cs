using DistStudy.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace DistStudy.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        DistContext db; // контекст данных

        public HomeController(ILogger<HomeController> logger, DistContext context) // конструктор 
        {
            db = context;
            _logger = logger;
        }

        public IActionResult Index() // стартовая страница
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("user_id")))
            {
                return RedirectToAction("Login", "Users");
            }
            else
            {
                if (Session.authorized.Role == "admin")
                {
                    return RedirectToAction("Dashboard", "Users");
                }
                else if (Session.authorized.Role == "lector")
                {
                    return RedirectToAction("Index", "Lectors");
                }
                else
                {
                    return RedirectToAction("Index", "Students");
                }
            }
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
