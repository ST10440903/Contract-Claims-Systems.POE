using System;
using System.ComponentModel.DataAnnotations;

namespace Contract_Claims_Systems.POE.Models
{
    public class Document
    {
        public int Id { get; set; }

        [Required]
        public string DocumentId { get; set; }

        [Required]
        public string ClaimId { get; set; }

        [Required]
        public string FileName { get; set; }

        [Required]
        public string FilePath { get; set; }

        public string FileType { get; set; }

        public long FileSize { get; set; }

        public DateTime UploadDate { get; set; } = DateTime.Now;

        public string UploadedBy { get; set; }
    }
}