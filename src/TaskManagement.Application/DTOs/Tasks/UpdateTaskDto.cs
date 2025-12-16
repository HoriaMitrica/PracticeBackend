using System.ComponentModel.DataAnnotations;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Application.DTOs.Tasks;

public class UpdateTaskDto
{
    [MaxLength(200)]
    public string? Title { get; set; }

    [MaxLength(4000)]
    public string? Description { get; set; }

    public TaskStatus? Status { get; set; }

    public TaskPriority? Priority { get; set; }

    public Guid? AssigneeId { get; set; }

    public DateTime? DueDate { get; set; }

    [Range(0, 1000)]
    public int? ActualHours { get; set; }
}
