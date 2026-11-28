/**
 * Configuración visual por estado de factura (etiqueta y clase CSS del badge).
 */
export const INVOICE_STATUS_CONFIG = {
  primerrecordatorio: {
    label: 'Primer Recordatorio',
    badgeClass: 'badge-first',
  },
  segundorecordatorio: {
    label: 'Segundo Recordatorio',
    badgeClass: 'badge-second',
  },
  desactivado: {
    label: 'Desactivado',
    badgeClass: 'badge-deactivated',
  },
  pagada: {
    label: 'Pagada',
    badgeClass: 'badge-paid',
  },
};

/**
 * Filtros del panel: "Todas" más una opción por cada estado.
 */
export const STATUS_FILTERS = [
  { key: 'ALL', label: 'Todas' },
  ...Object.entries(INVOICE_STATUS_CONFIG).map(([key, config]) => ({
    key,
    label: config.label,
  })),
];