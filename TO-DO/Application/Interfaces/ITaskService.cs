using TO_DO.Application.DTOs;

namespace TO_DO.Application.Interfaces;

/// <summary>
/// Interfaz del servicio para la lógica de negocio de tareas
/// </summary>
public interface ITaskService
{
    /// <summary>
    /// Obtiene todas las tareas
    /// </summary>
    /// <returns>Lista de tareas como DTOs</returns>
    Task<IEnumerable<TaskDto>> GetAllTasksAsync();
    
    /// <summary>
    /// Obtiene una tarea por su identificador
    /// </summary>
    /// <param name="Id">Identificador de la tarea</param>
    /// <returns>La tarea como DTO si existe, null en caso contrario</returns>
    Task<TaskDto?> GetTaskByIdAsync(int Id);
    
    /// <summary>
    /// Crea una nueva tarea
    /// </summary>
    /// <param name="CreateTaskDto">DTO con los datos de la tarea a crear</param>
    /// <returns>La tarea creada como DTO</returns>
    Task<TaskDto> CreateTaskAsync(CreateTaskDto CreateTaskDto);
    
    /// <summary>
    /// Marca una tarea como completada
    /// </summary>
    /// <param name="Id">Identificador de la tarea</param>
    /// <returns>La tarea actualizada como DTO si existe, null en caso contrario</returns>
    Task<TaskDto?> CompleteTaskAsync(int Id);
    
    /// <summary>
    /// Elimina una tarea
    /// </summary>
    /// <param name="Id">Identificador de la tarea a eliminar</param>
    /// <returns>True si se eliminó correctamente, false en caso contrario</returns>
    Task<bool> DeleteTaskAsync(int Id);
}
