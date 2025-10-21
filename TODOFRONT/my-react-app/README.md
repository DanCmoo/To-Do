# 📝 Gestor de Tareas - Frontend React

Una aplicación moderna y responsive de gestión de tareas construida con React y Vite.

## 🚀 Características

- ✅ Crear nuevas tareas
- ✅ Marcar tareas como completadas
- ✅ Eliminar tareas
- ✅ Diseño responsive (móvil y desktop)
- ✅ Feedback visual de carga
- ✅ Manejo de errores
- ✅ Animaciones suaves
- ✅ Estadísticas en tiempo real

## 📋 Requisitos Previos

- Node.js 18+ instalado
- Backend API ejecutándose en http://localhost:5286/api
- .NET 8.0 SDK (para el backend)

## 🛠️ Instalación

1. **Instalar dependencias:**
   ```bash
   npm install
   ```

2. **Configurar la URL del backend:**
   - La aplicación está configurada para conectarse a `http://localhost:5286/api`
   - Si necesitas cambiar la URL, edita `src/services/api.js`
   ```javascript
   const API_BASE_URL = 'http://localhost:5286/api';
   ```

## 🎯 Uso

### Iniciar el servidor de desarrollo:

**Opción 1 - Usando npm:**
```bash
npm run dev
```

**Opción 2 - Usando el script batch (Windows):**
```bash
start.bat
```

La aplicación se abrirá automáticamente en [http://localhost:5173](http://localhost:5173)

### Otros comandos disponibles:

```bash
# Construir para producción
npm run build

# Previsualizar build de producción
npm run preview

# Linter
npm run lint
```

## 🌐 Endpoints de la API

El frontend consume los siguientes endpoints del backend ASP.NET Core:

| Método | Endpoint | Descripción |
|--------|----------|-------------|
| GET | `http://localhost:5286/api/tasks` | Obtener todas las tareas |
| POST | `http://localhost:5286/api/tasks` | Crear una nueva tarea |
| PUT | `http://localhost:5286/api/tasks/:id/complete` | Marcar tarea como completada |
| DELETE | `http://localhost:5286/api/tasks/:id` | Eliminar una tarea |

### Modelo de Datos

```typescript
interface TaskDto {
  id: number;
  title: string;              // Máximo 200 caracteres
  description: string | null; // Máximo 1000 caracteres (opcional)
  createdAt: string;          // ISO 8601
  completedAt: string | null; // ISO 8601 o null si está pendiente
}
```

## 📱 Diseño Responsive

La aplicación está optimizada para:
- 📱 Móviles (320px+)
- 💻 Tablets (768px+)
- 🖥️ Desktop (1024px+)

## ✨ Características Implementadas

- ✅ **Formulario de creación** con título y descripción
- ✅ **Validación en cliente** (200 caracteres título, 1000 descripción)
- ✅ **Filtros** para ver todas/pendientes/completadas
- ✅ **Estadísticas en tiempo real**
- ✅ **Visualización de fechas** de creación y completado
- ✅ **Confirmación** antes de eliminar
- ✅ **Manejo de errores** con mensajes claros
- ✅ **Estados de carga** durante operaciones
- ✅ **Diseño responsive** para móviles y tablets
- ✅ **Animaciones suaves** en todas las interacciones

## 🎨 Estructura del Proyecto

```
src/
├── components/
│   ├── TaskForm.jsx         # Formulario con título y descripción
│   ├── TaskForm.css
│   ├── TaskList.jsx         # Lista de tareas con estados vacíos
│   ├── TaskList.css
│   ├── TaskItem.jsx         # Tarjeta de tarea con fechas
│   ├── TaskItem.css
│   ├── TaskFilter.jsx       # Filtros (todas/pendientes/completadas)
│   ├── TaskFilter.css
│   ├── Loader.jsx           # Indicador de carga
│   ├── Loader.css
│   ├── ErrorMessage.jsx     # Manejo de errores
│   └── ErrorMessage.css
├── services/
│   └── api.js               # Cliente de API REST
├── App.jsx                  # Componente principal con lógica
├── App.css
├── main.jsx                 # Punto de entrada
└── index.css                # Estilos globales
```

## 🔧 Tecnologías Utilizadas

- **React 18** - Biblioteca de UI
- **Vite** - Build tool y dev server
- **CSS3** - Estilos y animaciones
- **Fetch API** - Peticiones HTTP

## 🐛 Solución de Problemas

### Error: "No se pudieron cargar las tareas"
- Verifica que el backend esté ejecutándose
- Comprueba la URL del backend en `src/services/api.js`
- Revisa la consola del navegador para más detalles

### Error: CORS
Si encuentras errores de CORS, asegúrate de que tu backend ASP.NET Core tenga configurado:
```csharp
// En Program.cs o Startup.cs
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy => policy.WithOrigins("http://localhost:5173")
                        .AllowAnyHeader()
                        .AllowAnyMethod());
});

app.UseCors("AllowReactApp");
```

### El proyecto no inicia
- Asegúrate de tener Node.js instalado: `node --version`
- Reinstala las dependencias: `npm install`
- Limpia la caché: `npm cache clean --force`

## 📄 Licencia

Este proyecto es de código abierto y está disponible bajo la licencia MIT.

---

¡Disfruta usando el Gestor de Tareas! 🎉

## React Compiler

The React Compiler is not enabled on this template because of its impact on dev & build performances. To add it, see [this documentation](https://react.dev/learn/react-compiler/installation).

## Expanding the ESLint configuration

If you are developing a production application, we recommend using TypeScript with type-aware lint rules enabled. Check out the [TS template](https://github.com/vitejs/vite/tree/main/packages/create-vite/template-react-ts) for information on how to integrate TypeScript and [`typescript-eslint`](https://typescript-eslint.io) in your project.
