namespace TO_DO.Domain.Entities;

/// <summary>
/// Entidad que representa una tarea en el sistema
/// </summary>
public class TaskItem
{
    /// <summary>
    /// Identificador único de la tarea
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Título de la tarea (máximo 200 caracteres)
    /// </summary>
    public string Title { get; set; } = string.Empty;
    
    /// <summary>
    /// Descripción detallada de la tarea
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Fecha y hora de creación de la tarea
    /// </summary>
    public DateTime CreatedAt { get; set; }
    
    /// <summary>
    /// Fecha y hora en que se completó la tarea (null si no está completada)
    /// </summary>
    public DateTime? CompletedAt { get; set; }
}
