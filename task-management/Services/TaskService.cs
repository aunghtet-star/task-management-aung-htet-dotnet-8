using System.Collections.Concurrent;
using task_management.Dtos;
using task_management.Models;

namespace task_management.Services;

public class TaskService : ITaskService
{
    private readonly ConcurrentDictionary<int, TaskItem> _tasks = new();
    private int _nextId = 1;
    private readonly object _idLock = new();

    public TaskService()
    {
        // Initialize with 5 sample tasks
        InitializeSampleTasks();
    }

    private void InitializeSampleTasks()
    {
        var sampleTasks = new[]
        {
            new TaskItem
            {
                Id = GetNextId(),
                Title = "Complete project documentation",
                Description = "Write comprehensive documentation for the Task Management API",
                Priority = TaskPriority.High,
                Status = TaskItemStatus.InProgress,
                DueDate = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                UpdatedAt = DateTime.UtcNow.AddDays(-1)
            },
            new TaskItem
            {
                Id = GetNextId(),
                Title = "Review pull requests",
                Description = "Review and merge pending pull requests from the team",
                Priority = TaskPriority.Medium,
                Status = TaskItemStatus.Pending,
                DueDate = DateTime.UtcNow.AddDays(3),
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                UpdatedAt = DateTime.UtcNow.AddDays(-1)
            },
            new TaskItem
            {
                Id = GetNextId(),
                Title = "Fix login bug",
                Description = "Users are unable to login with special characters in password",
                Priority = TaskPriority.High,
                Status = TaskItemStatus.Completed,
                DueDate = DateTime.UtcNow.AddDays(-1),
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                UpdatedAt = DateTime.UtcNow
            },
            new TaskItem
            {
                Id = GetNextId(),
                Title = "Update dependencies",
                Description = "Update all NuGet packages to their latest versions",
                Priority = TaskPriority.Low,
                Status = TaskItemStatus.Pending,
                DueDate = DateTime.UtcNow.AddDays(14),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new TaskItem
            {
                Id = GetNextId(),
                Title = "Write unit tests",
                Description = "Add unit tests for the TaskService class",
                Priority = TaskPriority.Medium,
                Status = TaskItemStatus.InProgress,
                DueDate = DateTime.UtcNow.AddDays(5),
                CreatedAt = DateTime.UtcNow.AddDays(-3),
                UpdatedAt = DateTime.UtcNow.AddHours(-6)
            }
        };

        foreach (var task in sampleTasks)
        {
            _tasks[task.Id] = task;
        }
    }

    private int GetNextId()
    {
        lock (_idLock)
        {
            return _nextId++;
        }
    }

    public Task<IEnumerable<TaskItem>> GetAllTasksAsync(TaskFilterDto? filter = null)
    {
        var query = _tasks.Values.AsEnumerable();

        if (filter != null)
        {
            // Filter by status
            if (filter.Status.HasValue)
            {
                query = query.Where(t => t.Status == filter.Status.Value);
            }

            // Filter by priority
            if (filter.Priority.HasValue)
            {
                query = query.Where(t => t.Priority == filter.Priority.Value);
            }

            // Search in title and description
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var searchTerm = filter.Search.ToLowerInvariant();
                query = query.Where(t =>
                    t.Title.ToLowerInvariant().Contains(searchTerm) ||
                    (t.Description != null && t.Description.ToLowerInvariant().Contains(searchTerm)));
            }

            // Filter by due date range
            if (filter.DueDateFrom.HasValue)
            {
                query = query.Where(t => t.DueDate >= filter.DueDateFrom.Value);
            }

            if (filter.DueDateTo.HasValue)
            {
                query = query.Where(t => t.DueDate <= filter.DueDateTo.Value);
            }

            // Sorting
            query = filter.SortBy?.ToLowerInvariant() switch
            {
                "title" => filter.SortDescending 
                    ? query.OrderByDescending(t => t.Title) 
                    : query.OrderBy(t => t.Title),
                "priority" => filter.SortDescending 
                    ? query.OrderByDescending(t => t.Priority) 
                    : query.OrderBy(t => t.Priority),
                "status" => filter.SortDescending 
                    ? query.OrderByDescending(t => t.Status) 
                    : query.OrderBy(t => t.Status),
                "duedate" => filter.SortDescending 
                    ? query.OrderByDescending(t => t.DueDate) 
                    : query.OrderBy(t => t.DueDate),
                "createdat" => filter.SortDescending 
                    ? query.OrderByDescending(t => t.CreatedAt) 
                    : query.OrderBy(t => t.CreatedAt),
                "updatedat" => filter.SortDescending 
                    ? query.OrderByDescending(t => t.UpdatedAt) 
                    : query.OrderBy(t => t.UpdatedAt),
                _ => query.OrderByDescending(t => t.CreatedAt)
            };
        }
        else
        {
            query = query.OrderByDescending(t => t.CreatedAt);
        }

        return Task.FromResult(query);
    }

    public Task<TaskItem?> GetTaskByIdAsync(int id)
    {
        _tasks.TryGetValue(id, out var task);
        return Task.FromResult(task);
    }

    public Task<TaskItem> CreateTaskAsync(CreateTaskDto createDto)
    {
        var task = new TaskItem
        {
            Id = GetNextId(),
            Title = createDto.Title,
            Description = createDto.Description,
            Priority = createDto.Priority,
            Status = TaskItemStatus.Pending,
            DueDate = createDto.DueDate,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _tasks[task.Id] = task;
        return Task.FromResult(task);
    }

    public Task<TaskItem?> UpdateTaskAsync(int id, UpdateTaskDto updateDto)
    {
        if (!_tasks.TryGetValue(id, out var existingTask))
        {
            return Task.FromResult<TaskItem?>(null);
        }

        // Update only provided fields
        if (!string.IsNullOrWhiteSpace(updateDto.Title))
        {
            existingTask.Title = updateDto.Title;
        }

        if (updateDto.Description != null)
        {
            existingTask.Description = updateDto.Description;
        }

        if (updateDto.Priority.HasValue)
        {
            existingTask.Priority = updateDto.Priority.Value;
        }

        if (updateDto.Status.HasValue)
        {
            existingTask.Status = updateDto.Status.Value;
        }

        if (updateDto.DueDate.HasValue)
        {
            existingTask.DueDate = updateDto.DueDate.Value;
        }

        existingTask.UpdatedAt = DateTime.UtcNow;

        return Task.FromResult<TaskItem?>(existingTask);
    }

    public Task<bool> DeleteTaskAsync(int id)
    {
        return Task.FromResult(_tasks.TryRemove(id, out _));
    }
}

