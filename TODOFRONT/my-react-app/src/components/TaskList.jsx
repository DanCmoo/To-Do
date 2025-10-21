import TaskItem from './TaskItem';
import './TaskList.css';

const TaskList = ({ tasks, onComplete, onDelete, isLoading, filter }) => {
  if (tasks.length === 0) {
    const emptyMessages = {
      all: {
        icon: '📝',
        title: 'No hay tareas',
        message: '¡Comienza agregando tu primera tarea!'
      },
      pending: {
        icon: '🎉',
        title: '¡Todo completado!',
        message: 'No tienes tareas pendientes'
      },
      completed: {
        icon: '📋',
        title: 'Sin tareas completadas',
        message: 'Completa algunas tareas para verlas aquí'
      }
    };

    const content = emptyMessages[filter] || emptyMessages.all;

    return (
      <div className="empty-state">
        <div className="empty-icon">{content.icon}</div>
        <h3>{content.title}</h3>
        <p>{content.message}</p>
      </div>
    );
  }

  return (
    <div className="task-list">
      {tasks.map((task) => (
        <TaskItem
          key={task.id}
          task={task}
          onComplete={onComplete}
          onDelete={onDelete}
          isLoading={isLoading}
        />
      ))}
    </div>
  );
};

export default TaskList;
