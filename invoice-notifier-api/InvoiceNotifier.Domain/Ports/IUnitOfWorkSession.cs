using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceNotifier.Domain.Ports;

/// <summary>
/// Sesión de trabajo transaccional. Debe liberarse con "await using".
/// </summary>
public interface IUnitOfWorkSession : IAsyncDisposable
{
    Task CommitAsync(CancellationToken cancellationToken = default);
    Task RollbackAsync(CancellationToken cancellationToken = default);
}