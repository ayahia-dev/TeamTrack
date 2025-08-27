using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeamTrack.Application.Projects;
using TeamTrack.Domain.Projects;

[Authorize(Roles = "ProjectManager")]
[ApiController]
[Route("api/[controller]")]
public class ProjectController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProjectController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("list")]
    public async Task<IActionResult> GetProjects([FromQuery] string? name, [FromQuery] string? status,
                                             [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(userIdString, out var userId))
        {
            return Unauthorized("Invalid user ID");
        }

        ProjectStatus? parsedStatus = null;
        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse(status, true, out ProjectStatus result))
        {
            parsedStatus = result;
        }

        var query = new GetProjectsListQuery
        {
            Name = name,
            Status = parsedStatus,
            Page = page,
            PageSize = pageSize
        };

        var projects = await _mediator.Send(query);

        if (projects.TotalCount == 0)
            return Ok(new { message = "There is no data to be displayed." });

        return Ok(projects);
    }

    [HttpPost("add")]
    public async Task<IActionResult> AddProject([FromBody] AddProjectCommand command)
    {
        var projectId = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetProjects), new { id = projectId }, new { id = projectId });
    }

    [HttpPut("edit")]
    public async Task<IActionResult> EditProject([FromBody] EditProjectCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result)
            return NotFound("Project not found or you're not authorized.");

        return Ok("Project updated successfully.");
    }

    [HttpDelete("delete/{id}")]
    public async Task<IActionResult> DeleteProject(Guid id)
    {
        var result = await _mediator.Send(new DeleteProjectCommand(id));

        if (!result)
            return NotFound("Project not found or you're not authorized to delete it.");

        return Ok("Project deleted successfully.");
    }
}