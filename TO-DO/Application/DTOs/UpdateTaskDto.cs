using System.ComponentModel.DataAnnotations;

namespace TO_DO.Application.DTOs;

/// <summary>
/// DTO para actualizar una tarea existente
/// </summary>
public class UpdateTaskDto
{
    /// <summary>
    /// Título actualizado de la tarea (requerido, máximo 200 caracteres)
    /// </summary>
    [Required(ErrorMessage = "El título es obligatorio")]
    [MaxLength(200, ErrorMessage = "El título no puede exceder los 200 caracteres")]
    public string Title { get; set; } = string.Empty;
    
    /// <summary>
    /// Descripción actualizada de la tarea (opcional)
    /// </summary>
    [MaxLength(1000, ErrorMessage = "La descripción no puede exceder los 1000 caracteres")]
    public string? Description { get; set; }
}
