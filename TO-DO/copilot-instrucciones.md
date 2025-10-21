# Instrucciones de GitHub Copilot para TaskManager API

## Descripción del Proyecto
Estás trabajando en una Web API de gestión de tareas construida con ASP.NET Core siguiendo estrictamente los principios de arquitectura n-capas. El proyecto está diseñado para gestionar tareas con operaciones CRUD y sigue las mejores prácticas de nivel empresarial.

## Requisitos de Arquitectura

### Arquitectura en Capas (Separación Estricta)
- **TaskManager.Domain**: Contiene SOLO entidades de dominio, enums y lógica de dominio. SIN dependencias de otras capas.
- **TaskManager.Application**: Contiene lógica de negocio, servicios, DTOs e interfaces. Depende SOLO de Domain.
- **TaskManager.Infrastructure**: Contiene acceso a datos, repositorios y DbContext. Depende SOLO de Domain.
- **TaskManager.API**: Contiene controladores y configuración. Depende de Application e Infrastructure.

### Responsabilidades de las Capas
- **Domain**: Modelos de dominio puros, reglas de negocio, enums. Sin dependencias externas excepto primitivos de .NET.
- **Application**: Orquestación de lógica de negocio, DTOs para transferencia de datos, interfaces e implementaciones de servicios.
- **Infrastructure**: Contexto de base de datos, implementaciones del patrón Repository, integraciones con servicios externos.
- **API**: Endpoints HTTP, manejo de peticiones/respuestas, configuración de inyección de dependencias, configuración de middleware.

## Estándares de Código

### Convenciones de C#
- Usa **PascalCase** para nombres de clases, métodos y propiedades públicas
- Usa **camelCase** para campos privados con prefijo guion bajo: `_nombreCampo`
- Usa **PascalCase** para parámetros de métodos y variables locales
- Siempre usa modificadores de acceso explícitos (public, private, protected, internal)
- Prefiere `var` solo cuando el tipo sea obvio desde el lado derecho de la asignación

### Convenciones de Nomenclatura
- Las interfaces deben empezar con `I`: `ITaskService`, `ITaskRepository`
- Los DTOs deben tener sufijos descriptivos: `TaskDto`, `CreateTaskDto`, `UpdateTaskDto`
- Los métodos async deben terminar con `Async`: `GetByIdAsync`, `CreateAsync`
- Usa nombres significativos que describan el propósito: `GetTasksByStatus` no `GetTasks2`

### Organización del Código
- Una clase por archivo
- El nombre del archivo debe coincidir con el nombre de la clase
- Organiza los using: primero namespaces de System, luego de terceros, luego del proyecto
- Usa namespaces que reflejen la estructura de carpetas
- Mantén las clases enfocadas en una única responsabilidad

## Requisitos Técnicos

### Async/Await
- **SIEMPRE** usa async/await para operaciones de I/O (base de datos, sistema de archivos, red)
- Retorna `Task<T>` para métodos que retornan un valor
- Retorna `Task` para métodos que no retornan un valor
- Usa la palabra clave `async` en la firma del método
- Nunca uses `.Result` o `.Wait()` - siempre usa `await`

### Entity Framework Core
- Usa base de datos **InMemory** para este proyecto (no requiere SQL Server)
- Siempre usa propiedades `DbSet<T>` en DbContext para las entidades
- Configura relaciones de entidades en el método `OnModelCreating`
- Usa API fluida para configuraciones complejas
- Siempre usa `ToListAsync()`, `FirstOrDefaultAsync()`, `FindAsync()`, etc.

### Inyección de Dependencias
- La **inyección por constructor** es obligatoria - nunca uses inyección por propiedades o métodos
- Registra servicios en `Program.cs` con el tiempo de vida apropiado:
  - `AddScoped` para servicios y repositorios (por petición HTTP)
  - `AddSingleton` para servicios sin estado compartidos en toda la aplicación
  - `AddTransient` para servicios ligeros sin estado
- Siempre inyecta interfaces, nunca implementaciones concretas
- Usa métodos de extensión de `IServiceCollection` para mantener Program.cs limpio

