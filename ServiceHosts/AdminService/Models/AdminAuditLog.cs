
using System.ComponentModel.DataAnnotations;

namespace AgriConnectApi.Models
{
    public class AdminAuditLog
    {
        [Key]
        public int AuditLogId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Action { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? AdminUserId { get; set; }

        public int? OfficerId { get; set; }

        public bool? PreviousStatus { get; set; }

        public bool? NewStatus { get; set; }

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
