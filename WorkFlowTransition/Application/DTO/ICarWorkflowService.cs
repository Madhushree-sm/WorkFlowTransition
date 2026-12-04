using WorkFlowTransition.Models;

namespace WorkFlowTransition.Application.DTO
{
    public interface ICarWorkflowService
    {
        Task<WorkflowTransitionResult> TransitionAsync(
        Guid carId,
        WorkflowTransitionRequest request,
        string userEmail,
        IReadOnlyCollection<string> roles,
        CancellationToken cancellationToken = default);
    }
    public record WorkflowTransitionResult(
 Guid CarId,
 string PreviousStatus,
 string CurrentStatus,
 int Version,
 DateTime UpdatedAtUtc);
}
