using AutoMapper;
using TO_DO.Application.DTOs;
using TO_DO.Application.Interfaces;
using TO_DO.Domain.Entities;

namespace TO_DO.Application.Services;

/// <summary>
/// Implementación del servicio de tareas
/// </summary>
public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly IMapper _mapper;
    
    /// <summary>
    /// Constructor del servicio
    /// </summary>
    /// <param name="TaskRepository">Repositorio de tareas</param>
    /// <param name="Mapper">Mapeador de objetos</param>
    public TaskService(ITaskRepository TaskRepository, IMapper Mapper)
    {
        _taskRepository = TaskRepository;
        _mapper = Mapper;
    }
    
    /// <summary>
    /// Obtiene todas las tareas
    /// </summary>
    /// <returns>Lista de tareas como DTOs</returns>
    public async Task<IEnumerable<TaskDto>> GetAllTasksAsync()
    {
        var Tasks = await _taskRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<TaskDto>>(Tasks);
    }
    
    /// <summary>
    /// Obtiene una tarea por su identificador
    /// </summary>
    /// <param name="Id">Identificador de la tarea</param>
    /// <returns>La tarea como DTO si existe, null en caso contrario</returns>
    public async Task<TaskDto?> GetTaskByIdAsync(int Id)
    {
        var Task = await _taskRepository.GetByIdAsync(Id);
        
        if (Task == null)
        {
            return null;
        }
        
        return _mapper.Map<TaskDto>(Task);
    }
    
    /// <summary>
    /// Crea una nueva tarea
    /// </summary>
    /// <param name="CreateTaskDto">DTO con los datos de la tarea a crear</param>
    /// <returns>La tarea creada como DTO</returns>
    public async Task<TaskDto> CreateTaskAsync(CreateTaskDto CreateTaskDto)
    {
        var TaskItem = _mapper.Map<TaskItem>(CreateTaskDto);
        var CreatedTask = await _taskRepository.CreateAsync(TaskItem);
        
        return _mapper.Map<TaskDto>(CreatedTask);
    }
    
    /// <summary>
    /// Marca una tarea como completada
    /// </summary>
    /// <param name="Id">Identificador de la tarea</param>
    /// <returns>La tarea actualizada como DTO si existe, null en caso contrario</returns>
    public async Task<TaskDto?> CompleteTaskAsync(int Id)
    {
        var Task = await _taskRepository.GetByIdAsync(Id);
        
        if (Task == null)
        {
            return null;
        }
        
        // Marcar como completada
        Task.CompletedAt = DateTime.UtcNow;
        
        var UpdatedTask = await _taskRepository.UpdateAsync(Task);
        
        return _mapper.Map<TaskDto>(UpdatedTask);
    }
    
    /// <summary>
    /// Elimina una tarea
    /// </summary>
    /// <param name="Id">Identificador de la tarea a eliminar</param>
    /// <returns>True si se eliminó correctamente, false en caso contrario</returns>
    public async Task<bool> DeleteTaskAsync(int Id)
    {
        return await _taskRepository.DeleteAsync(Id);
    }
}
