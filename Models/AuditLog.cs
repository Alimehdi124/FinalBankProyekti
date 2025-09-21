using System;
using System.ComponentModel.DataAnnotations;

namespace FinalBank.Models
{
    public class AuditLog
    {
        [Key]
        public int AuditLogId { get; set; }

        [Required, MaxLength(50)]
        public string? Action { get; set; }

        [Required, MaxLength(50)]
        public string? TableName { get; set; }

        [Required]
        public DateTime ActionDate { get; set; }

        [Required]
        public int UserId { get; set; }

        public string? OldValues { get; set; }
        public string? NewValues { get; set; }
    }
}