using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using todo_project_b.Data;
using todo_project_b.DTOs;

namespace todo_project_b.Controllers;

[ApiController]
[Route("api/task-types")]
public class TaskTypesController : ControllerBase
{
    private readonly AppDbContext _context;

    public TaskTypesController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Get all available task types
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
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
}
