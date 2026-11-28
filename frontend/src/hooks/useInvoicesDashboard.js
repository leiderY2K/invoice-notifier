import { useCallback, useEffect, useMemo, useState } from 'react';
import { invoiceApi } from '../api/invoiceApi';

/**
 * Hook principal del panel. Centraliza el estado de facturas, buzones y
 * ejecuciones, y expone las acciones de inicializar la BD y procesar recordatorios.
 */
export function useInvoicesDashboard() {
  const [invoices, setInvoices] = useState([]);
  const [inboxes, setInboxes] = useState([]);
  const [lastExecutions, setLastExecutions] = useState([]);
  const [selectedFilter, setSelectedFilter] = useState('ALL');
  const [loading, setLoading] = useState(false);
  const [actionLoading, setActionLoading] = useState(null);
  const [feedback, setFeedback] = useState(null);

  const fetchSummary = useCallback(async () => {
    setLoading(true);
    try {
      const data = await invoiceApi.getInvoicesSummary();
      const list = Array.isArray(data) ? data : data?.invoices ?? [];
      setInvoices(list);
    } catch (err) {
      setFeedback({
        type: 'error',
        message: `No se pudo conectar con la API: ${err.message}`,
      });
    } finally {
      setLoading(false);
    }
  }, []);

  const fetchInboxes = useCallback(async () => {
    try {
      const data = await invoiceApi.getInboxes();
      const list = Array.isArray(data) ? data : data?.inboxes ?? [];
      setInboxes(list);
    } catch (err) {
      setFeedback({
        type: 'error',
        message: `No se pudo cargar el buzón de notificaciones: ${err.message}`,
      });
    }
  }, []);

  useEffect(() => {
    fetchSummary();
    fetchInboxes();
  }, [fetchSummary, fetchInboxes]);

  const initializeDatabase = async () => {
    setActionLoading('init');
    setFeedback(null);
    try {
      const res = await invoiceApi.initializeDatabase();
      setLastExecutions([]);
      setFeedback({
        type: 'success',
        message: res.message || 'Base de datos MongoDB inicializada correctamente.',
      });
      await fetchSummary();
      await fetchInboxes();
    } catch (err) {
      setFeedback({
        type: 'error',
        message: `Error al inicializar BD: ${err.message}`,
      });
    } finally {
      setActionLoading(null);
    }
  };

  const processReminders = async () => {
    setActionLoading('remind');
    setFeedback(null);
    try {
      // La API responde { processedCount, details }; details es el array de envíos confirmados.
      const processed = await invoiceApi.processReminders();
      const list = processed?.details ?? [];
      const firstReminderCount = list.filter((r) => r.previousStatus === 'primerrecordatorio').length;
      const secondReminderCount = list.filter((r) => r.previousStatus === 'segundorecordatorio').length;
      const deactivatedCount = list.filter((r) => r.newStatus === 'desactivado').length;
      setLastExecutions(list);
      setFeedback({
        type: 'success',
        message:
          list.length > 0
            ? `Proceso completado: se enviaron ${firstReminderCount} primer recordatorio y ${secondReminderCount} segundo recordatorio, y se desactivó ${deactivatedCount} cliente(s).`
            : 'No hay facturas pendientes que requieran envío de recordatorio en este momento.',
      });
      await fetchSummary();
      await fetchInboxes();
    } catch (err) {
      setFeedback({
        type: 'error',
        message: `Error al procesar recordatorios: ${err.message}`,
      });
    } finally {
      setActionLoading(null);
    }
  };

  const kpis = useMemo(() => {
    const totalAmount = invoices.reduce((acc, inv) => acc + (inv.totalAmount ?? inv.amount ?? 0), 0);
    return {
      total: invoices.length,
      firstReminder: invoices.filter((i) => i.status === 'primerrecordatorio').length,
      secondReminder: invoices.filter((i) => i.status === 'segundorecordatorio').length,
      deactivated: invoices.filter((i) => i.status === 'desactivado').length,
      totalAmount,
    };
  }, [invoices]);

  const filteredInvoices = useMemo(() => {
    if (selectedFilter === 'ALL') return invoices;
    return invoices.filter((inv) => inv.status === selectedFilter);
  }, [invoices, selectedFilter]);

  return {
    filteredInvoices,
    inboxes,
    lastExecutions,
    selectedFilter,
    setSelectedFilter,
    loading,
    actionLoading,
    feedback,
    clearFeedback: () => setFeedback(null),
    kpis,
    initializeDatabase,
    processReminders,
  };
}
