import { formatCurrency } from '../utils/formatters';

/**
 * Tarjetas con los indicadores (KPIs) del panel.
 * @param {{ kpis: object }} props
 */
export function KpiGrid({ kpis }) {
  return (
    <section className="kpi-grid">
      <div className="kpi-card">
        <div className="kpi-title">Total Facturas</div>
        <div className="kpi-value">{kpis.total}</div>
      </div>
      <div className="kpi-card">
        <div className="kpi-title">Primer Recordatorio</div>
        <div className="kpi-value" style={{ color: '#1d4ed8' }}>{kpis.firstReminder}</div>
      </div>
      <div className="kpi-card">
        <div className="kpi-title">Segundo Recordatorio</div>
        <div className="kpi-value" style={{ color: '#b45309' }}>{kpis.secondReminder}</div>
      </div>
      <div className="kpi-card">
        <div className="kpi-title">Desactivadas</div>
        <div className="kpi-value" style={{ color: '#b91c1c' }}>{kpis.deactivated}</div>
      </div>
      <div className="kpi-card">
        <div className="kpi-title">Cartera Total</div>
        <div className="kpi-value" style={{ fontSize: '1.45rem' }}>
          {formatCurrency(kpis.totalAmount)}
        </div>
      </div>
    </section>
  );
}