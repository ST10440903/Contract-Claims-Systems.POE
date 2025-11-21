using System;
using System.ComponentModel.DataAnnotations;

namespace Contract_Claims_Systems.POE.Models
{
    public class Claim
    {
        public int Id { get; set; }

        [Required]
        public string ClaimId { get; set; }

        [Required]
        public string LecturerName { get; set; }

        [Required]
        public string EmployeeId { get; set; }

        [Required]
        public string Faculty { get; set; }

        [Required]
        public string Month { get; set; }

        // AUTO-CALCULATION FIELDS
        [Required(ErrorMessage = "Hours worked is required")]
        [Range(1, 744, ErrorMessage = "Hours must be between 1 and 744")]
        public decimal HoursWorked { get; set; }

        [Required(ErrorMessage = "Hourly rate is required")]
        [Range(50, 1000, ErrorMessage = "Hourly rate must be between R50 and R1000")]
        public decimal HourlyRate { get; set; }

        // AUTO-CALCULATED FIELD
        public decimal CalculatedAmount { get; set; }

        public string Description { get; set; }

        public DateTime SubmissionDate { get; set; } = DateTime.Now;

        // APPROVAL WORKFLOW FIELDS
        public string Status { get; set; } = "Pending";
        public string ApprovedBy { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string RejectionReason { get; set; }

        // AUTO-VERIFICATION FIELDS
        public bool IsWithinPolicy { get; set; } = true;
        public string VerificationNotes { get; set; }
    }
}