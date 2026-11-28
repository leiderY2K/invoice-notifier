using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceNotifier.Domain.Ports;

/// <summary>
/// Coordina el inicio de transacciones. En MongoDB usa una sesión con transacción
/// solo si el clúster es Replica Set; en caso contrario opera sin transacción.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>Abre una sesión de trabajo (transaccional si el motor lo soporta).</summary>
    Task<IUnitOfWorkSession> BeginTransactionAsync(CancellationToken cancellationToken = default);
}