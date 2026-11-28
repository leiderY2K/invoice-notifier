import { INVOICE_STATUS_CONFIG } from '../constants/invoiceStatus';

/**
 * Badge visual del estado de una factura.
 * @param {{ status: string }} props
 */
export function StatusBadge({ status }) {
  const config = INVOICE_STATUS_CONFIG[status] ?? {
    label: status || 'Pendiente',
    badgeClass: 'badge-pending',
  };

  return <span className={`badge ${config.badgeClass}`}>{config.label}</span>;
}