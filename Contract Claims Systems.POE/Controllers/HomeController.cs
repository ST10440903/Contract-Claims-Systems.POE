using Microsoft.AspNetCore.Mvc;

namespace Contract_Claims_Systems.POE.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return RedirectToAction("Login", "Account");
        }

        public IActionResult Dashboard()
        {
            return View();
        }
    }
}