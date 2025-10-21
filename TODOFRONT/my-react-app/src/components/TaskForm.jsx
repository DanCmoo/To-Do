import { useState } from 'react';
import './TaskForm.css';

const TaskForm = ({ onAddTask, isLoading }) => {
  const [title, setTitle] = useState('');
  const [description, setDescription] = useState('');
  const [errors, setErrors] = useState({});

  const validateForm = () => {
    const newErrors = {};
    
    if (!title || title.trim() === '') {
      newErrors.title = 'El título es obligatorio';
    } else if (title.length > 200) {
      newErrors.title = 'El título no puede exceder 200 caracteres';
    }
    
    if (description && description.length > 1000) {
      newErrors.description = 'La descripción no puede exceder 1000 caracteres';
    }
    
    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    
    if (!validateForm()) {
      return;
    }

    try {
      await onAddTask({ 
        title: title.trim(),
        description: description.trim() || undefined
      });
      setTitle('');
      setDescription('');
      setErrors({});
    } catch (err) {
      setErrors({ submit: 'Error al crear la tarea' });
    }
  };

  return (
    <div className="task-form-container">
      <form onSubmit={handleSubmit} className="task-form">
        <div className="form-group">
          <input
            type="text"
            value={title}
            onChange={(e) => setTitle(e.target.value)}
            placeholder="Título de la tarea *"
            className={`task-input ${errors.title ? 'input-error' : ''}`}
            disabled={isLoading}
            maxLength={200}
          />
          {errors.title && <p className="error-message">{errors.title}</p>}
        </div>
        
        <div className="form-group">
          <textarea
            value={description}
            onChange={(e) => setDescription(e.target.value)}
            placeholder="Descripción (opcional)"
            className={`task-textarea ${errors.description ? 'input-error' : ''}`}
            disabled={isLoading}
            maxLength={1000}
            rows={3}
          />
          {errors.description && <p className="error-message">{errors.description}</p>}
        </div>

        <button 
          type="submit" 
          className="btn btn-primary btn-full"
          disabled={isLoading}
        >
          {isLoading ? '📝 Agregando...' : '✨ Agregar Tarea'}
        </button>
        
        {errors.submit && <p className="error-message">{errors.submit}</p>}
      </form>
    </div>
  );
};

export default TaskForm;
