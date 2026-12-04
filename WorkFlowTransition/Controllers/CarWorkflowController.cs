using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WorkFlowTransition.Application.DTO;
using WorkFlowTransition.Models;

namespace WorkFlowTransition.Controllers
{
    public class CarWorkflowController : Controller
    {
        private readonly ICarWorkflowService _workflowService;

        public CarWorkflowController(ICarWorkflowService workflowService)
        {
            _workflowService = workflowService;
        }

        [HttpPost("{id:guid}/transitions")]
        public async Task<IActionResult> Transition(
        Guid id,
        [FromBody] WorkflowTransitionRequest request,
        CancellationToken cancellationToken)
        {
            var userEmail =
            User.FindFirstValue(ClaimTypes.Email);

            if (string.IsNullOrWhiteSpace(userEmail))
                return Unauthorized();

            var roles = User.FindAll(ClaimTypes.Role)
            .Select(x => x.Value)
            .ToArray();

            try
            {
                var result = await _workflowService.TransitionAsync(
                id,
                request,
                userEmail,
                roles,
                cancellationToken);

                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(403, new { message = ex.Message });
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
