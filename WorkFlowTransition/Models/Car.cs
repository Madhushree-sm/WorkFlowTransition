using WorkFlowTransition.Domain.Entities;
using WorkFlowTransition.Enums;

namespace WorkFlowTransition.Models
{
    public class Car
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string CarNumber { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Source { get; set; } = string.Empty;

        public string Severity { get; set; } = string.Empty;

        public string Plant { get; set; } = string.Empty;

        public string? Line { get; set; }

        public string? PartNumber { get; set; }

        public string InitiatorEmail { get; set; } = string.Empty;

        public string? OwnerEmail { get; set; }

        public string? ApproverEmail { get; set; }

        public DateOnly DueDate { get; set; }

        public string? ContainmentAction { get; set; }

        public string? RootCause { get; set; }

        public string? CorrectiveActionPlan { get; set; }

        public string? VerificationNotes { get; set; }

        public CarStatus Status { get; set; } = CarStatus.Draft;

        public DateTime CreatedAtUtc { get; set; }

        public DateTime? ClosedAtUtc { get; set; }

        public string? CancellationComment { get; set; }

        public DateTime UpdatedAtUtc { get; set; }

        public int Version { get; set; } = 1;

        public ICollection<CarAudit> AuditHistory { get; set; }
        = new List<CarAudit>();
    }
}
