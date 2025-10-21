using TO_DO.Domain.Entities;

namespace TO_DO.Application.Interfaces;

/// <summary>
/// Interfaz del repositorio para operaciones de acceso a datos de tareas
/// </summary>
public interface ITaskRepository
{
    /// <summary>
    /// Obtiene todas las tareas de forma asíncrona
    /// </summary>
    /// <returns>Lista de todas las tareas</returns>
    Task<IEnumerable<TaskItem>> GetAllAsync();
    
    /// <summary>
    /// Obtiene una tarea por su identificador
    /// </summary>
    /// <param name="Id">Identificador de la tarea</param>
    /// <returns>La tarea si existe, null en caso contrario</returns>
    Task<TaskItem?> GetByIdAsync(int Id);
    
    /// <summary>
    /// Crea una nueva tarea
    /// </summary>
    /// <param name="Task">Tarea a crear</param>
    /// <returns>La tarea creada con su Id asignado</returns>
    Task<TaskItem> CreateAsync(TaskItem Task);
    
    /// <summary>
    /// Actualiza una tarea existente
    /// </summary>
    /// <param name="Task">Tarea con los datos actualizados</param>
    /// <returns>La tarea actualizada</returns>
    Task<TaskItem> UpdateAsync(TaskItem Task);
    
    /// <summary>
    /// Elimina una tarea por su identificador
    /// </summary>
    /// <param name="Id">Identificador de la tarea a eliminar</param>
    /// <returns>True si se eliminó correctamente, false en caso contrario</returns>
    Task<bool> DeleteAsync(int Id);
}