### Patrón Repository
- Crea interfaz genérica `IRepository<T>` con operaciones CRUD comunes
- Implementa clase base `Repository<T>` para operaciones genéricas
- Crea repositorios específicos cuando sea necesario: `ITaskRepository`, `TaskRepository`
- Todos los métodos de repositorio deben ser async
- El repositorio NO debe contener lógica de negocio - solo acceso a datos

### Patrón Service Layer (Capa de Servicios)
- Los servicios contienen lógica de negocio y orquestación
- Los servicios deben usar repositorios mediante inyección de dependencias
- Los servicios deben trabajar con DTOs, no con entidades directamente
- Usa AutoMapper para mapeo de entidad a DTO
- Valida reglas de negocio en servicios antes de llamar a repositorios
- Retorna DTOs desde métodos de servicio, nunca entidades

### DTOs (Objetos de Transferencia de Datos)
- Crea DTOs separados para diferentes operaciones:
  - `TaskDto` para respuestas (incluye todos los campos incluyendo Id)
  - `CreateTaskDto` para creación (sin Id, sin CreatedAt)
  - `UpdateTaskDto` para actualizaciones (puede incluir Id)
- Agrega atributos de validación: `[Required]`, `[MaxLength]`, `[Range]`
- Los DTOs deben estar en la capa Application
- Nunca expongas entidades de dominio directamente a través de endpoints de API

### AutoMapper
- Crea una clase `MappingProfile` que herede de `Profile`
- Define todos los mapeos en el constructor: `CreateMap<Origen, Destino>()`
- Registra AutoMapper en `Program.cs`: `builder.Services.AddAutoMapper(typeof(Program).Assembly)`
- Inyecta `IMapper` en servicios para mapeo
- Usa `_mapper.Map<TDestino>(origen)` para conversiones

### Controladores
- Hereda de `ControllerBase` (no Controller)
- Usa el atributo `[ApiController]` en la clase
- Usa `[Route("api/[controller]")]` para enrutamiento
- Usa atributos específicos de métodos HTTP: `[HttpGet]`, `[HttpPost]`, `[HttpPut]`, `[HttpDelete]`
- Retorna códigos de estado apropiados:
  - `Ok(data)` para 200
  - `CreatedAtAction(actionName, routeValues, value)` para 201
  - `NoContent()` para 204
  - `NotFound()` para 404
  - `BadRequest(error)` para 400
- Usa `async Task<ActionResult<T>>` para tipos de retorno
- Mantén los controladores delgados - delega a servicios

### Manejo de Errores
- Usa bloques try-catch en servicios para errores de lógica de negocio
- Retorna códigos de estado HTTP apropiados desde controladores
- Considera crear tipos de excepción personalizados para errores de dominio
- Registra errores apropiadamente
- No expongas detalles de implementación interna en mensajes de error

## Reglas Específicas del Proyecto

### Entidad Task
- Debe incluir: Id, Title, Description, Status (enum), Priority (enum), DueDate, CreatedAt
- Title es requerido y máximo 200 caracteres
- CreatedAt debe ser auto-generado en el repositorio/servicio
- Valores de Status: Pending = 0, InProgress = 1, Completed = 2
- Valores de Priority: Low = 0, Medium = 1, High = 2

### Enums
- Define enums en la capa Domain
- Usa valores enteros de respaldo comenzando desde 0
- Usa nombres descriptivos para valores de enum
- Ejemplo: `public enum TaskStatus { Pending = 0, InProgress = 1, Completed = 2 }`

### Endpoints Requeridos
1. GET /api/tasks - Obtener todas las tareas
2. GET /api/tasks/{id} - Obtener tarea por ID
3. POST /api/tasks - Crear nueva tarea
4. PUT /api/tasks/{id} - Actualizar tarea existente
5. DELETE /api/tasks/{id} - Eliminar tarea
6. (Bonus) GET /api/tasks/status/{status} - Filtrar por estado

## Lineamientos de Generación de Código

