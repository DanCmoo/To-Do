import './ErrorMessage.css';

const ErrorMessage = ({ message, onRetry }) => {
  return (
    <div className="error-container">
      <div className="error-icon">⚠️</div>
      <h3>¡Oops! Algo salió mal</h3>
      <p className="error-text">{message}</p>
      {onRetry && (
        <button onClick={onRetry} className="btn btn-retry">
          Reintentar
        </button>
      )}
    </div>
  );
};

export default ErrorMessage;
