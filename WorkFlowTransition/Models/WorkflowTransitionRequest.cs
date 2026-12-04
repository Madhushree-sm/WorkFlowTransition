using WorkFlowTransition.Enums;

namespace WorkFlowTransition.Models
{
    public class WorkflowTransitionRequest
    {
        public CarStatus TargetStatus { get; set; }

        public string? Comment { get; set; }

        public int ExpectedVersion { get; set; }
    }
}
