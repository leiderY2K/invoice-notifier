import { AlertBanner } from './components/AlertBanner';
import { DashboardHeader } from './components/DashboardHeader';
import { ExecutionsHistory } from './components/ExecutionsHistory';
import { InvoicesTable } from './components/InvoicesTable';
import { KpiGrid } from './components/KpiGrid';
import { NotificationInbox } from './components/NotificationInbox';
import { useInvoicesDashboard } from './hooks/useInvoicesDashboard';
import './App.css';

/**
 * Componente raíz: compone encabezado, alertas, KPIs, tabla, historial y buzón.
 */
export default function App() {
  const {
    filteredInvoices,
    inboxes,
    lastExecutions,
    selectedFilter,
    setSelectedFilter,
    loading,
    actionLoading,
    feedback,
    clearFeedback,
    kpis,
    initializeDatabase,
    processReminders,
  } = useInvoicesDashboard();

  return (
    <div className="dashboard-container">
      <DashboardHeader
        actionLoading={actionLoading}
        onInitializeDb={initializeDatabase}
        onProcessReminders={processReminders}
      />

      <AlertBanner feedback={feedback} onClose={clearFeedback} />

      <KpiGrid kpis={kpis} />

      <InvoicesTable
        invoices={filteredInvoices}
        loading={loading}
        selectedFilter={selectedFilter}
        onSelectFilter={setSelectedFilter}
      />

      <ExecutionsHistory executions={lastExecutions} />

      <NotificationInbox inboxes={inboxes} />
    </div>
  );
}
