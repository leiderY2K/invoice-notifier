using System;
using System.Collections.Generic;
using System.Text;
using InvoiceNotifier.Domain.Ports;
using MongoDB.Driver;

namespace InvoiceNotifier.Infrastructure.Persistence;

/// <summary>
/// Unidad de trabajo sobre MongoDB. Inicia una transacción solo si el clúster es
/// Replica Set; en caso contrario usa la sesión sin transacción.
/// </summary>
public sealed class MongoUnitOfWork : IUnitOfWork
{
    private readonly IMongoClient _client;

    public MongoUnitOfWork(IMongoClient client) => _client = client;

    public async Task<IUnitOfWorkSession> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        var session = await _client.StartSessionAsync(cancellationToken: cancellationToken);
        bool transactionStarted = false;

        try
        {
            session.StartTransaction();
            transactionStarted = true;
        }
        catch (NotSupportedException)
        {
            // Fallback seguro si MongoDB local no está configurado como Replica Set
            transactionStarted = false;
        }

        return new MongoUnitOfWorkSession(session, transactionStarted);
    }
}

internal sealed class MongoUnitOfWorkSession : IUnitOfWorkSession
{
    public IClientSessionHandle Handle { get; }
    private readonly bool _hasActiveTransaction;

    public MongoUnitOfWorkSession(IClientSessionHandle handle, bool hasActiveTransaction)
    {
        Handle = handle;
        _hasActiveTransaction = hasActiveTransaction;
    }

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        if (_hasActiveTransaction)
            await Handle.CommitTransactionAsync(cancellationToken);
    }

    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        if (_hasActiveTransaction && Handle.IsInTransaction)
            await Handle.AbortTransactionAsync(cancellationToken);
    }

    public ValueTask DisposeAsync()
    {
        Handle.Dispose();
        return ValueTask.CompletedTask;
    }
}