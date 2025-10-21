namespace TO_DO.Application.DTOs;

/// <summary>
/// DTO para representar una tarea en las respuestas
/// </summary>
public class TaskDto
{
    /// <summary>
    /// Identificador único de la tarea
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Título de la tarea
    /// </summary>
    public string Title { get; set; } = string.Empty;
    
    /// <summary>
    /// Descripción de la tarea
    /// </summary>
    public string? Description { get; set; }
    
    /// <summary>
    /// Fecha de creación
    /// </summary>
    public DateTime CreatedAt { get; set; }
    
    /// <summary>
    /// Fecha de completación (si aplica)
    /// </summary>
    public DateTime? CompletedAt { get; set; }
}
