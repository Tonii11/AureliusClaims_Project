using Microsoft.AspNetCore.Mvc;
using ContractClaims.Web.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System;

namespace ContractClaims.Web.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        public AdminController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Pending()
        {
            var pending = await _db.Claims.Where(c => c.Status == Models.ClaimStatus.Pending)
                                          .OrderBy(c => c.SubmittedAt)
                                          .ToListAsync();
            return View(pending);
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            var c = await _db.Claims.FindAsync(id);
            if (c == null) return NotFound();
            c.Status = Models.ClaimStatus.Approved;
            c.ReviewedAt = DateTime.UtcNow;
            c.ReviewedById = "coordinator@example.com";
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Pending));
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            var c = await _db.Claims.FindAsync(id);
            if (c == null) return NotFound();
            c.Status = Models.ClaimStatus.Rejected;
            c.ReviewedAt = DateTime.UtcNow;
            c.ReviewedById = "coordinator@example.com";
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Pending));
        }
    }
}
