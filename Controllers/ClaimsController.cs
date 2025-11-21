using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using ContractClaims.Web.Data;
using ContractClaims.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using System.IO;
using System;
using System.Linq;

namespace ContractClaims.Web.Controllers
{
    public class ClaimsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly long _maxFileBytes = 5 * 1024 * 1024; // 5 MB
        private readonly string[] _permittedExtensions = { ".pdf", ".docx", ".xlsx" };

        public ClaimsController(ApplicationDbContext db)
        {
            _db = db;
        }

        // Lecturer - submit form
        public IActionResult Create()
        {
            return View(new Claim());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Claim model, IFormFile upload)
        {
            if (!ModelState.IsValid) return View(model);

            if (upload != null)
            {
                if (upload.Length > _maxFileBytes)
                {
                    ModelState.AddModelError("upload", "File too large (max 5MB).");
                    return View(model);
                }

                var ext = Path.GetExtension(upload.FileName).ToLowerInvariant();
                if (!_permittedExtensions.Contains(ext))
                {
                    ModelState.AddModelError("upload", "Invalid file type. Allowed: .pdf, .docx, .xlsx");
                    return View(model);
                }

                var uploadsDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(uploadsDir)) Directory.CreateDirectory(uploadsDir);
                var fileName = $"{Guid.NewGuid()}{ext}";
                var filePath = Path.Combine(uploadsDir, fileName);
                using (var stream = System.IO.File.Create(filePath))
                {
                    await upload.CopyToAsync(stream);
                }
                model.UploadedFilePath = $"/uploads/{fileName}";
            }

            // In real app, set LecturerId = current user id
            model.LecturerId = "lecturer@example.com";
            model.Status = ClaimStatus.Pending;
            model.SubmittedAt = DateTime.UtcNow;

            _db.Claims.Add(model);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Claim submitted successfully.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Index()
        {
            // Show only lecturer's claims; simplified
            var claims = await _db.Claims.OrderByDescending(c => c.SubmittedAt).ToListAsync();
            return View(claims);
        }

        public async Task<IActionResult> Details(int id)
        {
            var claim = await _db.Claims.FindAsync(id);
            if (claim == null) return NotFound();
            return View(claim);
        }
    }
}
