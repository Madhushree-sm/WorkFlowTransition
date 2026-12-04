namespace WorkFlowTransition.Models
{
    public class NotificationOutbox
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid CarId { get; set; }

        public string EventType { get; set; } = string.Empty;

        public string RecipientEmail { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending";

        public string DedupKey { get; set; } = string.Empty;

        public int RetryCount { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public DateTime? ProcessedAtUtc { get; set; }
    }
}
