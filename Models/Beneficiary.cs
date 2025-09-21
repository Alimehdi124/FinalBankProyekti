using System.ComponentModel.DataAnnotations;

namespace FinalBank.Models
{
    public class Beneficiary
    {
        [Key]
        public int BeneficiaryId { get; set; }

        [Required, MaxLength(50)]
        public string? Name { get; set; }

        [Required, MaxLength(20)]
        public string? AccountNumber { get; set; }

        [MaxLength(10)]
        public string? BankCode { get; set; }

        [MaxLength(50)]
        public string? BankName { get; set; }

        [MaxLength(10)]
        public string? BeneficiaryType { get; set; }

        public int UserId { get; set; }

        public virtual User? User { get; set; }
    }
}
