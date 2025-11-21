using System;
using System.ComponentModel.DataAnnotations;

namespace CMCS.Models
{
    public class Claim
    {
        public int Id { get; set; }

        [Required]
        public string LecturerId { get; set; }

        [Required]
        [Display(Name = "Hours Worked")]
        [Range(1, 200, ErrorMessage = "Hours worked must be between 1 and 200")]
        public decimal HoursWorked { get; set; }

        [Required]
        [Display(Name = "Hourly Rate")]
        [Range(50, 1000, ErrorMessage = "Hourly rate must be between 50 and 1000")]
        public decimal HourlyRate { get; set; }

        [Display(Name = "Total Amount")]
        public decimal TotalAmount => HoursWorked * HourlyRate;

        [Display(Name = "Additional Notes")]
        [StringLength(500)]
        public string AdditionalNotes { get; set; }

        [Display(Name = "Submission Date")]
        public DateTime SubmissionDate { get; set; } = DateTime.Now;

        public ClaimStatus Status { get; set; } = ClaimStatus.Pending;

        [Display(Name = "Approved/Rejected By")]
        public string ApprovedBy { get; set; }

        [Display(Name = "Decision Date")]
        public DateTime? DecisionDate { get; set; }

        [Display(Name = "Rejection Reason")]
        public string RejectionReason { get; set; }

        // Navigation properties
        public virtual Lecturer Lecturer { get; set; }
        public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
    }

    public enum ClaimStatus
    {
        Pending,
        Approved,
        Rejected
    }
}