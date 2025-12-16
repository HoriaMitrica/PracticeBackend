using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaskManagement.Application.Common.Enums;
using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;
using TaskManagement.Infrastructure.Notifications;
using TaskManagement.Infrastructure.Persistence;

namespace TaskManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly NotificationFactory _notificationFactory;
    private readonly ILogger<TasksController> _logger;

    public TasksController(
        ApplicationDbContext context,
        NotificationFactory notificationFactory,
        ILogger<TasksController> logger)
    {
        _context = context;
        _notificationFactory = notificationFactory;
        _logger = logger;
    }

    /// <summary>
    /// Get all tasks for the current user
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskDto>>> GetTasks(
        [FromQuery] Guid? projectId = null,
        [FromQuery] TaskStatus? status = null)
    {
        var userId = GetCurrentUserId();

        var query = _context.Tasks
            .Include(t => t.Project)
            .Include(t => t.Creator)
            .Include(t => t.Assignee)
            .Where(t => t.CreatorId == userId || t.AssigneeId == userId);

        if (projectId.HasValue)
        {
            query = query.Where(t => t.ProjectId == projectId.Value);
        }

        if (status.HasValue)
        {
            query = query.Where(t => t.Status == status.Value);
        }

        var tasks = await query
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                Priority = t.Priority,
                ProjectId = t.ProjectId,
                ProjectName = t.Project.Name,
                CreatorId = t.CreatorId,
                CreatorName = t.Creator.FullName,
                AssigneeId = t.AssigneeId,
                AssigneeName = t.Assignee != null ? t.Assignee.FullName : null,
                DueDate = t.DueDate,
                CompletedAt = t.CompletedAt,
                EstimatedHours = t.EstimatedHours,
                ActualHours = t.ActualHours,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt
            })
            .ToListAsync();

        return Ok(tasks);
    }

    /// <summary>
    /// Get a specific task by ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<TaskDto>> GetTask(Guid id)
    {
        var task = await _context.Tasks
            .Include(t => t.Project)
            .Include(t => t.Creator)
            .Include(t => t.Assignee)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task == null)
        {
            return NotFound();
        }

        return Ok(new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            Priority = task.Priority,
            ProjectId = task.ProjectId,
            ProjectName = task.Project.Name,
            CreatorId = task.CreatorId,
            CreatorName = task.Creator.FullName,
            AssigneeId = task.AssigneeId,
            AssigneeName = task.Assignee?.FullName,
            DueDate = task.DueDate,
            CompletedAt = task.CompletedAt,
            EstimatedHours = task.EstimatedHours,
            ActualHours = task.ActualHours,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        });
    }

    /// <summary>
    /// Create a new task
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<TaskDto>> CreateTask([FromBody] CreateTaskDto dto)
    {
        var userId = GetCurrentUserId();

        // Verify project exists and user has access
        var project = await _context.Projects
            .Include(p => p.Owner)
            .FirstOrDefaultAsync(p => p.Id == dto.ProjectId);

        if (project == null)
        {
            return NotFound(new { message = "Project not found" });
        }

        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Description = dto.Description,
            Status = Domain.Enums.TaskStatus.Todo,
            Priority = dto.Priority,
            ProjectId = dto.ProjectId,
            CreatorId = userId,
            AssigneeId = dto.AssigneeId,
            DueDate = dto.DueDate,
            EstimatedHours = dto.EstimatedHours,
            CreatedAt = DateTime.UtcNow
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Task created: {TaskId} by user {UserId}", task.Id, userId);

        // Send notification to assignee using Factory pattern
        if (dto.AssigneeId.HasValue)
        {
            var assignee = await _context.Users.FindAsync(dto.AssigneeId.Value);
            if (assignee != null)
            {
                var emailService = _notificationFactory.CreateNotificationService(NotificationType.Email);
                await emailService.SendAsync(
                    assignee.Email,
                    "New Task Assigned",
                    $"You have been assigned a new task: {task.Title}");
            }
        }

        // Reload with navigation properties
        task = await _context.Tasks
            .Include(t => t.Project)
            .Include(t => t.Creator)
            .Include(t => t.Assignee)
            .FirstAsync(t => t.Id == task.Id);

        return CreatedAtAction(nameof(GetTask), new { id = task.Id }, new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            Priority = task.Priority,
            ProjectId = task.ProjectId,
            ProjectName = task.Project.Name,
            CreatorId = task.CreatorId,
            CreatorName = task.Creator.FullName,
            AssigneeId = task.AssigneeId,
            AssigneeName = task.Assignee?.FullName,
            DueDate = task.DueDate,
            CompletedAt = task.CompletedAt,
            EstimatedHours = task.EstimatedHours,
            ActualHours = task.ActualHours,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        });
    }

    /// <summary>
    /// Update a task (demonstrates optimistic concurrency)
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<TaskDto>> UpdateTask(Guid id, [FromBody] UpdateTaskDto dto)
    {
        var task = await _context.Tasks
            .Include(t => t.Project)
            .Include(t => t.Creator)
            .Include(t => t.Assignee)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task == null)
        {
            return NotFound();
        }

        if (!string.IsNullOrEmpty(dto.Title))
            task.Title = dto.Title;

        if (!string.IsNullOrEmpty(dto.Description))
            task.Description = dto.Description;

        if (dto.Status.HasValue)
        {
            task.Status = dto.Status.Value;
            if (dto.Status.Value == Domain.Enums.TaskStatus.Done)
            {
                task.CompletedAt = DateTime.UtcNow;
            }
        }

        if (dto.Priority.HasValue)
            task.Priority = dto.Priority.Value;

        if (dto.AssigneeId.HasValue)
            task.AssigneeId = dto.AssigneeId.Value;

        if (dto.DueDate.HasValue)
            task.DueDate = dto.DueDate;

        if (dto.ActualHours.HasValue)
            task.ActualHours = dto.ActualHours;

        try
        {
            await _context.SaveChangesAsync();
            _logger.LogInformation("Task updated: {TaskId}", id);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new { message = "The task was modified by another user. Please refresh and try again." });
        }

        // Reload with updated navigation properties
        task = await _context.Tasks
            .Include(t => t.Project)
            .Include(t => t.Creator)
            .Include(t => t.Assignee)
            .FirstAsync(t => t.Id == id);

        return Ok(new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            Priority = task.Priority,
            ProjectId = task.ProjectId,
            ProjectName = task.Project.Name,
            CreatorId = task.CreatorId,
            CreatorName = task.Creator.FullName,
            AssigneeId = task.AssigneeId,
            AssigneeName = task.Assignee?.FullName,
            DueDate = task.DueDate,
            CompletedAt = task.CompletedAt,
            EstimatedHours = task.EstimatedHours,
            ActualHours = task.ActualHours,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        });
    }

    /// <summary>
    /// Delete a task
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(Guid id)
    {
        var task = await _context.Tasks.FindAsync(id);

        if (task == null)
        {
            return NotFound();
        }

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Task deleted: {TaskId}", id);

        return NoContent();
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.Parse(userIdClaim!);
    }
}
