using System;
using System.ComponentModel.DataAnnotations;

namespace FinalBank.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        [Required, MaxLength(50)]
        public string? Name { get; set; }

        [Required, MaxLength(50)]
        public string? Surname { get; set; }

        [Required, MaxLength(50)]
        public string? Position { get; set; }

        [Required]
        public DateTime HireDate { get; set; }

        [Required]
        public decimal Salary { get; set; }

        public int BranchId { get; set; }

        public virtual Branch? Branch { get; set; }
    }
}