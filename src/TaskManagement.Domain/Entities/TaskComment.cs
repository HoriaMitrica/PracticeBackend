using TaskManagement.Domain.Common;

namespace TaskManagement.Domain.Entities;

/// <summary>
/// Comment entity for task discussions
/// </summary>
public class TaskComment : BaseEntity
{
    public string Content { get; set; } = string.Empty;
    public Guid TaskId { get; set; }
    public Guid UserId { get; set; }
    public bool IsEdited { get; set; }

    // Navigation properties
    public TaskItem Task { get; set; } = null!;
    public User User { get; set; } = null!;
}
