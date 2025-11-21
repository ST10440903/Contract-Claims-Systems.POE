using Microsoft.AspNetCore.Mvc;
using Contract_Claims_Systems.POE.Models;
using System.Collections.Generic;
using System.Linq;

namespace Contract_Claims_Systems.POE.Controllers
{
    public class CoordinatorController : Controller
    {
        // GET: /Coordinator/Dashboard
        public IActionResult Dashboard()
        {
            var allClaims = DataService.GetAllClaims();

            ViewBag.TotalClaims = allClaims.Count;
            ViewBag.PendingClaims = allClaims.Count(c => c.Status == "Pending");
            ViewBag.ApprovedClaims = allClaims.Count(c => c.Status == "Approved");
            ViewBag.RejectedClaims = allClaims.Count(c => c.Status == "Rejected");

            return View();
        }

        // GET: /Coordinator/PendingClaims
        public IActionResult PendingClaims()
        {
            var pendingClaims = DataService.GetAllClaims()
                .Where(c => c.Status == "Pending")
                .ToList();

            // AUTO-VERIFICATION: Check each claim against policies
            foreach (var claim in pendingClaims)
            {
                claim.IsWithinPolicy = VerifyClaimAgainstPolicies(claim);
                claim.VerificationNotes = GenerateVerificationNotes(claim);
            }

            return View(pendingClaims);
        }

        // POST: /Coordinator/ApproveClaim
        [HttpPost]
        public IActionResult ApproveClaim(string claimId)
        {
            DataService.UpdateClaimStatus(claimId, "Approved", "Coordinator");
            TempData["Success"] = $"✅ Claim {claimId} approved successfully!";
            return RedirectToAction("PendingClaims");
        }

        // POST: /Coordinator/RejectClaim
        [HttpPost]
        public IActionResult RejectClaim(string claimId, string rejectionReason)
        {
            DataService.UpdateClaimStatus(claimId, "Rejected", rejectionReason: rejectionReason);
            TempData["Success"] = $"❌ Claim {claimId} rejected.";
            return RedirectToAction("PendingClaims");
        }

        // AUTO-VERIFICATION METHOD
        private bool VerifyClaimAgainstPolicies(Claim claim)
        {
            // POLICY 1: Maximum 200 hours per month
            if (claim.HoursWorked > 200)
                return false;

            // POLICY 2: Maximum R50,000 per claim
            if (claim.CalculatedAmount > 50000)
                return false;

            // POLICY 3: Hourly rate within faculty guidelines
            if (claim.HourlyRate > 800 && claim.Faculty != "Engineering")
                return false;

            return true;
        }

        private string GenerateVerificationNotes(Claim claim)
        {
            var notes = new List<string>();

            if (claim.HoursWorked > 200)
                notes.Add("⚠️ Hours exceed maximum limit (200 hours)");

            if (claim.CalculatedAmount > 50000)
                notes.Add("⚠️ Amount exceeds maximum limit (R50,000)");

            if (claim.HourlyRate > 800 && claim.Faculty != "Engineering")
                notes.Add("⚠️ Hourly rate exceeds faculty guidelines");

            return notes.Any() ? string.Join(" | ", notes) : "✅ Within policy guidelines";
        }

        // GET: /Coordinator/Reports
        public IActionResult Reports()
        {
            var claims = DataService.GetAllClaims();
            return View(claims);
        }
    }
}