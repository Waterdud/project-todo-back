using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using todo_project_b.Data;
using todo_project_b.DTOs;
using todo_project_b.Models;

namespace todo_project_b.Controllers;

[ApiController]
[Route("admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly AppDbContext _context;

    public AdminController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Get all users (admin only)
    /// </summary>
    [HttpGet("users")]
    [ProducesResponseType(typeof(IEnumerable<UserDTO>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<UserDTO>>> GetAllUsers()
    {
        var users = await _context.Users.ToListAsync();
        
        return Ok(users.Select(u => new UserDTO
        {
            Id = u.Id,
            Email = u.Email,
            IsAdmin = u.IsAdmin
        }));
    }

    /// <summary>
    /// Delete a user (admin only)
    /// </summary>
    [HttpDelete("users/{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var user = await _context.Users.FindAsync(id);
        
        if (user == null)
        {
            return NotFound(new { message = "User not found" });
        }

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Get all tasks from all users (admin only)
    /// </summary>
    [HttpGet("tasks")]
    [ProducesResponseType(typeof(IEnumerable<TaskDTO>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TaskDTO>>> GetAllTasks(
        [FromQuery] string? status = null,
        [FromQuery] string sortBy = "deadline",
        [FromQuery] string order = "asc")
    {
        var query = _context.Tasks.Include(t => t.User).AsQueryable();

        // Filter by status
        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(t => t.Status == status);
        }

        // Sorting
        query = sortBy.ToLower() switch
        {
            "title" => order == "desc" ? query.OrderByDescending(t => t.Title) : query.OrderBy(t => t.Title),
            "deadline" => order == "desc" ? query.OrderByDescending(t => t.Deadline) : query.OrderBy(t => t.Deadline),
            "user" => order == "desc" ? query.OrderByDescending(t => t.User.Email) : query.OrderBy(t => t.User.Email),
            _ => query.OrderBy(t => t.Deadline)
        };

        var tasks = await query.ToListAsync();

        return Ok(tasks.Select(t => new TaskDTO
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            Deadline = t.Deadline,
            Subject = t.Subject,
            Type = t.Type,
            Status = t.Status,
            Comments = t.Comments,
            UserId = t.UserId,
            UserEmail = t.User.Email
        }));
    }

    // ==================== Task Types Management ====================

    /// <summary>
    /// Get all task types
    /// </summary>
    [HttpGet("task-types")]
    [ProducesResponseType(typeof(IEnumerable<TaskTypeDTO>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TaskTypeDTO>>> GetTaskTypes()
    {
        var taskTypes = await _context.TaskTypes.OrderBy(t => t.DisplayName).ToListAsync();
        
        return Ok(taskTypes.Select(t => new TaskTypeDTO
        {
            Id = t.Id,
            Name = t.Name,
            DisplayName = t.DisplayName,
            IsDefault = t.IsDefault
        }));
    }

    /// <summary>
    /// Create a new task type
    /// </summary>
    [HttpPost("task-types")]
    [ProducesResponseType(typeof(TaskTypeDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TaskTypeDTO>> CreateTaskType([FromBody] CreateTaskTypeRequest request)
    {
        // Check if task type already exists
        if (await _context.TaskTypes.AnyAsync(t => t.Name == request.Name))
        {
            return BadRequest(new { message = "Task type with this name already exists" });
        }

        var taskType = new TaskType
        {
            Name = request.Name,
            DisplayName = request.DisplayName,
            IsDefault = false
        };

        _context.TaskTypes.Add(taskType);
        await _context.SaveChangesAsync();

        var dto = new TaskTypeDTO
        {
            Id = taskType.Id,
            Name = taskType.Name,
            DisplayName = taskType.DisplayName,
            IsDefault = taskType.IsDefault
        };

        return CreatedAtAction(nameof(GetTaskTypes), new { id = taskType.Id }, dto);
    }

    /// <summary>
    /// Update a task type
    /// </summary>
    [HttpPut("task-types/{id}")]
    [ProducesResponseType(typeof(TaskTypeDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskTypeDTO>> UpdateTaskType(int id, [FromBody] UpdateTaskTypeRequest request)
    {
        var taskType = await _context.TaskTypes.FindAsync(id);
        
        if (taskType == null)
        {
            return NotFound(new { message = "Task type not found" });
        }

        if (taskType.IsDefault)
        {
            return BadRequest(new { message = "Cannot modify default task types" });
        }

        taskType.DisplayName = request.DisplayName;
        await _context.SaveChangesAsync();

        return Ok(new TaskTypeDTO
        {
            Id = taskType.Id,
            Name = taskType.Name,
            DisplayName = taskType.DisplayName,
            IsDefault = taskType.IsDefault
        });
    }

    /// <summary>
    /// Delete a task type
    /// </summary>
    [HttpDelete("task-types/{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> DeleteTaskType(int id)
    {
        var taskType = await _context.TaskTypes.FindAsync(id);
        
        if (taskType == null)
        {
            return NotFound(new { message = "Task type not found" });
        }

        if (taskType.IsDefault)
        {
            return BadRequest(new { message = "Cannot delete default task types" });
        }

        _context.TaskTypes.Remove(taskType);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
