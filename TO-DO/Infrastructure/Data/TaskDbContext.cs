using Microsoft.EntityFrameworkCore;
using TO_DO.Domain.Entities;

namespace TO_DO.Infrastructure.Data;

/// <summary>
/// Contexto de base de datos para la aplicación de tareas
/// </summary>
public class TaskDbContext : DbContext
{
    /// <summary>
    /// Constructor del contexto
    /// </summary>
    /// <param name="Options">Opciones de configuración del contexto</param>
    public TaskDbContext(DbContextOptions<TaskDbContext> Options) : base(Options)
    {
    }
    
    /// <summary>
    /// DbSet de tareas
    /// </summary>
    public DbSet<TaskItem> Tasks { get; set; }
    
    /// <summary>
    /// Configuración del modelo de datos
    /// </summary>
    /// <param name="ModelBuilder">Constructor del modelo</param>
    protected override void OnModelCreating(ModelBuilder ModelBuilder)
    {
        base.OnModelCreating(ModelBuilder);
        
        // Configuración de la entidad TaskItem
        ModelBuilder.Entity<TaskItem>(Entity =>
        {
            Entity.HasKey(T => T.Id);
            
            Entity.Property(T => T.Title)
                .IsRequired()
                .HasMaxLength(200);
            
            Entity.Property(T => T.Description)
                .HasMaxLength(1000);
            
            Entity.Property(T => T.CreatedAt)
                .IsRequired();
            
            Entity.Property(T => T.CompletedAt)
                .IsRequired(false);
        });
    }
}
