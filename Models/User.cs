using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FinalBank.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required, MaxLength(50)]
        public string? Name { get; set; }

        [Required, MaxLength(50)]
        public string? Surname { get; set; }

        [Required, MaxLength(50)]
        public string? Username { get; set; }

        [Required]
        public string? PasswordHash { get; set; }

        [Required, EmailAddress]
        public string? Email { get; set; }

        [Phone, MaxLength(15)]
        public string? PhoneNumber { get; set; }

        public DateTime DateOfBirth { get; set; }

        [MaxLength(200)]
        public string? Address { get; set; }

        public string? OTP { get; set; }
        public DateTime? OTPExpiry { get; set; }
        public bool IsEmailVerified { get; set; }
        public DateTime RegistrationDate { get; set; }
        public DateTime LastLoginDate { get; set; }

        public virtual ICollection<Account>? Accounts { get; set; }
        public virtual ICollection<Card>? Cards { get; set; }
        public virtual ICollection<Loan>? Loans { get; set; }
        public virtual ICollection<Investment>? Investments { get; set; }
        public virtual ICollection<Beneficiary>? Beneficiaries { get; set; }
        public virtual ICollection<Notification>? Notifications { get; set; }
    }
}