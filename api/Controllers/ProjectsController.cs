using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Testify.Api.Data;
using Testify.Api.Models;
using Testify.Api.Services;

namespace Testify.Api.Controllers;

[ApiController]
[Route("api/v1/projects")]
public class ProjectsController : ControllerBase
{
    private readonly TestifyDbContext _db;
    private readonly IAuditLogService _auditLogService;
    private readonly ILogger<ProjectsController> _logger;

    public ProjectsController(TestifyDbContext db, IAuditLogService auditLogService, ILogger<ProjectsController> logger)
    {
        _db = db;
        _auditLogService = auditLogService;
        _logger = logger;
    }

    private Guid GetUserIdFromToken()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        return userIdClaim != null ? Guid.Parse(userIdClaim) : Guid.Empty;
    }

    [HttpGet]
    public async Task<IActionResult> GetProjects([FromQuery] int limit = 50, [FromQuery] int offset = 0)
    {
        var userId = GetUserIdFromToken();
        if (userId == Guid.Empty)
            return Unauthorized(new { error = new { message = "Unauthorized", code = "UNAUTHORIZED" }, status = 401 });

        var pagingError = Paging.Validate(limit, offset);
        if (pagingError is not null)
            return BadRequest(new { error = new { message = pagingError, code = "INVALID_PAGING" }, status = 400 });

        var projects = await _db.Projects
            .Where(p => p.OwnerId == userId || p.Members.Any(m => m.UserId == userId))
            .OrderByDescending(p => p.CreatedAt)
            .ThenByDescending(p => p.Id)
            .Skip(offset)
            .Take(limit)
            .ToListAsync();
        return Ok(projects);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProject(Guid id)
    {
        var (denied, _) = await this.RequireProjectAccessAsync(_db, id, ProjectRole.Viewer);
        if (denied is not null) return denied;
        var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == id);
        if (project == null)
            return NotFound();

        return Ok(project);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProject([FromBody] CreateProjectRequest req)
    {
        var userId = GetUserIdFromToken();
        if (userId == Guid.Empty)
            return Unauthorized(new { error = new { message = "Unauthorized", code = "UNAUTHORIZED" }, status = 401 });

        if (string.IsNullOrWhiteSpace(req.Name))
            return BadRequest(new { error = new { message = "Name is required", code = "INVALID_NAME" }, status = 400 });

        if (req.Name.Length > 255)
            return BadRequest(new { error = new { message = "Name must be 255 characters or less", code = "INVALID_NAME" }, status = 400 });

        var project = new Project
        {
            Id = Guid.NewGuid(),
            Name = req.Name,
            Description = req.Description ?? string.Empty,
            OwnerId = userId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.Projects.Add(project);
        await _db.SaveChangesAsync();

        await _auditLogService.LogActionAsync(
            userId,
            "create_project",
            "project",
            project.Id,
            project.Id,
            new Dictionary<string, object> { { "name", project.Name } },
            HttpContext.Connection.RemoteIpAddress?.ToString()
        );

        return CreatedAtAction(nameof(GetProject), new { id = project.Id }, project);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProject(Guid id, [FromBody] UpdateProjectRequest req)
    {
        var userId = GetUserIdFromToken();
        if (userId == Guid.Empty)
            return Unauthorized(new { error = new { message = "Unauthorized", code = "UNAUTHORIZED" }, status = 401 });

        var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == id);
        if (project == null)
            return NotFound();

        if (project.OwnerId != userId)
            return this.ForbiddenResponse();

        if (string.IsNullOrWhiteSpace(req.Name))
            return BadRequest(new { error = new { message = "Name is required", code = "INVALID_NAME" }, status = 400 });

        if (req.Name.Length > 255)
            return BadRequest(new { error = new { message = "Name must be 255 characters or less", code = "INVALID_NAME" }, status = 400 });

        project.Name = req.Name;
        project.Description = req.Description ?? string.Empty;
        project.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        await _auditLogService.LogActionAsync(
            userId,
            "update_project",
            "project",
            project.Id,
            project.Id,
            new Dictionary<string, object> { { "name", project.Name } },
            HttpContext.Connection.RemoteIpAddress?.ToString()
        );

        return Ok(project);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProject(Guid id, [FromQuery] bool force = false)
    {
        var userId = GetUserIdFromToken();
        if (userId == Guid.Empty)
            return Unauthorized(new { error = new { message = "Unauthorized", code = "UNAUTHORIZED" }, status = 401 });

        var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == id);
        if (project == null)
            return NotFound();

        if (project.OwnerId != userId)
            return this.ForbiddenResponse();

        // A defect belongs to the project through its test case, the same rule the dashboard and defects list use.
        var defects = await _db.Defects.Where(d => d.TestCase.ProjectId == id).ToListAsync();
        if (defects.Count > 0 && !force)
            return Conflict(new { error = new { message = "This project has linked defects. Delete it with ?force=true to remove the defects, runs and test cases as well", code = "PROJECT_HAS_DEFECTS" }, status = 409 });

        // Delete the children explicitly, so PostgreSQL never has to cascade into the RESTRICT rules
        // (result to case, defect to case and result). One SaveChanges is one transaction, so it is all or nothing.
        var results = await _db.TestRunResults.Where(r => r.TestRun.ProjectId == id).ToListAsync();
        var runs = await _db.TestRuns.Where(r => r.ProjectId == id).ToListAsync();
        var cases = await _db.TestCases.Where(c => c.ProjectId == id).ToListAsync();

        _db.Defects.RemoveRange(defects);
        _db.TestRunResults.RemoveRange(results);
        _db.TestRuns.RemoveRange(runs);
        _db.TestCases.RemoveRange(cases);
        _db.Projects.Remove(project);
        await _db.SaveChangesAsync();

        // The project row is gone, so the entry cannot point at it (its foreign key would be rejected).
        // The project id and name are kept in the details instead.
        await _auditLogService.LogActionAsync(
            userId,
            "delete_project",
            "project",
            project.Id,
            null,
            new Dictionary<string, object> { { "project_id", project.Id }, { "project_name", project.Name }, { "force", force } },
            HttpContext.Connection.RemoteIpAddress?.ToString()
        );

        return NoContent();
    }
}

public class CreateProjectRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}

public class UpdateProjectRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}