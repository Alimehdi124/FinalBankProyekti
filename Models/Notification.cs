using System;
using System.ComponentModel.DataAnnotations;

namespace FinalBank.Models
{
    public class Notification
    {
        [Key]
        public int NotificationId { get; set; }

        [Required, MaxLength(200)]
        public string? Message { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        public bool IsRead { get; set; }

        [MaxLength(20)]
        public string? NotificationType { get; set; }

        public int UserId { get; set; }

        public virtual User? User { get; set; }
    }
}