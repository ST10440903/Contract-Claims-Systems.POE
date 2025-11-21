using Microsoft.AspNetCore.Mvc;
using Contract_Claims_Systems.POE.Models;
using System.Collections.Generic;
using System.Linq;

namespace Contract_Claims_Systems.POE.Controllers
{
    public class DocumentController : Controller
    {
        // GET: /Document/Upload
        public IActionResult Upload()
        {
            // Get actual claims from DataService
            var claims = DataService.GetAllClaims();
            ViewBag.Claims = claims;

            return View();
        }

        // POST: /Document/Upload
        [HttpPost]
        public IActionResult Upload(string claimId, string fileName)
        {
            if (!string.IsNullOrEmpty(claimId) && !string.IsNullOrEmpty(fileName))
            {
                var document = new Document
                {
                    ClaimId = claimId,
                    FileName = fileName,
                    FilePath = $"/uploads/{fileName}",
                    FileType = System.IO.Path.GetExtension(fileName),
                    FileSize = 1024,
                    UploadedBy = "Test User"
                };

                DataService.AddDocument(document);

                TempData["Success"] = $"✅ Document '{fileName}' uploaded successfully for claim {claimId}!";
                return RedirectToAction("Index");
            }

            // Repopulate claims for the view
            ViewBag.Claims = DataService.GetAllClaims();
            ViewBag.Error = "Please select a claim and provide a file name";
            return View();
        }

        // GET: /Document/Index
        public IActionResult Index()
        {
            var documents = DataService.GetAllDocuments();
            return View(documents);
        }
    }
}