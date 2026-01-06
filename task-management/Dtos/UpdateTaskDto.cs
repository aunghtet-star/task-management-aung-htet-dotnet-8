using System.ComponentModel.DataAnnotations;
using task_management.Models;

namespace task_management.Dtos;

public class UpdateTaskDto
{
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Title must be between 1 and 200 characters")]
    public string? Title { get; set; }
    
    [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
    public string? Description { get; set; }
    
    public TaskPriority? Priority { get; set; }
    
    public TaskItemStatus? Status { get; set; }
    
    public DateTime? DueDate { get; set; }
}

