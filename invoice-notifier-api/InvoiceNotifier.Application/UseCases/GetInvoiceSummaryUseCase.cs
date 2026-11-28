using System;
using System.Collections.Generic;
using System.Text;
using InvoiceNotifier.Application.DTOs;
using InvoiceNotifier.Domain.Ports;

namespace InvoiceNotifier.Application.UseCases;

/// <summary>
/// Expone los resúmenes para la interfaz: listado de facturas y buzones de
/// notificación con su historial.
/// </summary>
public class GetInvoicesSummaryUseCase
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly INotificationInboxRepository _inboxRepository;

    public GetInvoicesSummaryUseCase(
        IInvoiceRepository invoiceRepository,
        INotificationInboxRepository inboxRepository)
    {
        _invoiceRepository = invoiceRepository;
        _inboxRepository = inboxRepository;
    }

    /// <summary>Todas las facturas mapeadas a DTO de resumen.</summary>
    public async Task<List<InvoiceSummaryDto>> GetAllInvoicesAsync(CancellationToken cancellationToken = default)
    {
        var invoices = await _invoiceRepository.GetAllAsync(cancellationToken);

        return invoices
            .Select(i => new InvoiceSummaryDto(
                Id: i.Id,
                InvoiceNumber: i.InvoiceNumber,
                PolicyNumber: i.PolicyNumber,
                CustomerTaxId: i.CustomerTaxId,
                CustomerName: i.CustomerName,
                CustomerEmail: i.CustomerEmail,
                IssueDate: i.IssueDate,
                Description: i.Description,
                Subtotal: i.Subtotal,
                TaxAmount: i.TaxAmount,
                TotalAmount: i.TotalAmount,
                Status: i.Status,
                ReminderCount: i.ReminderCount,
                LastNotifiedAtUtc: i.LastNotifiedAtUtc
            ))
            .ToList();
    }

    /// <summary>Buzones por cliente con su historial de notificaciones.</summary>
    public async Task<List<InboxSummaryDto>> GetAllInboxesAsync(CancellationToken cancellationToken = default)
    {
        var inboxes = await _inboxRepository.GetAllAsync(cancellationToken);

        return inboxes
            .Select(b => new InboxSummaryDto(
                CustomerTaxId: b.CustomerTaxId,
                CustomerName: b.CustomerName,
                RecipientEmail: b.RecipientEmail,
                TotalRemindersSent: b.TotalRemindersSent,
                History: b.Entries
                    .Select(e => new InboxLogItemDto(
                        InvoiceNumber: e.InvoiceNumber,
                        PreviousStatus: e.PreviousStatus,
                        AppliedStatus: e.AppliedStatus,
                        Subject: e.Subject,
                        ProviderMessageId: e.ProviderMessageId,
                        ConfirmedAtUtc: e.ConfirmedAtUtc
                    ))
                    .ToList()
            ))
            .ToList();
    }
}