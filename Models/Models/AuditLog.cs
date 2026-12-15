using System.ComponentModel.DataAnnotations;

namespace Models.Models
{
    // SC-D01..D05: Append-only audit trail for appointment state transitions.
    // Intentionally has no foreign keys or navigation properties so audit records
    // survive deletion of the referenced appointment or user account.
    public class AuditLog
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(450)]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [MaxLength(256)]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [MaxLength(32)]
        public string Action { get; set; } = string.Empty;

        [Required]
        [MaxLength(128)]
        public string EntityType { get; set; } = string.Empty;

        [Required]
        [MaxLength(128)]
        public string EntityId { get; set; } = string.Empty;

        public string? OldValues { get; set; }

        public string? NewValues { get; set; }

        [MaxLength(64)]
        public string? IpAddress { get; set; }

        public DateTime TimestampUtc { get; set; }
    }
}
