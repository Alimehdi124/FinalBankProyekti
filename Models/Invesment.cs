using System;
using System.ComponentModel.DataAnnotations;

namespace FinalBank.Models
{
    public class Investment
    {
        [Key]
        public int InvestmentId { get; set; }

        [Required]
        public decimal InvestmentAmount { get; set; }

        [Required]
        public decimal ExpectedReturnRate { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        public DateTime MaturityDate { get; set; }

        [Required, MaxLength(20)]
        public string? InvestmentType { get; set; }

        [MaxLength(20)]
        public string? Status { get; set; }

        public int UserId { get; set; }
        public int AccountId { get; set; }

        public virtual User? User { get; set; }
        public virtual Account? Account { get; set; }
    }
}