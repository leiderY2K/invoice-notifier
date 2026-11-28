using System;
using System.Collections.Generic;
using System.Text;
using InvoiceNotifier.Domain.Entities;
using InvoiceNotifier.Domain.Ports;
using MongoDB.Driver;

namespace InvoiceNotifier.Infrastructure.Persistence;

/// <summary>Implementación MongoDB del repositorio de clientes.</summary>
public class CustomerRepository : ICustomerRepository
{
    private readonly IMongoCollection<CustomerDocument> _collection;

    public CustomerRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<CustomerDocument>("customers");
    }

    /// <summary>Busca un cliente por NIT o cédula.</summary>
    public async Task<Customer?> GetByTaxIdAsync(string taxId, CancellationToken cancellationToken = default)
    {
        var doc = await _collection.Find(c => c.TaxId == taxId).FirstOrDefaultAsync(cancellationToken);
        return doc?.ToDomain();
    }

    public async Task<List<Customer>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var docs = await _collection.Find(_ => true).ToListAsync(cancellationToken);
        return docs.Select(d => d.ToDomain()).ToList();
    }

    /// <summary>Reemplaza el cliente por su Id, dentro de la sesión si se indica.</summary>
    public async Task UpdateAsync(Customer customer, IUnitOfWorkSession? session = null, CancellationToken cancellationToken = default)
    {
        var doc = CustomerDocument.FromDomain(customer);
        var filter = Builders<CustomerDocument>.Filter.Eq(c => c.Id, doc.Id);

        if (session is MongoUnitOfWorkSession mongoSession)
            await _collection.ReplaceOneAsync(mongoSession.Handle, filter, doc, cancellationToken: cancellationToken);
        else
            await _collection.ReplaceOneAsync(filter, doc, cancellationToken: cancellationToken);
    }
}