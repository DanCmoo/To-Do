# 📝 TaskManager API - Documentación para Frontend

API RESTful de gestión de tareas construida con ASP.NET Core 8.0 siguiendo arquitectura en n-capas (Domain, Application, Infrastructure, API).

---

## 📋 Tabla de Contenidos

- [Información General](#información-general)
- [Tecnologías](#tecnologías)
- [Inicio Rápido](#inicio-rápido)
- [Arquitectura](#arquitectura)
- [Endpoints de la API](#endpoints-de-la-api)
- [Modelo de Datos](#modelo-de-datos)
- [Ejemplos de Uso](#ejemplos-de-uso)
- [Manejo de Errores](#manejo-de-errores)
- [Guía para Frontend](#guía-para-frontend)

---

## 🌐 Información General

**Base URL:** `http://localhost:5286/api`  
**Formato:** JSON  
**Content-Type:** `application/json`  
**Base de Datos:** In-Memory (Entity Framework Core)

### Estado de las Tareas

Las tareas NO tienen un campo de estado explícito. El estado se determina por el campo `completedAt`:

- **Pendiente:** `completedAt === null`
- **Completada:** `completedAt !== null` (contiene timestamp)

---

## 🛠️ Tecnologías

### Backend
- .NET 8.0
- ASP.NET Core Web API
- Entity Framework Core InMemory
- AutoMapper
- Swagger/OpenAPI

### Arquitectura
- **Domain:** Entidades y enums de dominio
- **Application:** DTOs, interfaces, servicios, mapeos
- **Infrastructure:** DbContext, repositorios
- **API:** Controladores, configuración

---

## 🚀 Inicio Rápido

### Prerrequisitos
- .NET 8.0 SDK

### Ejecutar la API

```bash
cd TO-DO
dotnet restore
dotnet build
dotnet run
```

La API estará disponible en: `http://localhost:5286`  
Swagger UI: `http://localhost:5286/swagger`

---

## 🏗️ Arquitectura

```
TO-DO/
├── Domain/
│   ├── Entities/
│   │   └── TaskItem.cs          # Entidad principal
│   └── Enums/
│       └── TaskStatus.cs        # Enum (no usado actualmente)
│
├── Application/
│   ├── DTOs/
│   │   ├── TaskDto.cs           # DTO de respuesta
│   │   ├── CreateTaskDto.cs     # DTO para crear
│   │   └── UpdateTaskDto.cs     # DTO para actualizar
│   ├── Interfaces/
│   │   ├── ITaskRepository.cs   # Contrato del repositorio
│   │   └── ITaskService.cs      # Contrato del servicio
│   ├── Services/
│   │   └── TaskService.cs       # Lógica de negocio
│   └── Mappings/
│       └── MappingProfile.cs    # Configuración AutoMapper
│
├── Infrastructure/
│   ├── Data/
│   │   └── TaskDbContext.cs     # Contexto de BD
│   └── Repositories/
│       └── TaskRepository.cs    # Acceso a datos
│
└── Controllers/
    └── TasksController.cs       # Endpoints REST
```

---

## 📡 Endpoints de la API

### 1. **GET** `/api/tasks` - Obtener Todas las Tareas

Retorna la lista completa de tareas ordenadas por fecha de creación (descendente).

**Request:**
```http
GET /api/tasks HTTP/1.1
Host: localhost:5286
Accept: application/json
```

**Response 200 OK:**
```json
[
  {
    "id": 1,
    "title": "Comprar leche",
    "description": "Ir al supermercado antes de las 6pm",
    "createdAt": "2025-10-21T10:30:00Z",
    "completedAt": null
  },
  {
    "id": 2,
    "title": "Terminar reporte",
    "description": "Completar el reporte mensual",
    "createdAt": "2025-10-21T09:15:00Z",
    "completedAt": "2025-10-21T14:20:00Z"
  }
]
```

---

### 2. **POST** `/api/tasks` - Crear Nueva Tarea

Crea una nueva tarea. El campo `createdAt` se asigna automáticamente.

**Request:**
```http
POST /api/tasks HTTP/1.1
Host: localhost:5286
Content-Type: application/json

{
  "title": "Comprar leche",
  "description": "Ir al supermercado antes de las 6pm"
}
```

**Validaciones:**
- `title` **(requerido):** máximo 200 caracteres, no puede estar vacío
- `description` **(opcional):** máximo 1000 caracteres

**Response 200 OK:**
```json
{
  "id": 1,
  "title": "Comprar leche",
  "description": "Ir al supermercado antes de las 6pm",
  "createdAt": "2025-10-21T10:30:00.1234567Z",
  "completedAt": null
}
```

**Response 400 Bad Request:**
```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Title": [
      "El título es obligatorio"
    ]
  },
  "traceId": "00-abc123..."
}
```

---

### 3. **PUT** `/api/tasks/{id}/complete` - Marcar Como Completada

Marca una tarea como completada estableciendo `completedAt` con la fecha y hora actual.

**Request:**
```http
PUT /api/tasks/1/complete HTTP/1.1
Host: localhost:5286
Accept: application/json
```

**Parámetros:**
- `id` **(int, requerido):** ID de la tarea

**Response 200 OK:**
```json
{
  "id": 1,
  "title": "Comprar leche",
  "description": "Ir al supermercado antes de las 6pm",
  "createdAt": "2025-10-21T10:30:00Z",
  "completedAt": "2025-10-21T15:45:30.9876543Z"
}
```

**Response 404 Not Found:**
```json
{
  "message": "Tarea con ID 1 no encontrada"
}
```

**Notas:**
- Si la tarea ya está completada, actualiza la fecha de `completedAt`
- No existe endpoint para "descompletar" una tarea

---

### 4. **DELETE** `/api/tasks/{id}` - Eliminar Tarea

Elimina permanentemente una tarea del sistema.

**Request:**
```http
DELETE /api/tasks/1 HTTP/1.1
Host: localhost:5286
```

**Parámetros:**
- `id` **(int, requerido):** ID de la tarea

**Response 204 No Content:**
```
(Sin contenido en el body)
```

**Response 404 Not Found:**
```json
{
  "message": "Tarea con ID 1 no encontrada"
}
```

**Nota:** La eliminación es permanente y no se puede deshacer.

---

## 📊 Modelo de Datos

### TaskDto (Objeto de Respuesta)

```typescript
interface TaskDto {
  id: number;              // ID único (auto-generado)
  title: string;           // Título (máx 200 caracteres)
  description: string | null;  // Descripción opcional (máx 1000 caracteres)
  createdAt: string;       // ISO 8601: "2025-10-21T10:30:00Z"
  completedAt: string | null;  // ISO 8601 o null si está pendiente
}
```

### CreateTaskDto (Para Crear Tareas)

```typescript
interface CreateTaskDto {
  title: string;           // Obligatorio, máx 200 caracteres
  description?: string;    // Opcional, máx 1000 caracteres
}
```

### Entidad de Dominio (TaskItem)

```csharp
public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}
```

---

## 💡 Ejemplos de Uso

### Ejemplo con Fetch API (JavaScript)

```javascript
const API_BASE = 'http://localhost:5286/api';

// 1. Obtener todas las tareas
async function getTasks() {
  const response = await fetch(`${API_BASE}/tasks`);
  const tasks = await response.json();
  return tasks;
}

// 2. Crear nueva tarea
async function createTask(title, description) {
  const response = await fetch(`${API_BASE}/tasks`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ title, description })
  });
  
  if (!response.ok) {
    const error = await response.json();
    throw new Error(error.errors?.Title?.[0] || 'Error creando tarea');
  }
  
  return await response.json();
}

// 3. Completar tarea
async function completeTask(id) {
  const response = await fetch(`${API_BASE}/tasks/${id}/complete`, {
    method: 'PUT'
  });
  
  if (!response.ok) {
    throw new Error('Error completando tarea');
  }
  
  return await response.json();
}

// 4. Eliminar tarea
async function deleteTask(id) {
  const response = await fetch(`${API_BASE}/tasks/${id}`, {
    method: 'DELETE'
  });
  
  if (!response.ok) {
    throw new Error('Error eliminando tarea');
  }
}

// Uso
(async () => {
  // Crear tarea
  const newTask = await createTask('Comprar pan', 'En la panadería');
  console.log('Tarea creada:', newTask);
  
  // Listar tareas
  const tasks = await getTasks();
  console.log('Todas las tareas:', tasks);
  
  // Completar tarea
  const completed = await completeTask(newTask.id);
  console.log('Tarea completada:', completed);
  
  // Eliminar tarea
  await deleteTask(newTask.id);
  console.log('Tarea eliminada');
})();
```

### Ejemplo con Axios (React/Vue)

```typescript
import axios from 'axios';

const api = axios.create({
  baseURL: 'http://localhost:5286/api',
  headers: { 'Content-Type': 'application/json' }
});

// Cliente de API
export const taskApi = {
  // Obtener todas
  async getAll(): Promise<TaskDto[]> {
    const { data } = await api.get('/tasks');
    return data;
  },
  
  // Crear
  async create(task: CreateTaskDto): Promise<TaskDto> {
    const { data } = await api.post('/tasks', task);
    return data;
  },
  
  // Completar
  async complete(id: number): Promise<TaskDto> {
    const { data } = await api.put(`/tasks/${id}/complete`);
    return data;
  },
  
  // Eliminar
  async delete(id: number): Promise<void> {
    await api.delete(`/tasks/${id}`);
  }
};
```

---

## ⚠️ Manejo de Errores

### Códigos de Estado HTTP

| Código | Descripción |
|--------|-------------|
| 200 | Operación exitosa |
| 204 | Eliminación exitosa (sin contenido) |
| 400 | Error de validación |
| 404 | Recurso no encontrado |

### Estructura de Error de Validación (400)

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Title": [
      "El título es obligatorio"
    ],
    "Description": [
      "La descripción no puede exceder los 1000 caracteres"
    ]
  },
  "traceId": "00-abc123..."
}
```

### Estructura de Error 404

```json
{
  "message": "Tarea con ID 1 no encontrada"
}
```

### Manejo en Frontend

```javascript
async function handleTaskCreation(title, description) {
  try {
    const task = await createTask(title, description);
    console.log('✅ Tarea creada:', task);
  } catch (error) {
    if (error.response?.status === 400) {
      const validationErrors = error.response.data.errors;
      console.error('❌ Errores de validación:', validationErrors);
      // Mostrar errores al usuario
    } else if (error.response?.status === 404) {
      console.error('❌ Tarea no encontrada');
    } else {
      console.error('❌ Error desconocido:', error);
    }
  }
}
```

---

## 🎨 Guía para Frontend

### Funcionalidades Requeridas

#### 1. **Vista de Lista de Tareas**
- Mostrar todas las tareas
- Indicador visual de estado (pendiente/completada)
- Botón para completar tarea (solo en pendientes)
- Botón para eliminar tarea
- Ordenar por fecha de creación (más recientes primero)

#### 2. **Formulario de Creación**
- Campo de título (obligatorio)
- Campo de descripción (opcional)
- Validación en cliente antes de enviar
- Mensajes de error claros

#### 3. **Filtros**
- Ver todas las tareas
- Ver solo pendientes
- Ver solo completadas

#### 4. **Información a Mostrar por Tarea**
- Título (destacado)
- Descripción (si existe)
- Fecha de creación (formato legible)
- Fecha de completado (si aplica)
- Estado visual (badge, color, icono)

### Validaciones del Cliente

```javascript
function validateTask(title, description) {
  const errors = {};
  
  // Validar título
  if (!title || title.trim() === '') {
    errors.title = 'El título es obligatorio';
  } else if (title.length > 200) {
    errors.title = 'El título no puede exceder 200 caracteres';
  }
  
  // Validar descripción (opcional)
  if (description && description.length > 1000) {
    errors.description = 'La descripción no puede exceder 1000 caracteres';
  }
  
  return {
    isValid: Object.keys(errors).length === 0,
    errors
  };
}
```

### Filtrado de Tareas

```javascript
function filterTasks(tasks, filter) {
  switch (filter) {
    case 'pending':
      return tasks.filter(task => task.completedAt === null);
    case 'completed':
      return tasks.filter(task => task.completedAt !== null);
    case 'all':
    default:
      return tasks;
  }
}
```

### Formateo de Fechas

```javascript
function formatDate(isoString) {
  const date = new Date(isoString);
  return new Intl.DateTimeFormat('es-ES', {
    year: 'numeric',
    month: 'long',
    day: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  }).format(date);
}

// Uso
console.log(formatDate('2025-10-21T10:30:00Z'));
// Output: "21 de octubre de 2025, 10:30"
```

### Estados de Carga

```javascript
const [loading, setLoading] = useState(false);
const [error, setError] = useState(null);

async function loadTasks() {
  setLoading(true);
  setError(null);
  
  try {
    const tasks = await getTasks();
    setTasks(tasks);
  } catch (err) {
    setError('Error al cargar las tareas');
  } finally {
    setLoading(false);
  }
}
```

---

## 🎯 Flujos de Usuario

### Flujo 1: Crear y Completar Tarea

```
Usuario → Ingresa título y descripción
       ↓
Frontend → Valida datos
       ↓
       → POST /api/tasks
       ↓
Backend → Crea tarea (completedAt = null)
       ↓
Frontend → Actualiza lista local
       ↓
Usuario → Click en "Completar"
       ↓
Frontend → PUT /api/tasks/{id}/complete
       ↓
Backend → Actualiza completedAt = now
       ↓
Frontend → Actualiza UI (cambio visual)
```

### Flujo 2: Eliminar Tarea

```
Usuario → Click en "Eliminar"
       ↓
Frontend → Muestra confirmación
       ↓
Usuario → Confirma
       ↓
Frontend → DELETE /api/tasks/{id}
       ↓
Backend → Elimina tarea (204 No Content)
       ↓
Frontend → Remueve de lista local
```

---

## 📦 Estructura Sugerida para Frontend

```
src/
├── api/
│   └── taskApi.js          # Cliente de API
├── components/
│   ├── TaskList.jsx        # Lista de tareas
│   ├── TaskItem.jsx        # Tarjeta individual
│   ├── TaskForm.jsx        # Formulario crear/editar
│   ├── TaskFilter.jsx      # Filtros de estado
│   └── Loading.jsx         # Indicador de carga
├── hooks/
│   └── useTasks.js         # Hook personalizado
├── utils/
│   ├── validation.js       # Validaciones
│   └── dateFormat.js       # Formateo de fechas
└── App.jsx                 # Componente principal
```

---

## 🔧 Notas Importantes

1. **Base de Datos en Memoria:** Los datos se pierden al reiniciar el servidor
2. **Sin Autenticación:** No requiere tokens ni autenticación
3. **Sin Paginación:** Retorna todas las tareas (considerar si escala)
4. **CORS:** Habilitado para desarrollo local
5. **IDs Secuenciales:** Los IDs son enteros auto-incrementales
6. **Sin Edición de Tareas:** No existe endpoint PUT para editar título/descripción
7. **Zona Horaria:** Las fechas están en UTC (convertir a local en frontend)

---

## 🧪 Testing con Swagger

Accede a `http://localhost:5286/swagger` para probar los endpoints interactivamente.

---

## 📞 Soporte

Para reportar problemas o sugerencias, crear un issue en el repositorio.

---

## 📄 Licencia

Este proyecto fue creado como prueba técnica.

---

**¡Listo para desarrollar el frontend! 🚀**
