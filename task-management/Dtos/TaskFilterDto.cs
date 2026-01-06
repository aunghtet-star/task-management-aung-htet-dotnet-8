using task_management.Models;

namespace task_management.Dtos;

public class TaskFilterDto
{
    public TaskItemStatus? Status { get; set; }
    public TaskPriority? Priority { get; set; }
    public string? Search { get; set; }
    public DateTime? DueDateFrom { get; set; }
    public DateTime? DueDateTo { get; set; }
    public string? SortBy { get; set; }
    public bool SortDescending { get; set; } = false;
}

