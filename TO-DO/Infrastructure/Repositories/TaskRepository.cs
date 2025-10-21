using Microsoft.EntityFrameworkCore;
using TO_DO.Application.Interfaces;
using TO_DO.Domain.Entities;
using TO_DO.Infrastructure.Data;

namespace TO_DO.Infrastructure.Repositories;

/// <summary>
/// Implementación del repositorio de tareas
/// </summary>
public class TaskRepository : ITaskRepository
{
    private readonly TaskDbContext _context;
    
    /// <summary>
    /// Constructor del repositorio
    /// </summary>
    /// <param name="Context">Contexto de base de datos</param>
    public TaskRepository(TaskDbContext Context)
    {
        _context = Context;
    }
    
    /// <summary>
    /// Obtiene todas las tareas de forma asíncrona
    /// </summary>
    /// <returns>Lista de todas las tareas</returns>
    public async Task<IEnumerable<TaskItem>> GetAllAsync()
    {
        return await _context.Tasks
            .OrderByDescending(T => T.CreatedAt)
            .ToListAsync();
    }
    
    /// <summary>
    /// Obtiene una tarea por su identificador
    /// </summary>
    /// <param name="Id">Identificador de la tarea</param>
    /// <returns>La tarea si existe, null en caso contrario</returns>
    public async Task<TaskItem?> GetByIdAsync(int Id)
    {
        return await _context.Tasks.FindAsync(Id);
    }
    
    /// <summary>
    /// Crea una nueva tarea
    /// </summary>
    /// <param name="Task">Tarea a crear</param>
    /// <returns>La tarea creada con su Id asignado</returns>
    public async Task<TaskItem> CreateAsync(TaskItem Task)
    {
        Task.CreatedAt = DateTime.UtcNow;
        
        await _context.Tasks.AddAsync(Task);
        await _context.SaveChangesAsync();
        
        return Task;
    }
    
    /// <summary>
    /// Actualiza una tarea existente
    /// </summary>
    /// <param name="Task">Tarea con los datos actualizados</param>
    /// <returns>La tarea actualizada</returns>
    public async Task<TaskItem> UpdateAsync(TaskItem Task)
    {
        _context.Tasks.Update(Task);
        await _context.SaveChangesAsync();
        
        return Task;
    }
    
    /// <summary>
    /// Elimina una tarea por su identificador
    /// </summary>
    /// <param name="Id">Identificador de la tarea a eliminar</param>
    /// <returns>True si se eliminó correctamente, false en caso contrario</returns>
    public async Task<bool> DeleteAsync(int Id)
    {
        var Task = await GetByIdAsync(Id);
        
        if (Task == null)
        {
            return false;
        }
        
        _context.Tasks.Remove(Task);
        await _context.SaveChangesAsync();
        
        return true;
    }
}
