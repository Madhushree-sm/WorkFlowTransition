namespace WorkFlowTransition.Domain.Entities
{
    public class CarAudit
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid CarId { get; set; }

        public string Action { get; set; } = string.Empty;

        public string OldStatus { get; set; } = string.Empty;

        public string NewStatus { get; set; } = string.Empty;

        public string PerformedBy { get; set; } = string.Empty;

        public string? Comment { get; set; }

        public DateTime PerformedAtUtc { get; set; }
    }
}
