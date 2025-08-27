using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TeamTrack.Application.Tasks;
using TeamTrack.Domain.Tasks;

namespace TeamTrack.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TaskController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddTaskCommand command)
        {
            var taskId = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetById), new { id = taskId }, new { id = taskId });
        }


        [HttpGet("{id}")]
        public IActionResult GetById([FromRoute] string id)
        {
            // This is just a placeholder
            return Ok();
        }

        [HttpGet("list")]
        public async Task<IActionResult> GetTasks([FromQuery] Guid projectId, [FromQuery] string? title, [FromQuery] Guid? assignedUserId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            if (projectId == Guid.Empty)
                return BadRequest("Project ID is required");

            var filter = new TaskFilter
            {
                Title = title,
                AssignedUserId = assignedUserId,
                ProjectId = projectId
            };

            var query = new GetTasksListQuery(filter, page, pageSize);
            var tasks = await _mediator.Send(query);

            if (!tasks.Any())
                return Ok("There is no data to be displayed");

            return Ok(tasks);
        }

        [HttpPut("{taskId}")]
        public async Task<IActionResult> EditTask(Guid taskId, [FromBody] EditTaskCommand command)
        {
            if (taskId != command.TaskId)
                return BadRequest("Mismatched Task ID");

            var result = await _mediator.Send(command);

            if (result.IsFailure)
                return BadRequest(result.Error);

            return NoContent(); 
        }

        [HttpDelete("{taskId}")]
        public async Task<IActionResult> DeleteTask(Guid taskId)
        {
            var command = new DeleteTaskCommand(taskId);
            var result = await _mediator.Send(command);

            if (result.IsFailure)
                return NotFound(result.Error);

            return NoContent(); 
        }
    }
}
