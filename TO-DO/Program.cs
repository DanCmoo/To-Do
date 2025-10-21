using Microsoft.EntityFrameworkCore;
using TO_DO.Application.Interfaces;
using TO_DO.Application.Services;
using TO_DO.Infrastructure.Data;
using TO_DO.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ============================================
// Configuración de Servicios
// ============================================

// Configuración de DbContext con base de datos en memoria
builder.Services.AddDbContext<TaskDbContext>(Options =>
    Options.UseInMemoryDatabase("TasksDb"));

// Configuración de AutoMapper
builder.Services.AddAutoMapper(typeof(Program).Assembly);

// Registro de Repositorios (Scoped - por petición HTTP)
builder.Services.AddScoped<ITaskRepository, TaskRepository>();

// Registro de Servicios (Scoped - por petición HTTP)
builder.Services.AddScoped<ITaskService, TaskService>();

// Configuración de CORS (Desactivado - permite todos los orígenes)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Configuración de Controllers
builder.Services.AddControllers();

// Configuración de Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(Options =>
{
    Options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "TaskManager API",
        Version = "v1",
        Description = "API para gestión de tareas con arquitectura en capas"
    });
});

var app = builder.Build();

// ============================================
// Configuración del Pipeline HTTP
// ============================================

// Habilitar Swagger en desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(Options =>
    {
        Options.SwaggerEndpoint("/swagger/v1/swagger.json", "TaskManager API v1");
    });
}

// Middleware de redirección HTTPS
app.UseHttpsRedirection();

// Habilitar CORS (permite todas las solicitudes)
app.UseCors("AllowAll");

// Middleware de autorización (para futuras implementaciones)
app.UseAuthorization();

// Mapeo de controladores
app.MapControllers();

app.Run();
