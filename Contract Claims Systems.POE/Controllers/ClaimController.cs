using Microsoft.AspNetCore.Mvc;
using Contract_Claims_Systems.POE.Models;

namespace Contract_Claims_Systems.POE.Controllers
{
    public class ClaimController : Controller
    {
        // GET: /Claim/Submit
        public IActionResult Submit()
        {
            ViewBag.TotalClaims = DataService.GetAllClaims().Count;
            return View();
        }

        // POST: /Claim/Submit
        [HttpPost]
        public IActionResult Submit(decimal hoursWorked, decimal hourlyRate, string month, string description)
        {
            // AUTO-CALCULATION: Hours × Rate = Total
            decimal calculatedAmount = hoursWorked * hourlyRate;

            // Create new claim with auto-calculation
            var claim = new Claim
            {
                Month = month,
                HoursWorked = hoursWorked,
                HourlyRate = hourlyRate,
                CalculatedAmount = calculatedAmount, // AUTO-CALCULATED
                Description = description ?? "",
                LecturerName = "Test Lecturer",
                EmployeeId = "123",
                Faculty = "Information Technology",
                Status = "Pending"
            };

            // Add to data service
            DataService.AddClaim(claim);

            TempData["Success"] = $"Claim submitted successfully! " +
                                $"Amount: R {calculatedAmount:N2} " +
                                $"(Auto-calculated: {hoursWorked} hours × R {hourlyRate:N2}/hour)";
            return RedirectToAction("ViewAll");
        }

        // GET: /Claim/ViewAll
        public IActionResult ViewAll()
        {
            var claims = DataService.GetAllClaims();
            return View(claims);
        }
    }
}