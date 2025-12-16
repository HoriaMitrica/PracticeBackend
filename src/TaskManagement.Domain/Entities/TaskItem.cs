using TaskManagement.Domain.Common;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Domain.Entities;

/// <summary>
/// TaskItem entity (named TaskItem to avoid conflict with System.Threading.Tasks.Task)
/// </summary>
public class TaskItem : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskStatus Status { get; set; } = TaskStatus.Todo;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    
    public Guid ProjectId { get; set; }
    public Guid CreatorId { get; set; }
    public Guid? AssigneeId { get; set; }
    
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int EstimatedHours { get; set; }
    public int? ActualHours { get; set; }

    // Navigation properties
    public Project Project { get; set; } = null!;
    public User Creator { get; set; } = null!;
    public User? Assignee { get; set; }
    public ICollection<TaskComment> Comments { get; set; } = new List<TaskComment>();
}
