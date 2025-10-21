namespace TO_DO.Domain.Enums;

/// <summary>
/// Estados posibles de una tarea
/// </summary>
public enum TaskStatus
{
    /// <summary>
    /// Tarea pendiente de iniciar
    /// </summary>
    Pending = 0,
    
    /// <summary>
    /// Tarea en progreso
    /// </summary>
    InProgress = 1,
    
    /// <summary>
    /// Tarea completada
    /// </summary>
    Completed = 2
}
