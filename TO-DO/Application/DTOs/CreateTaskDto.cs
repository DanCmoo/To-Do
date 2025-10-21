using System.ComponentModel.DataAnnotations;

namespace TO_DO.Application.DTOs;

/// <summary>
/// DTO para crear una nueva tarea
/// </summary>
public class CreateTaskDto
{
    /// <summary>
    /// Título de la tarea (requerido, máximo 200 caracteres)
    /// </summary>
    [Required(ErrorMessage = "El título es obligatorio")]
    [MaxLength(200, ErrorMessage = "El título no puede exceder los 200 caracteres")]
    public string Title { get; set; } = string.Empty;
    
    /// <summary>
    /// Descripción de la tarea (opcional)
    /// </summary>
    [MaxLength(1000, ErrorMessage = "La descripción no puede exceder los 1000 caracteres")]
    public string? Description { get; set; }
}
