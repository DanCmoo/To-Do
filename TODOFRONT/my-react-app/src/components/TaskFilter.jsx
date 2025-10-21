import './TaskFilter.css';

const TaskFilter = ({ currentFilter, onFilterChange, counts }) => {
  const filters = [
    { id: 'all', label: 'Todas', icon: '📋', count: counts.all },
    { id: 'pending', label: 'Pendientes', icon: '○', count: counts.pending },
    { id: 'completed', label: 'Completadas', icon: '✓', count: counts.completed }
  ];

  return (
    <div className="task-filter">
      {filters.map(filter => (
        <button
          key={filter.id}
          onClick={() => onFilterChange(filter.id)}
          className={`filter-btn ${currentFilter === filter.id ? 'active' : ''}`}
        >
          <span className="filter-icon">{filter.icon}</span>
          <span className="filter-label">{filter.label}</span>
          <span className="filter-count">{filter.count}</span>
        </button>
      ))}
    </div>
  );
};

export default TaskFilter;
