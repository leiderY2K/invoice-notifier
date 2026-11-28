/**
 * Banner de éxito o error con botón de cierre.
 * @param {{ feedback: object|null, onClose: Function }} props
 */
export function AlertBanner({ feedback, onClose }) {
  if (!feedback) return null;

  return (
    <div className={`banner ${feedback.type === 'error' ? 'banner-error' : 'banner-success'}`}>
      <span>{feedback.message}</span>
      <button
        onClick={onClose}
        style={{ background: 'none', border: 'none', cursor: 'pointer', fontWeight: 700 }}
        aria-label="Cerrar alerta"
      >
        ✕
      </button>
    </div>
  );
}