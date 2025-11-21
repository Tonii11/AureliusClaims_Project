using System;
using System.ComponentModel.DataAnnotations;

namespace CMCS.Models
{
    public class Document
    {
        public int Id { get; set; }

        [Required]
        public string FileName { get; set; }

        [Required]
        public string FilePath { get; set; }

        [Display(Name = "Upload Date")]
        public DateTime UploadDate { get; set; } = DateTime.Now;

        public string FileType { get; set; }

        public long FileSize { get; set; }

        // Foreign key
        public int ClaimId { get; set; }

        // Navigation property
        public virtual Claim Claim { get; set; }
    }
}