using System;
using System.Collections.Generic;
using System.Text;

using InvoiceNotifier.Domain.Entities;

namespace InvoiceNotifier.Domain.Ports;

/// <summary>Acceso al buzón contador de notificaciones por cliente.</summary>
public interface INotificationInboxRepository
{
    /// <summary>Devuelve el buzón existente del cliente o crea uno nuevo en memoria.</summary>
    Task<NotificationInbox> GetOrCreateByCustomerAsync(
        string customerTaxId,
        string customerName,
        string recipientEmail,
        IUnitOfWorkSession? session = null,
        CancellationToken cancellationToken = default);

    /// <summary>Inserta o reemplaza el buzón (upsert).</summary>
    Task UpsertAsync(
        NotificationInbox inbox,
        IUnitOfWorkSession? session = null,
        CancellationToken cancellationToken = default);

    /// <summary>Todos los buzones, ordenados por mayor cantidad de recordatorios.</summary>
    Task<List<NotificationInbox>> GetAllAsync(CancellationToken cancellationToken = default);
}