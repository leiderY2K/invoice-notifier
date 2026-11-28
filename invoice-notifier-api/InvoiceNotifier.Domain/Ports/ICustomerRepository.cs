using System;
using System.Collections.Generic;
using System.Text;

using InvoiceNotifier.Domain.Entities;

namespace InvoiceNotifier.Domain.Ports;

/// <summary>Acceso a los clientes persistidos.</summary>
public interface ICustomerRepository
{
    /// <summary>Busca un cliente por NIT o cédula; devuelve null si no existe.</summary>
    Task<Customer?> GetByTaxIdAsync(string taxId, CancellationToken cancellationToken = default);

    /// <summary>Todos los clientes.</summary>
    Task<List<Customer>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Persiste un cliente, opcionalmente dentro de una transacción.</summary>
    Task UpdateAsync(Customer customer, IUnitOfWorkSession? session = null, CancellationToken cancellationToken = default);
}