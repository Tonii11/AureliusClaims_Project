using CMCS.Models;

namespace CMCS.Services
{
    public interface IClaimService
    {
        Task<ServiceResult> SubmitClaimAsync(Claim claim);
        Task<ServiceResult> ApproveClaimAsync(int claimId, string approvedBy);
        Task<ServiceResult> RejectClaimAsync(int claimId, string rejectedBy, string reason);
        Task<List<Claim>> GetPendingClaimsAsync();
        Task<List<Claim>> GetClaimsByLecturerAsync(string lecturerId);
        Task<ClaimValidationResult> ValidateClaimAsync(Claim claim);
        Task<ReportData> GenerateMonthlyReportAsync(int year, int month);
    }

    public class ServiceResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
    }

    public class ClaimValidationResult
    {
        public bool IsValid { get; set; }
        public List<string> ValidationErrors { get; set; } = new List<string>();
    }

    public class ReportData
    {
        public decimal TotalApprovedAmount { get; set; }
        public int TotalClaims { get; set; }
        public int ApprovedClaims { get; set; }
        public List<Claim> Claims { get; set; } = new List<Claim>();
    }
}