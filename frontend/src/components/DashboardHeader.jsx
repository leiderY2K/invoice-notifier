/**
 * Encabezado del panel con los botones de inicializar BD y procesar recordatorios.
 * @param {{ actionLoading: string|null, onInitializeDb: Function, onProcessReminders: Function }} props
 */
export function DashboardHeader({ actionLoading, onInitializeDb, onProcessReminders }) {
  return (
    <header className="dashboard-header">
      <div>
        <h1>Invoice Notifier</h1>
        <p>Panel de control de facturación, recordatorios automatizados y estado de clientes</p>
      </div>

      <div className="actions-bar">
        <button
          className="btn btn-secondary"
          onClick={onInitializeDb}
          disabled={actionLoading !== null}
        >
          {actionLoading === 'init' ? 'Inicializando...' : 'Inicializar BD (1 Clic)'}
        </button>

        <button
          className="btn btn-primary"
          onClick={onProcessReminders}
          disabled={actionLoading !== null}
        >
          {actionLoading === 'remind' ? 'Enviando correos...' : 'Procesar Recordatorios'}
        </button>
      </div>
    </header>
  );
}