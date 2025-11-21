using Microsoft.AspNetCore.Mvc;
using CMCS.Models;
using CMCS.Services;
using CMCS.Data;

namespace CMCS.Controllers
{
	public class HRController : Controller
	{
		private readonly ApplicationDbContext _context;
		private readonly IClaimService _claimService;

		public HRController(ApplicationDbContext context, IClaimService claimService)
		{
			_context = context;
			_claimService = claimService;
		}

		public async Task<IActionResult> Dashboard()
		{
			var currentMonth = DateTime.Now.Month;
			var currentYear = DateTime.Now.Year;

			var report = await _claimService.GenerateMonthlyReportAsync(currentYear, currentMonth);

			ViewBag.TotalClaims = report.TotalClaims;
			ViewBag.ApprovedClaims = report.ApprovedClaims;
			ViewBag.TotalAmount = report.TotalApprovedAmount;

			return View(report.Claims);
		}

		public async Task<IActionResult> GenerateReport(int? year, int? month)
		{
			var reportYear = year ?? DateTime.Now.Year;
			var reportMonth = month ?? DateTime.Now.Month;

			var report = await _claimService.GenerateMonthlyReportAsync(reportYear, reportMonth);

			return View(report);
		}

		public async Task<IActionResult> ExportToExcel(int year, int month)
		{
			var report = await _claimService.GenerateMonthlyReportAsync(year, month);

			// In a real application, you would use a library like EPPlus or ClosedXML
			// to generate Excel files. Here's a simplified version:

			var csvContent = "Lecturer,Submission Date,Hours,Rate,Total Amount,Status\n";
			foreach (var claim in report.Claims)
			{
				csvContent += $"{claim.Lecturer?.FullName},{claim.SubmissionDate:yyyy-MM-dd},{claim.HoursWorked},{claim.HourlyRate},{claim.TotalAmount},{claim.Status}\n";
			}

			var fileName = $"ClaimsReport_{year}_{month}.csv";
			return File(System.Text.Encoding.UTF8.GetBytes(csvContent), "text/csv", fileName);
		}

		public async Task<IActionResult> ManageLecturers()
		{
			var lecturers = await _context.Lecturers.ToListAsync();
			return View(lecturers);
		}

		[HttpPost]
		public async Task<IActionResult> UpdateLecturer(string id, Lecturer lecturer)
		{
			if (id != lecturer.Id)
			{
				return NotFound();
			}

			if (ModelState.IsValid)
			{
				try
				{
					_context.Update(lecturer);
					await _context.SaveChangesAsync();
					TempData["SuccessMessage"] = "Lecturer updated successfully!";
				}
				catch (DbUpdateConcurrencyException)
				{
					if (!LecturerExists(lecturer.Id))
					{
						return NotFound();
					}
					else
					{
						throw;
					}
				}
				return RedirectToAction(nameof(ManageLecturers));
			}
			return View(lecturer);
		}

		private bool LecturerExists(string id)
		{
			return _context.Lecturers.Any(e => e.Id == id);
		}
	}
}