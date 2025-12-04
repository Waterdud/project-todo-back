using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using todo_project_b.Data;
using todo_project_b.DTOs;
using todo_project_b.Models;

namespace todo_project_b.Controllers;

[ApiController]
[Route("tasks")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly AppDbContext _context;

    public TasksController(AppDbContext context)
    {
        _context = context;
    }

    private int GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.Parse(userIdClaim ?? "0");
    }

    /// <summary>
    /// Create a new task
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TaskResponse>> CreateTask([FromBody] CreateTaskRequest request)
    {
        var userId = GetUserId();

        var task = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            Deadline = request.Deadline,
            Subject = request.Subject,
            Type = request.Type,
            Status = request.Status,
            Comments = request.Comments,
            UserId = userId
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        var response = MapToResponse(task);
        return CreatedAtAction(nameof(GetTaskById), new { id = task.Id }, response);
    }

    /// <summary>
    /// Get all tasks for the current user
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TaskResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TaskResponse>>> GetTasks(
        [FromQuery] int page = 1,
        [FromQuery] int limit = 20,
        [FromQuery] string? sortBy = "deadline",
        [FromQuery] string? order = "asc")
    {
        var userId = GetUserId();
        
        var query = _context.Tasks.Where(t => t.UserId == userId);

        // Sorting
        query = sortBy?.ToLower() switch
        {
            "title" => order?.ToLower() == "desc" 
                ? query.OrderByDescending(t => t.Title) 
                : query.OrderBy(t => t.Title),
            "deadline" => order?.ToLower() == "desc" 
                ? query.OrderByDescending(t => t.Deadline) 
                : query.OrderBy(t => t.Deadline),
            _ => query.OrderBy(t => t.Deadline)
        };

        // Pagination
        var tasks = await query
            .Skip((page - 1) * limit)
            .Take(limit)
            .ToListAsync();

        return Ok(tasks.Select(MapToResponse));
    }

    /// <summary>
    /// Get a specific task by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskResponse>> GetTaskById(int id)
    {
        var userId = GetUserId();
        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (task == null)
        {
            return NotFound(new { message = "Task not found" });
        }

        return Ok(MapToResponse(task));
    }

    /// <summary>
    /// Update a task (full update)
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskResponse>> UpdateTask(int id, [FromBody] CreateTaskRequest request)
    {
        var userId = GetUserId();
        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (task == null)
        {
            return NotFound(new { message = "Task not found" });
        }

        task.Title = request.Title;
        task.Description = request.Description;
        task.Deadline = request.Deadline;
        task.Subject = request.Subject;
        task.Type = request.Type;
        task.Status = request.Status;
        task.Comments = request.Comments;
        task.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(MapToResponse(task));
    }

    /// <summary>
    /// Partially update a task
    /// </summary>
    [HttpPatch("{id}")]
    [ProducesResponseType(typeof(TaskResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskResponse>> PatchTask(int id, [FromBody] UpdateTaskRequest request)
    {
        var userId = GetUserId();
        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (task == null)
        {
            return NotFound(new { message = "Task not found" });
        }

        if (request.Title != null) task.Title = request.Title;
        if (request.Description != null) task.Description = request.Description;
        if (request.Deadline.HasValue) task.Deadline = request.Deadline.Value;
        if (request.Subject != null) task.Subject = request.Subject;
        if (request.Type != null) task.Type = request.Type;
        if (request.Status != null) task.Status = request.Status;
        if (request.Comments != null) task.Comments = request.Comments;
        
        task.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(MapToResponse(task));
    }

    /// <summary>
    /// Delete a task
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var userId = GetUserId();
        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

        if (task == null)
        {
            return NotFound(new { message = "Task not found" });
        }

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Search tasks by keyword
    /// </summary>
    [HttpGet("search")]
    [ProducesResponseType(typeof(IEnumerable<TaskResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TaskResponse>>> SearchTasks([FromQuery] string q)
    {
        var userId = GetUserId();
        
        var tasks = await _context.Tasks
            .Where(t => t.UserId == userId && (
                t.Title.Contains(q) ||
                t.Description.Contains(q) ||
                t.Comments.Contains(q) ||
                t.Subject.Contains(q) ||
                t.Type.Contains(q) ||
                t.Status.Contains(q)
            ))
            .ToListAsync();

        return Ok(tasks.Select(MapToResponse));
    }

    private static TaskResponse MapToResponse(TaskItem task)
    {
        return new TaskResponse
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Deadline = task.Deadline,
            Subject = task.Subject,
            Type = task.Type,
            Status = task.Status,
            Comments = task.Comments,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt,
            UserId = task.UserId
        };
    }
}
