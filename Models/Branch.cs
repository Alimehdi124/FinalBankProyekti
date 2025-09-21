using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace FinalBank.Models
{
    public class Branch
    {
        [Key]
        public int BranchId { get; set; }

        [Required, MaxLength(100)]
        public string? BranchName { get; set; }

        [Required, MaxLength(200)]
        public string? Address { get; set; }

        [Required, MaxLength(15)]
        public string? PhoneNumber { get; set; }

        [MaxLength(10)]
        public string? BranchCode { get; set; }

        public DateTime OpeningDate { get; set; }

        public virtual ICollection<Account>? Accounts { get; set; }
        public virtual ICollection<Employee>? Employees { get; set; }
    }
}