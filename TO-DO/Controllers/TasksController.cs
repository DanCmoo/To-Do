using Microsoft.AspNetCore.Mvc;
using TO_DO.Application.DTOs;
using TO_DO.Application.Interfaces;

namespace TO_DO.Controllers;

/// <summary>
/// Controlador para gestión de tareas
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    
    /// <summary>
    /// Constructor del controlador
    /// </summary>
    /// <param name="TaskService">Servicio de tareas</param>
    public TasksController(ITaskService TaskService)
    {
        _taskService = TaskService;
    }
    
    /// <summary>
    /// Obtiene todas las tareas
    /// </summary>
    /// <returns>Lista de todas las tareas</returns>
    /// <response code="200">Retorna la lista de tareas</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<TaskDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TaskDto>>> GetAllTasks()
    {
        var Tasks = await _taskService.GetAllTasksAsync();
        return Ok(Tasks);
    }
    
    /// <summary>
    /// Obtiene una tarea por su ID
    /// </summary>
    /// <param name="id">Identificador de la tarea</param>
    /// <returns>La tarea solicitada</returns>
    /// <response code="200">Retorna la tarea encontrada</response>
    /// <response code="404">Si la tarea no existe</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskDto>> GetTaskById(int id)
    {
        var Task = await _taskService.GetTaskByIdAsync(id);
        
        if (Task == null)
        {
            return NotFound(new { Message = $"Tarea con ID {id} no encontrada" });
        }
        
        return Ok(Task);
    }
    
    /// <summary>
    /// Crea una nueva tarea
    /// </summary>
    /// <param name="CreateTaskDto">Datos de la tarea a crear</param>
    /// <returns>La tarea creada</returns>
    /// <response code="201">Retorna la tarea recién creada</response>
    /// <response code="400">Si los datos son inválidos</response>
    [HttpPost]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TaskDto>> CreateTask([FromBody] CreateTaskDto CreateTaskDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        
        var CreatedTask = await _taskService.CreateTaskAsync(CreateTaskDto);
        
        return CreatedAtAction(
            nameof(GetTaskById),
            new { id = CreatedTask.Id },
            CreatedTask
        );
    }
    
    /// <summary>
    /// Marca una tarea como completada
    /// </summary>
    /// <param name="id">Identificador de la tarea</param>
    /// <returns>La tarea actualizada</returns>
    /// <response code="200">Retorna la tarea marcada como completada</response>
    /// <response code="404">Si la tarea no existe</response>
    [HttpPut("{id}/complete")]
    [ProducesResponseType(typeof(TaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskDto>> CompleteTask(int id)
    {
        var CompletedTask = await _taskService.CompleteTaskAsync(id);
        
        if (CompletedTask == null)
        {
            return NotFound(new { Message = $"Tarea con ID {id} no encontrada" });
        }
        
        return Ok(CompletedTask);
    }
    
    /// <summary>
    /// Elimina una tarea
    /// </summary>
    /// <param name="id">Identificador de la tarea a eliminar</param>
    /// <returns>Sin contenido</returns>
    /// <response code="204">Tarea eliminada exitosamente</response>
    /// <response code="404">Si la tarea no existe</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var Result = await _taskService.DeleteTaskAsync(id);
        
        if (!Result)
        {
            return NotFound(new { Message = $"Tarea con ID {id} no encontrada" });
        }
        
        return NoContent();
    }
}
