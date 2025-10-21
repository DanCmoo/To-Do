import { useState, useEffect } from 'react';
import TaskForm from './components/TaskForm';
import TaskList from './components/TaskList';
import TaskFilter from './components/TaskFilter';
import Loader from './components/Loader';
import ErrorMessage from './components/ErrorMessage';
import { getTasks, createTask, completeTask, deleteTask } from './services/api';
import './App.css';

function App() {
  const [tasks, setTasks] = useState([]);
  const [filteredTasks, setFilteredTasks] = useState([]);
  const [currentFilter, setCurrentFilter] = useState('all');
  const [isLoading, setIsLoading] = useState(true);
  const [isProcessing, setIsProcessing] = useState(false);
  const [error, setError] = useState(null);

  // Cargar tareas al montar el componente
  useEffect(() => {
    loadTasks();
  }, []);

  // Filtrar tareas cuando cambian las tareas o el filtro
  useEffect(() => {
    filterTasks(currentFilter);
  }, [tasks, currentFilter]);

  const loadTasks = async () => {
    try {
      setIsLoading(true);
      setError(null);
      const data = await getTasks();
      setTasks(data);
    } catch (err) {
      setError('No se pudieron cargar las tareas. Verifica que el backend esté funcionando en http://localhost:5286');
      console.error('Error al cargar tareas:', err);
    } finally {
      setIsLoading(false);
    }
  };

  const filterTasks = (filter) => {
    let filtered = [...tasks];
    
    switch (filter) {
      case 'pending':
        filtered = tasks.filter(task => task.completedAt === null);
        break;
      case 'completed':
        filtered = tasks.filter(task => task.completedAt !== null);
        break;
      case 'all':
      default:
        filtered = tasks;
        break;
    }
    
    setFilteredTasks(filtered);
  };

  const handleFilterChange = (filter) => {
    setCurrentFilter(filter);
  };

  const handleAddTask = async (taskData) => {
    try {
      setIsProcessing(true);
      const newTask = await createTask(taskData);
      setTasks([newTask, ...tasks]); // Agregar al inicio
      setError(null);
    } catch (err) {
      setError('Error al crear la tarea');
      throw err;
    } finally {
      setIsProcessing(false);
    }
  };

  const handleCompleteTask = async (id) => {
    try {
      setIsProcessing(true);
      const updatedTask = await completeTask(id);
      setTasks(tasks.map(task => 
        task.id === id ? updatedTask : task
      ));
      setError(null);
    } catch (err) {
      setError('Error al completar la tarea');
      console.error('Error:', err);
    } finally {
      setIsProcessing(false);
    }
  };

  const handleDeleteTask = async (id) => {
    if (!window.confirm('¿Estás seguro de que deseas eliminar esta tarea?')) {
      return;
    }

    try {
      setIsProcessing(true);
      await deleteTask(id);
      setTasks(tasks.filter(task => task.id !== id));
      setError(null);
    } catch (err) {
      setError('Error al eliminar la tarea');
      console.error('Error:', err);
    } finally {
      setIsProcessing(false);
    }
  };

  const pendingCount = tasks.filter(task => task.completedAt === null).length;
  const completedCount = tasks.filter(task => task.completedAt !== null).length;

  return (
    <div className="app">
      <div className="container">
        <header className="app-header">
          <h1>📝 TaskManager TO-DO</h1>
          <p className="app-subtitle">Gestión inteligente de tareas</p>
          <div className="stats">
            <span className="stat stat-pending">
              <span className="stat-icon">○</span>
              <span className="stat-label">Pendientes</span>
              <span className="stat-value">{pendingCount}</span>
            </span>
            <span className="stat stat-completed">
              <span className="stat-icon">✓</span>
              <span className="stat-label">Completadas</span>
              <span className="stat-value">{completedCount}</span>
            </span>
            <span className="stat stat-total">
              <span className="stat-icon">📋</span>
              <span className="stat-label">Total</span>
              <span className="stat-value">{tasks.length}</span>
            </span>
          </div>
        </header>

        <TaskForm onAddTask={handleAddTask} isLoading={isProcessing} />

        {error && (
          <div className="error-banner">
            <span>{error}</span>
            <button onClick={() => setError(null)} className="close-btn">×</button>
          </div>
        )}

        {isLoading ? (
          <Loader />
        ) : (
          <>
            <TaskFilter 
              currentFilter={currentFilter}
              onFilterChange={handleFilterChange}
              counts={{
                all: tasks.length,
                pending: pendingCount,
                completed: completedCount
              }}
            />
            
            {error && tasks.length === 0 ? (
              <ErrorMessage message={error} onRetry={loadTasks} />
            ) : (
              <TaskList
                tasks={filteredTasks}
                onComplete={handleCompleteTask}
                onDelete={handleDeleteTask}
                isLoading={isProcessing}
                filter={currentFilter}
              />
            )}
          </>
        )}
      </div>
    </div>
  );
}

export default App;
