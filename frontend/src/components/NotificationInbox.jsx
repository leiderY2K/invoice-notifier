import { formatDate } from '../utils/formatters';

/**
 * Tabla con el buzón contador de recordatorios por cliente.
 * @param {{ inboxes: Array }} props
 */
export function NotificationInbox({ inboxes }) {
  if (!inboxes || inboxes.length === 0) return null;

  return (
    <section className="card-panel">
      <div className="panel-header">
        <h2>Buzón de Notificaciones por Cliente</h2>
      </div>
      <div className="table-wrapper">
        <table>
          <thead>
            <tr>
              <th>Cliente</th>
              <th>NIT / ID</th>
              <th>Correo</th>
              <th>Total Recordatorios</th>
              <th>Última Transición</th>
              <th>Última Fecha</th>
            </tr>
          </thead>
          <tbody>
            {inboxes.map((box) => {
              const last = box.history?.length
                ? box.history[box.history.length - 1]
                : null;

              return (
                <tr key={box.customerTaxId}>
                  <td>{box.customerName}</td>
                  <td>{box.customerTaxId}</td>
                  <td>{box.recipientEmail}</td>
                  <td><strong>{box.totalRemindersSent}</strong></td>
                  <td>{last ? `${last.previousStatus} → ${last.appliedStatus}` : '—'}</td>
                  <td>{last ? formatDate(last.confirmedAtUtc) : '—'}</td>
                </tr>
              );
            })}
          </tbody>
        </table>
      </div>
    </section>
  );
}
