using Microsoft.AspNetCore.Mvc;
using task_management.Dtos;
using task_management.Exceptions;
using task_management.Services;

namespace task_management.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    /// <summary>
    /// Retrieve all tasks with optional filtering
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<TaskResponseDto>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllTasks([FromQuery] TaskFilterDto filter)
    {
        var tasks = await _taskService.GetAllTasksAsync(filter);
        var taskDtos = tasks.Select(TaskResponseDto.FromEntity);
        
        return Ok(ApiResponse<IEnumerable<TaskResponseDto>>.SuccessResponse(taskDtos));
    }

    /// <summary>
    /// Retrieve a specific task by ID
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<TaskResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTaskById(int id)
    {
        var task = await _taskService.GetTaskByIdAsync(id);
        
        if (task == null)
        {
            throw new NotFoundException($"Task with ID '{id}' was not found");
        }

        return Ok(ApiResponse<TaskResponseDto>.SuccessResponse(TaskResponseDto.FromEntity(task)));
    }

    /// <summary>
    /// Create a new task
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<TaskResponseDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateTask([FromBody] CreateTaskDto createDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            
            return BadRequest(ApiResponse.ErrorResponse("Validation failed", errors));
        }

        var task = await _taskService.CreateTaskAsync(createDto);
        var response = ApiResponse<TaskResponseDto>.SuccessResponse(
            TaskResponseDto.FromEntity(task), 
            "Task created successfully");

        return CreatedAtAction(
            nameof(GetTaskById), 
            new { id = task.Id }, 
            response);
    }

    /// <summary>
    /// Update an existing task
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<TaskResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateTask(int id, [FromBody] UpdateTaskDto updateDto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            
            return BadRequest(ApiResponse.ErrorResponse("Validation failed", errors));
        }

        var task = await _taskService.UpdateTaskAsync(id, updateDto);
        
        if (task == null)
        {
            throw new NotFoundException($"Task with ID '{id}' was not found");
        }

        return Ok(ApiResponse<TaskResponseDto>.SuccessResponse(
            TaskResponseDto.FromEntity(task), 
            "Task updated successfully"));
    }

    /// <summary>
    /// Delete a task
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var deleted = await _taskService.DeleteTaskAsync(id);
        
        if (!deleted)
        {
            throw new NotFoundException($"Task with ID '{id}' was not found");
        }

        return Ok(ApiResponse.SuccessResponse("Task deleted successfully"));
    }
}
