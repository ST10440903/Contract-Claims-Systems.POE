using Microsoft.AspNetCore.Mvc;
using Contract_Claims_Systems.POE.Models;

namespace Contract_Claims_Systems.POE.Controllers
{
    public class AccountController : Controller
    {
        // GET: /Account/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login  
        [HttpPost]
        public IActionResult Login(string employeeId, string password)
        {
            // Simple validation
            if (string.IsNullOrEmpty(employeeId) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Please enter both Employee ID and Password!";
                return View();
            }

            // Temporary hardcoded login for testing
            if (employeeId == "123" && password == "password")
            {
                // Login successful
                ViewBag.Success = "Login successful! Redirecting...";

                // In a real app, we would set authentication cookies here
                // For now, we'll just show success and redirect via JavaScript
                TempData["Success"] = "Login successful!";
                return RedirectToAction("Dashboard", "Home");
            }
            else
            {
                // Login failed
                ViewBag.Error = "Invalid credentials! Try: Employee ID: 123, Password: password";
                return View();
            }
        }

        // GET: /Account/Logout
        public IActionResult Logout()
        {
            // In a real app, we would clear authentication cookies here
            return RedirectToAction("Login");
        }
    }
}