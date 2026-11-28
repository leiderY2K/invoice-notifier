using System;
using System.Collections.Generic;
using System.Text;
using InvoiceNotifier.Domain.Entities;
using InvoiceNotifier.Domain.Ports;
using MongoDB.Driver;

namespace InvoiceNotifier.Infrastructure.Persistence;

/// <summary>Implementación MongoDB del repositorio de buzones de notificación.</summary>
public class NotificationInboxRepository : INotificationInboxRepository
{
    private readonly IMongoCollection<NotificationInboxDocument> _collection;

    public NotificationInboxRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<NotificationInboxDocument>("notification_inboxes");
    }

    /// <summary>Devuelve el buzón del cliente o crea uno nuevo (sin persistir aún).</summary>
    public async Task<NotificationInbox> GetOrCreateByCustomerAsync(
        string customerTaxId,
        string customerName,
        string recipientEmail,
        IUnitOfWorkSession? session = null,
        CancellationToken cancellationToken = default)
    {
        var filter = Builders<NotificationInboxDocument>.Filter.Eq(b => b.CustomerTaxId, customerTaxId);

        var existing = session is MongoUnitOfWorkSession mongoSession
            ? await _collection.Find(mongoSession.Handle, filter).FirstOrDefaultAsync(cancellationToken)
            : await _collection.Find(filter).FirstOrDefaultAsync(cancellationToken);

        if (existing is not null)
            return existing.ToDomain();

        return new NotificationInbox(customerTaxId, customerName, recipientEmail);
    }

    /// <summary>Inserta o reemplaza el buzón por NIT (upsert).</summary>
    public async Task UpsertAsync(
        NotificationInbox inbox,
        IUnitOfWorkSession? session = null,
        CancellationToken cancellationToken = default)
    {
        var doc = NotificationInboxDocument.FromDomain(inbox);
        var filter = Builders<NotificationInboxDocument>.Filter.Eq(b => b.CustomerTaxId, doc.CustomerTaxId);
        var options = new ReplaceOptions { IsUpsert = true };

        if (session is MongoUnitOfWorkSession mongoSession)
            await _collection.ReplaceOneAsync(mongoSession.Handle, filter, doc, options, cancellationToken);
        else
            await _collection.ReplaceOneAsync(filter, doc, options, cancellationToken);
    }

    /// <summary>Todos los buzones, ordenados por mayor total de recordatorios.</summary>
    public async Task<List<NotificationInbox>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var docs = await _collection.Find(_ => true)
            .SortByDescending(b => b.TotalRemindersSent)
            .ToListAsync(cancellationToken);

        return docs.Select(d => d.ToDomain()).ToList();
    }
}