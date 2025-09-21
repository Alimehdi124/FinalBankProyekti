using System;
using System.ComponentModel.DataAnnotations;

namespace FinalBank.Models
{
    public class Transaction
    {
        [Key]
        public int TransactionId { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public DateTime TransactionDate { get; set; }

        [Required, MaxLength(10)]
        public string? TransactionType { get; set; }

        [MaxLength(255)]
        public string? Description { get; set; }

        [MaxLength(20)]
        public string? Status { get; set; }

        public int FromAccountId { get; set; }
        public int? ToAccountId { get; set; }

        public virtual Account? FromAccount { get; set; }
        public virtual Account? ToAccount { get; set; }
    }
}