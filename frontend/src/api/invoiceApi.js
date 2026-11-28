const API_BASE_URL = import.meta.env.VITE_API_BASE_URL;

async function handleResponse(response) {
  if (!response.ok) {
    const errorText = await response.text();
    throw new Error(errorText || `Error HTTP ${response.status}`);
  }
  return response.json();
}

export const invoiceApi = {
  /**
   * Reinicia la BD de MongoDB con datos de ejemplo.
   * @returns {Promise<{message: string, customersCreated: number, invoicesCreated: number}>}
   */
  async initializeDatabase() {
    const response = await fetch(`${API_BASE_URL}/Database/initialize`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
    });
    return handleResponse(response);
  },

  /**
   * Listado de facturas para el resumen.
   * @returns {Promise<Array>} array de InvoiceSummaryDto.
   */
  async getInvoicesSummary() {
    const response = await fetch(`${API_BASE_URL}/Invoices`, {
      method: 'GET',
      headers: { 'Accept': 'application/json' },
    });
    return handleResponse(response);
  },

  /**
   * Dispara el envío de recordatorios pendientes.
   * @returns {Promise<{processedCount: number, details: Array}>}
   */
  async processReminders() {
    const response = await fetch(`${API_BASE_URL}/Invoices/process-reminders`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
    });
    return handleResponse(response);
  },

  /**
   * Buzón contador de recordatorios por cliente.
   * @returns {Promise<Array>} array de InboxSummaryDto.
   */
  async getInboxes() {
    const response = await fetch(`${API_BASE_URL}/Invoices/inbox`, {
      method: 'GET',
      headers: { 'Accept': 'application/json' },
    });
    return handleResponse(response);
  },
};