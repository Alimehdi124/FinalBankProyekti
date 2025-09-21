using System;
using System.ComponentModel.DataAnnotations;

namespace FinalBank.Models
{
    public class Card
    {
        [Key]
        public int CardId { get; set; }

        [Required, MaxLength(16)]
        public string? CardNumber { get; set; }

        [Required, MaxLength(50)]
        public string? CardHolderName { get; set; }

        [Required]
        public DateTime ExpiryDate { get; set; }

        [Required, MaxLength(3)]
        public string? CVV { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [MaxLength(10)]
        public string? CardType { get; set; }

        public decimal DailyLimit { get; set; }

        public int AccountId { get; set; }
        public int UserId { get; set; }

        public virtual Account? Account { get; set; }
        public virtual User? User { get; set; }
    }
}