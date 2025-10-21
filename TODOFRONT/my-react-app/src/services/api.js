// Configuración de la API
const API_BASE_URL = 'http://localhost:5286/api'; // Backend TaskManager TO-DO

// Obtener todas las tareas
export const getTasks = async () => {
  try {
    console.log('🔍 Intentando obtener tareas desde:', `${API_BASE_URL}/tasks`);
    const response = await fetch(`${API_BASE_URL}/tasks`);
    console.log('📥 Respuesta recibida:', response.status, response.statusText);
    
    if (!response.ok) {
      const errorText = await response.text();
      console.error('❌ Error en respuesta:', errorText);
      throw new Error(`Error al obtener las tareas: ${response.status}`);
    }
    
    const data = await response.json();
    console.log('✅ Tareas obtenidas:', data);
    return data;
  } catch (error) {
    console.error('❌ Error en getTasks:', error);
    console.error('🔧 Verifica que:');
    console.error('   1. El backend esté ejecutándose en http://localhost:5286');
    console.error('   2. CORS esté habilitado para http://localhost:5173');
    throw error;
  }
};

// Crear una nueva tarea
export const createTask = async (taskData) => {
  try {
    console.log('📝 Creando tarea:', taskData);
    const response = await fetch(`${API_BASE_URL}/tasks`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(taskData),
    });
    console.log('📥 Respuesta recibida:', response.status);
    
    if (!response.ok) {
      const errorText = await response.text();
      console.error('❌ Error en respuesta:', errorText);
      throw new Error(`Error al crear la tarea: ${response.status}`);
    }
    
    const data = await response.json();
    console.log('✅ Tarea creada:', data);
    return data;
  } catch (error) {
    console.error('❌ Error en createTask:', error);
    throw error;
  }
};

// Marcar tarea como completada
export const completeTask = async (id) => {
  try {
    const response = await fetch(`${API_BASE_URL}/tasks/${id}/complete`, {
      method: 'PUT',
      headers: {
        'Content-Type': 'application/json',
      },
    });
    if (!response.ok) {
      throw new Error('Error al completar la tarea');
    }
    return await response.json();
  } catch (error) {
    console.error('Error en completeTask:', error);
    throw error;
  }
};

// Eliminar una tarea
export const deleteTask = async (id) => {
  try {
    const response = await fetch(`${API_BASE_URL}/tasks/${id}`, {
      method: 'DELETE',
    });
    if (!response.ok) {
      throw new Error('Error al eliminar la tarea');
    }
    return await response.json();
  } catch (error) {
    console.error('Error en deleteTask:', error);
    throw error;
  }
};
