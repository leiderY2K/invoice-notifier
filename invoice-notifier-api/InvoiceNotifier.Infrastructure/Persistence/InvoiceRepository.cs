using System;
using System.Collections.Generic;
using System.Text;

using InvoiceNotifier.Domain.Entities;
using InvoiceNotifier.Domain.Ports;
using MongoDB.Driver;

namespace InvoiceNotifier.Infrastructure.Persistence;

/// <summary>Implementación MongoDB del repositorio de facturas.</summary>
public class InvoiceRepository : IInvoiceRepository
{
    private readonly IMongoCollection<InvoiceDocument> _collection;

    public InvoiceRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<InvoiceDocument>("invoices");
    }

    /// <summary>Facturas cuyo estado es primer o segundo recordatorio.</summary>
    public async Task<List<Invoice>> GetPendingRemindersAsync(CancellationToken cancellationToken = default)
    {
        var filter = Builders<InvoiceDocument>.Filter.In(
            i => i.Status,
            new[] { InvoiceStatuses.FirstReminder, InvoiceStatuses.SecondReminder });

        var docs = await _collection.Find(filter).ToListAsync(cancellationToken);
        return docs.Select(d => d.ToDomain()).ToList();
    }

    /// <summary>Todas las facturas, ordenadas por número.</summary>
    public async Task<List<Invoice>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var docs = await _collection.Find(_ => true)
            .SortBy(i => i.InvoiceNumber)
            .ToListAsync(cancellationToken);

        return docs.Select(d => d.ToDomain()).ToList();
    }

    /// <summary>Reemplaza la factura por su Id, dentro de la sesión si se indica.</summary>
    public async Task UpdateAsync(Invoice invoice, IUnitOfWorkSession? session = null, CancellationToken cancellationToken = default)
    {
        var doc = InvoiceDocument.FromDomain(invoice);
        var filter = Builders<InvoiceDocument>.Filter.Eq(i => i.Id, doc.Id);

        if (session is MongoUnitOfWorkSession mongoSession)
            await _collection.ReplaceOneAsync(mongoSession.Handle, filter, doc, cancellationToken: cancellationToken);
        else
            await _collection.ReplaceOneAsync(filter, doc, cancellationToken: cancellationToken);
    }
}