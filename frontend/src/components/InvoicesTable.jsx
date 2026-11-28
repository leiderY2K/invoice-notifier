import { STATUS_FILTERS } from '../constants/invoiceStatus';
import { formatCurrency } from '../utils/formatters';
import { StatusBadge } from './StatusBadge';

/**
 * Tabla de facturas con filtros por estado.
 * @param {{ invoices: Array, loading: boolean, selectedFilter: string, onSelectFilter: Function }} props
 */
export function InvoicesTable({ invoices, loading, selectedFilter, onSelectFilter }) {
  return (
    <section className="card-panel">
      <div className="panel-header">
        <h2>Resumen de Facturas</h2>
        <div className="filter-group">
          {STATUS_FILTERS.map((filter) => (
            <button
              key={filter.key}
              className={`filter-pill ${selectedFilter === filter.key ? 'active' : ''}`}
              onClick={() => onSelectFilter(filter.key)}
            >
              {filter.label}
            </button>
          ))}
        </div>
      </div>

      <div className="table-wrapper">
        {loading ? (
          <div className="empty-state">Cargando resumen de facturas...</div>
        ) : invoices.length === 0 ? (
          <div className="empty-state">
            No hay facturas para mostrar en este filtro.
          </div>
        ) : (
          <table>
            <thead>
              <tr>
                <th>N° Factura</th>
                <th>Cliente</th>
                <th>NIT / ID</th>
                <th>Correo Notificación</th>
                <th>Valor</th>
                <th>Estado</th>
              </tr>
            </thead>
            <tbody>
              {invoices.map((inv) => (
                <tr key={inv.id || inv.invoiceNumber}>
                  <td><strong>#{inv.invoiceNumber}</strong></td>
                  <td>{inv.customerName}</td>
                  <td>{inv.customerTaxId}</td>
                  <td>{inv.customerEmail}</td>
                  <td><strong>{formatCurrency(inv.totalAmount ?? inv.amount)}</strong></td>
                  <td><StatusBadge status={inv.status} /></td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>
    </section>
  );
}
