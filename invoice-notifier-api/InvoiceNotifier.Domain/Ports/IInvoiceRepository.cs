using System;
using System.Collections.Generic;
using System.Text;

using InvoiceNotifier.Domain.Entities;

namespace InvoiceNotifier.Domain.Ports;

/// <summary>
/// Acceso a las facturas persistidas. Expone solo lo que los casos de uso necesitan.
/// </summary>
public interface IInvoiceRepository
{
    /// <summary>Facturas en primer o segundo recordatorio, pendientes de notificación.</summary>
    Task<List<Invoice>> GetPendingRemindersAsync(CancellationToken cancellationToken = default);

    /// <summary>Todas las facturas, para el panel de resumen.</summary>
    Task<List<Invoice>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Persiste una factura. Si se pasa <paramref name="session"/>, participa de su transacción.</summary>
    Task UpdateAsync(Invoice invoice, IUnitOfWorkSession? session = null, CancellationToken cancellationToken = default);
}