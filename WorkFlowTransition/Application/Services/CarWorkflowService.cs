using Microsoft.EntityFrameworkCore;
using WorkFlowTransition.Application.DTO;
using WorkFlowTransition.Domain.Entities;
using WorkFlowTransition.Enums;
using WorkFlowTransition.Models;
using WorkFlowTransition.Persistence;

namespace WorkFlowTransition.Application.Services
{
    public class CarWorkflowService : ICarWorkflowService
    {
        private readonly CarDbContext _context;
        public CarWorkflowService(CarDbContext context)
        {
            _context = context;
        }
        public async Task<WorkflowTransitionResult> TransitionAsync(Guid carId, WorkflowTransitionRequest request, string userEmail, IReadOnlyCollection<string> roles,
            CancellationToken cancellationToken = default)
        {
            var car = await _context.Cars
            .FirstOrDefaultAsync(
            x => x.Id == carId,
            cancellationToken);

            if (car == null)
                throw new KeyNotFoundException("CAR not found.");

            var oldStatus = car.Status;
            var newStatus = request.TargetStatus;

            // Step 1: Check concurrency
            if (car.Version != request.ExpectedVersion)
            {
                throw new DbUpdateConcurrencyException(
                "CAR has been modified by another user.");
            }

            // Step 2: Validate transition
            //ValidateTransition(oldStatus, newStatus);

            // Step 3: Validate role and assignment
            //ValidateAuthorization(
            //car,
            //oldStatus,
            //newStatus,
            //userEmail,
            //roles);

            // Step 4: Validate required fields
            ValidateRequiredFields(
            car,
            oldStatus,
            newStatus,
            request.Comment);

            // Step 5: Begin database transaction
            await using var transaction =
            await _context.Database.BeginTransactionAsync(
            cancellationToken);

            // Step 6: Update CAR
            car.Status = newStatus;

            car.Version++;

            car.UpdatedAtUtc = DateTime.UtcNow;

            if (newStatus == CarStatus.Closed)
            {
                car.ClosedAtUtc = DateTime.UtcNow;
            }

            if (newStatus == CarStatus.Cancelled)
            {
                car.CancellationComment = request.Comment;
            }

            // Step 7: Create audit history
            _context.CarAudits.Add(new CarAudit
            {
                CarId = car.Id,
                Action = "StatusTransition",
                OldStatus = oldStatus.ToString(),
                NewStatus = newStatus.ToString(),
                PerformedBy = userEmail,
                Comment = request.Comment,
                PerformedAtUtc = DateTime.UtcNow
            });

            // Step 8: Save changes
            await _context.SaveChangesAsync(cancellationToken);

            // Step 9: Commit transaction
            await transaction.CommitAsync(cancellationToken);

            return new WorkflowTransitionResult(
            car.Id,
            oldStatus.ToString(),
            newStatus.ToString(),
            car.Version,
            car.UpdatedAtUtc);
        }

        private static void ValidateRequiredFields(Car car, CarStatus current, CarStatus target, string? comment)
        {
            // T1
            if (current == CarStatus.Draft &&
            target == CarStatus.Open)
            {
                if (string.IsNullOrWhiteSpace(car.Title) ||
                string.IsNullOrWhiteSpace(car.Description) ||
                string.IsNullOrWhiteSpace(car.Source) ||
                string.IsNullOrWhiteSpace(car.Severity) ||
                string.IsNullOrWhiteSpace(car.Plant) ||
                string.IsNullOrWhiteSpace(car.OwnerEmail) ||
                string.IsNullOrWhiteSpace(car.ApproverEmail) ||
                car.DueDate == default)
                {
                    throw new ArgumentException(
                    "Required CAR fields must be completed.");
                }
            }

            // T3
            if (target == CarStatus.RootCauseAnalysis &&
            string.IsNullOrWhiteSpace(car.ContainmentAction))
            {
                throw new ArgumentException(
                "Containment action is required.");
            }

            // T4
            if (current == CarStatus.RootCauseAnalysis &&
            target == CarStatus.CorrectiveAction &&
            string.IsNullOrWhiteSpace(car.RootCause))
            {
                throw new ArgumentException(
                "Root cause is required.");
            }

            // T5
            if (target == CarStatus.Verification &&
            string.IsNullOrWhiteSpace(car.CorrectiveActionPlan))
            {
                throw new ArgumentException(
                "Corrective action plan is required.");
            }

            // T6
            if (target == CarStatus.Closed &&
            string.IsNullOrWhiteSpace(car.VerificationNotes))
            {
                throw new ArgumentException(
                "Verification notes are required.");
            }

            // T7
            if (current == CarStatus.Verification &&
            target == CarStatus.CorrectiveAction &&
            string.IsNullOrWhiteSpace(comment))
            {
                throw new ArgumentException(
                "Rejection comment is required.");
            }

            // T8
            if (target == CarStatus.Cancelled &&
            string.IsNullOrWhiteSpace(comment))
            {
                throw new ArgumentException(
                "Cancellation comment is required.");
            }
        }

        //private static void ValidateAuthorization(Car car, CarStatus current, CarStatus target, string userEmail, IReadOnlyCollection<string> roles)
        //{
        //    bool isInitiator =
        //    roles.Contains("Car.Initiator") &&
        //    //SameEmail(car.InitiatorEmail, userEmail);

        //    //bool isOwner =
        //    //roles.Contains("Car.Owner") &&
        //    //SameEmail(car.OwnerEmail, userEmail);

        //    //bool isApprover =
        //    //roles.Contains("Car.Approver") &&
        //    //SameEmail(car.ApproverEmail, userEmail);

        //    bool authorized;

        //    if (target == CarStatus.Cancelled)
        //    {
        //        // T8
        //        authorized = isApprover;
        //    }
        //    else if (current == CarStatus.Draft &&
        //    target == CarStatus.Open)
        //    {
        //        // T1
        //        authorized = isInitiator;
        //    }
        //    else if (current == CarStatus.Verification)
        //    {
        //        // T6 and T7
        //        authorized = isApprover;
        //    }
        //    else
        //    {
        //        // T2 through T5
        //        authorized = isOwner;
        //    }

        //    if (!authorized)
        //    {
        //        throw new UnauthorizedAccessException(
        //        "User is not authorized for this transition.");
        //    }
        //}

        private static void ValidateTransition(CarStatus current, CarStatus target)
        {
            if (current == CarStatus.Closed ||
            current == CarStatus.Cancelled)
            {
                throw new InvalidOperationException(
                "Cannot transition a completed CAR.");
            }

            // T8: Any nonterminal state to Cancelled
            if (target == CarStatus.Cancelled)
                return;

            bool allowed = (current, target) switch
            {
                // T1
                (CarStatus.Draft, CarStatus.Open) => true,

                // T2
                (CarStatus.Open,
                CarStatus.Containment) => true,

                // T3
                (CarStatus.Containment,
                CarStatus.RootCauseAnalysis) => true,

                // T4
                (CarStatus.RootCauseAnalysis,
                CarStatus.CorrectiveAction) => true,

                // T5
                (CarStatus.CorrectiveAction,
                CarStatus.Verification) => true,

                // T6
                (CarStatus.Verification,
                CarStatus.Closed) => true,

                // T7
                (CarStatus.Verification,
                CarStatus.CorrectiveAction) => true,

                _ => false
            };

            if (!allowed)
            {
                throw new InvalidOperationException(
                $"Invalid transition: {current} to {target}");
            }
        }
    }
}
