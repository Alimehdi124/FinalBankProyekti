using System;
using System.ComponentModel.DataAnnotations;

namespace FinalBank.Models
{
    public class Loan
    {
        [Key]
        public int? LoanId { get; set; }

        [Required]
        public decimal LoanAmount { get; set; }

        [Required]
        public decimal InterestRate { get; set; }

        [Required]
        public int TermMonths { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required, MaxLength(15)]
        public string? LoanType { get; set; }

        [MaxLength(20)]
        public string? Status { get; set; }

        public decimal RemainingBalance { get; set; }

        public int UserId { get; set; }
        public int AccountId { get; set; }

        public virtual User? User { get; set; }
        public virtual Account? Account { get; set; }
        public DateTime RejectionDate { get; internal set; }
        public int RejectedByUserId { get; internal set; }
        public DateTime ApprovalDate { get; internal set; }
        public int ApprovedByUserId { get; internal set; }
        public string? RejectionReason { get; internal set; }
    }
}