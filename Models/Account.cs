using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FinalBank.Models
{
    public class Account
    {
        [Key]
        public int AccountId { get; set; }

        [Required, MaxLength(20)]
        public string? AccountNumber { get; set; }

        [Required]
        public decimal Balance { get; set; }

        [Required]
        public DateTime OpeningDate { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [MaxLength(10)]
        public string? AccountType { get; set; }

        public decimal OverdraftLimit { get; set; }

        public int UserId { get; set; }
        public int BranchId { get; set; }

        public virtual User? User { get; set; }
        public virtual Branch? Branch { get; set; }
        public virtual ICollection<Transaction>? Transactions { get; set; }
        public virtual ICollection<Card>? Cards { get; set; }
    }
}