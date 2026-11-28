/**
 * Historial de las últimas notificaciones enviadas en la ejecución actual.
 * @param {{ executions: Array }} props
 */
export function ExecutionsHistory({ executions }) {
  if (!executions || executions.length === 0) return null;

  return (
    <section className="card-panel">
      <div className="panel-header">
        <h2>Últimas Notificaciones Enviadas</h2>
      </div>
      <div className="table-wrapper">
        <table>
          <thead>
            <tr>
              <th>Factura</th>
              <th>Destinatario</th>
              <th>Transición de Estado</th>
              <th>Cliente Desactivado</th>
              <th>Total en Buzón Cliente</th>
            </tr>
          </thead>
          <tbody>
            {executions.map((item) => (
              <tr key={`${item.invoiceNumber}-${item.processedAtUtc}`}>
                <td><strong>#{item.invoiceNumber}</strong></td>
                <td>{item.recipientEmail}</td>
                <td>
                  {item.previousStatus} → <strong>{item.newStatus}</strong>
                </td>
                <td>{item.customerDeactivated ? 'Sí' : 'No'}</td>
                <td><strong>{item.totalRemindersInCustomerInbox}</strong></td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </section>
  );
}