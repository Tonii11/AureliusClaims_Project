using Microsoft.EntityFrameworkCore;
using CMCS.Models;
using CMCS.Data;

namespace CMCS.Services
{
    public class ClaimService : IClaimService
    {
        private readonly ApplicationDbContext _context;

        public ClaimService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ServiceResult> SubmitClaimAsync(Claim claim)
        {
            try
            {
                // Validate claim
                var validationResult = await ValidateClaimAsync(claim);
                if (!validationResult.IsValid)
                {
                    return new ServiceResult
                    {
                        Success = false,
                        ErrorMessage = string.Join(", ", validationResult.ValidationErrors)
                    };
                }

                // Set default values
                claim.SubmissionDate = DateTime.Now;
                claim.Status = ClaimStatus.Pending;

                _context.Claims.Add(claim);
                await _context.SaveChangesAsync();

                return new ServiceResult { Success = true };
            }
            catch (Exception ex)
            {
                return new ServiceResult { Success = false, ErrorMessage = ex.Message };
            }
        }

        public async Task<ClaimValidationResult> ValidateClaimAsync(Claim claim)
        {
            var result = new ClaimValidationResult { IsValid = true };

            // Check if lecturer exists
            var lecturer = await _context.Lecturers.FindAsync(claim.LecturerId);
            if (lecturer == null)
            {
                result.ValidationErrors.Add("Lecturer not found");
                result.IsValid = false;
            }

            // Validate hours
            if (claim.HoursWorked < 1 || claim.HoursWorked > 200)
            {
                result.ValidationErrors.Add("Hours worked must be between 1 and 200");
                result.IsValid = false;
            }

            // Validate hourly rate
            if (claim.HourlyRate < 50 || claim.HourlyRate > 1000)
            {
                result.ValidationErrors.Add("Hourly rate must be between R50 and R1000");
                result.IsValid = false;
            }

            // Check for duplicate claims in the same month
            var existingClaims = await _context.Claims
                .Where(c => c.LecturerId == claim.LecturerId &&
                           c.SubmissionDate.Year == DateTime.Now.Year &&
                           c.SubmissionDate.Month == DateTime.Now.Month)
                .ToListAsync();

            if (existingClaims.Any())
            {
                result.ValidationErrors.Add("A claim has already been submitted for this month");
                result.IsValid = false;
            }

            return result;
        }

        public async Task<ServiceResult> ApproveClaimAsync(int claimId, string approvedBy)
        {
            try
            {
                var claim = await _context.Claims.FindAsync(claimId);
                if (claim == null)
                {
                    return new ServiceResult { Success = false, ErrorMessage = "Claim not found" };
                }

                claim.Status = ClaimStatus.Approved;
                claim.ApprovedBy = approvedBy;
                claim.DecisionDate = DateTime.Now;

                await _context.SaveChangesAsync();

                // Trigger automated notifications or further processing
                await ProcessApprovedClaimAsync(claim);

                return new ServiceResult { Success = true };
            }
            catch (Exception ex)
            {
                return new ServiceResult { Success = false, ErrorMessage = ex.Message };
            }
        }

        private async Task ProcessApprovedClaimAsync(Claim claim)
        {
            // This method can be extended to:
            // 1. Send email notifications
            // 2. Generate payment records
            // 3. Update financial systems
            // 4. Trigger workflow processes

            // Example: Log the approval for auditing
            Console.WriteLine($"Claim {claim.Id} approved by {claim.ApprovedBy} for amount R{claim.TotalAmount}");

            // In a real application, you might integrate with:
            // - Email services (SendGrid, SMTP)
            // - Payment gateways
            // - Accounting software
            // - Workflow engines
        }

        public async Task<ReportData> GenerateMonthlyReportAsync(int year, int month)
        {
            var claims = await _context.Claims
                .Include(c => c.Lecturer)
                .Where(c => c.SubmissionDate.Year == year && c.SubmissionDate.Month == month)
                .ToListAsync();

            var report = new ReportData
            {
                Claims = claims,
                TotalClaims = claims.Count,
                ApprovedClaims = claims.Count(c => c.Status == ClaimStatus.Approved),
                TotalApprovedAmount = claims.Where(c => c.Status == ClaimStatus.Approved).Sum(c => c.TotalAmount)
            };

            return report;
        }

        // Other methods implementation...
        public async Task<ServiceResult> RejectClaimAsync(int claimId, string rejectedBy, string reason)
        {
            // Implementation similar to ApproveClaimAsync
            var claim = await _context.Claims.FindAsync(claimId);
            if (claim == null)
                return new ServiceResult { Success = false, ErrorMessage = "Claim not found" };

            claim.Status = ClaimStatus.Rejected;
            claim.ApprovedBy = rejectedBy;
            claim.DecisionDate = DateTime.Now;
            claim.RejectionReason = reason;

            await _context.SaveChangesAsync();
            return new ServiceResult { Success = true };
        }

        public async Task<List<Claim>> GetPendingClaimsAsync()
        {
            return await _context.Claims
                .Include(c => c.Lecturer)
                .Include(c => c.Documents)
                .Where(c => c.Status == ClaimStatus.Pending)
                .OrderBy(c => c.SubmissionDate)
                .ToListAsync();
        }

        public async Task<List<Claim>> GetClaimsByLecturerAsync(string lecturerId)
        {
            return await _context.Claims
                .Include(c => c.Documents)
                .Where(c => c.LecturerId == lecturerId)
                .OrderByDescending(c => c.SubmissionDate)
                .ToListAsync();
        }
    }
}