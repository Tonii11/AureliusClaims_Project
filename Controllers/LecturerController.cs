using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CMCS.Models;
using CMCS.Data;
using System.Security.Claims;

namespace CMCS.Controllers
{
    public class LecturerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public LecturerController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // GET: Lecturer/Dashboard
        public IActionResult Dashboard()
        {
            var lecturerId = "LEC001"; // In real app, get from authentication
            var claims = _context.Claims
                .Include(c => c.Documents)
                .Where(c => c.LecturerId == lecturerId)
                .OrderByDescending(c => c.SubmissionDate)
                .ToList();

            return View(claims);
        }

        // GET: Lecturer/SubmitClaim
        public IActionResult SubmitClaim()
        {
            return View();
        }

        // POST: Lecturer/SubmitClaim
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitClaim(Claim claim, List<IFormFile> documents)
        {
            if (ModelState.IsValid)
            {
                claim.LecturerId = "LEC001"; // In real app, get from authentication
                claim.SubmissionDate = DateTime.Now;
                claim.Status = ClaimStatus.Pending;

                _context.Claims.Add(claim);
                await _context.SaveChangesAsync();

                // Handle document uploads
                if (documents != null && documents.Any())
                {
                    await UploadDocuments(claim.Id, documents);
                }

                TempData["SuccessMessage"] = "Claim submitted successfully!";
                return RedirectToAction(nameof(Dashboard));
            }

            return View(claim);
        }

        private async Task UploadDocuments(int claimId, List<IFormFile> documents)
        {
            var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads");
            if (!Directory.Exists(uploadsPath))
            {
                Directory.CreateDirectory(uploadsPath);
            }

            foreach (var document in documents)
            {
                if (document.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(document.FileName);
                    var filePath = Path.Combine(uploadsPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await document.CopyToAsync(stream);
                    }

                    var doc = new Document
                    {
                        FileName = document.FileName,
                        FilePath = fileName,
                        FileType = document.ContentType,
                        FileSize = document.Length,
                        ClaimId = claimId,
                        UploadDate = DateTime.Now
                    };

                    _context.Documents.Add(doc);
                }
            }

            await _context.SaveChangesAsync();
        }

        // GET: Lecturer/ClaimDetails/5
        public async Task<IActionResult> ClaimDetails(int id)
        {
            var claim = await _context.Claims
                .Include(c => c.Documents)
                .Include(c => c.Lecturer)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (claim == null)
            {
                return NotFound();
            }

            return View(claim);
        }
    }
}