### Al generar clases:
1. Comienza con el namespace coincidiendo con la estructura de carpetas
2. Agrega todos los using statements necesarios
3. Agrega comentarios de documentación XML para clases y métodos públicos
4. Implementa interfaces explícitamente
5. Usa inyección por constructor para dependencias
6. Sigue el principio de responsabilidad única

### Al generar métodos:
1. Siempre haz métodos de I/O async
2. Agrega validación de parámetros al inicio
3. Usa nombres de variables significativos
4. Agrega comentarios solo para lógica compleja
5. Mantén métodos enfocados y pequeños (< 20 líneas cuando sea posible)
6. Retorna temprano en condiciones de error

### Al configurar Program.cs:
1. Agrupa registros de servicios relacionados juntos
2. Agrega comentarios para separar secciones de configuración
3. Registra dependencias en orden: DbContext → Repositorios → Servicios
4. Configura middleware en orden correcto: Manejo de excepciones → HTTPS → Auth → Controllers
5. Habilita Swagger solo en entorno de desarrollo

## Pruebas y Validación

### Antes de considerar el código completo:
- Asegúrate de que todos los proyectos compilen sin errores: `dotnet build`
- Verifica que todas las dependencias de capas sean correctas (sin referencias circulares)
- Revisa que async/await se use consistentemente
- Valida que los DTOs se usen en respuestas de API, no entidades
- Confirma que la inyección de dependencias esté configurada correctamente
- Prueba que las operaciones CRUD funcionen a través de Swagger UI

## Errores Comunes a Evitar

❌ **NO HACER:**
- Mezclar responsabilidades entre capas
- Usar `async void` (excepto para manejadores de eventos)
- Exponer entidades de dominio directamente a través de APIs
- Usar `.Result` o `.Wait()` en operaciones async
- Olvidar registrar servicios en Program.cs
- Usar strings o números mágicos (usa constantes o enums)
- Crear clases Dios con demasiadas responsabilidades
- Olvidar agregar atributos `[HttpGet]`, `[HttpPost]` en acciones de controlador
- Retornar entidades desde servicios (siempre usa DTOs)

✅ **HACER:**
- Respetar límites de capas estrictamente
- Usar async/await para todas las operaciones de I/O
- Mapear entidades a DTOs usando AutoMapper
- Inyectar dependencias a través de constructores
- Usar nombres significativos para todo
- Mantener métodos pequeños y enfocados
- Agregar atributos de validación a DTOs
- Retornar códigos de estado HTTP apropiados
- Documentar lógica de negocio compleja

## Consideraciones de Rendimiento

- Usa `IEnumerable<T>` para evaluación diferida cuando sea posible
- Usa `AsNoTracking()` para consultas de solo lectura
- Considera paginación para conjuntos de datos grandes
- Evita problemas de consultas N+1 (usa `Include()` cuando sea necesario)
- Cachea datos accedidos frecuentemente cuando sea apropiado

## Mejores Prácticas de Seguridad

- Nunca expongas información sensible en mensajes de error
- Valida todos los datos de entrada usando data annotations o FluentValidation
- Usa consultas parametrizadas (EF Core maneja esto automáticamente)
- No retornes stack traces en producción
- Sanitiza la entrada del usuario antes de procesarla

## Lista de Verificación de Completitud

Al generar código, asegúrate de:
- [ ] Todos los using statements están presentes y organizados
- [ ] El namespace coincide con la estructura de carpetas
- [ ] Nombres de clases/métodos siguen convenciones
- [ ] Métodos async terminan con "Async"
- [ ] Se usa inyección por constructor para dependencias
- [ ] Los modificadores de acceso apropiados están establecidos
- [ ] Se agregan comentarios XML para APIs públicas
- [ ] El manejo de errores está implementado
- [ ] Los tipos de retorno son correctos (Task<T>, ActionResult<T>)
- [ ] Los códigos de estado HTTP son apropiados

---

**Recuerda**: Calidad sobre velocidad. Escribe código limpio y mantenible que siga los principios SOLID y la arquitectura n-capas estrictamente. Esta es una API profesional que debe estar lista para producción.
