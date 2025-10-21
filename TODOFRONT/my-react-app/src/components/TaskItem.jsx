import './TaskItem.css';

const TaskItem = ({ task, onComplete, onDelete, isLoading }) => {
  const formatDate = (isoString) => {
    if (!isoString) return null;
    const date = new Date(isoString);
    return new Intl.DateTimeFormat('es-ES', {
      year: 'numeric',
      month: 'short',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    }).format(date);
  };

  const isCompleted = task.completedAt !== null;

  return (
    <div className={`task-item ${isCompleted ? 'completed' : ''}`}>
      <div className="task-content">
        <div className="task-header">
          <h3 className="task-title">{task.title}</h3>
          <span className={`task-status ${isCompleted ? 'status-completed' : 'status-pending'}`}>
            {isCompleted ? '✓ Completada' : '○ Pendiente'}
          </span>
        </div>
        
        {task.description && (
          <p className="task-description">{task.description}</p>
        )}
        
        <div className="task-dates">
          <span className="task-date">
            🕒 Creada: {formatDate(task.createdAt)}
          </span>
          {isCompleted && task.completedAt && (
            <span className="task-date completed-date">
              ✅ Completada: {formatDate(task.completedAt)}
            </span>
          )}
        </div>
      </div>

      <div className="task-actions">
        {!isCompleted && (
          <button
            onClick={() => onComplete(task.id)}
            className="btn btn-complete"
            disabled={isLoading}
            title="Marcar como completada"
          >
            ✓ Completar
          </button>
        )}
        <button
          onClick={() => onDelete(task.id)}
          className="btn btn-delete"
          disabled={isLoading}
          title="Eliminar tarea"
        >
          🗑 Eliminar
        </button>
      </div>
    </div>
  );
};

export default TaskItem;
