using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceNotifier.Domain.Entities;

/// <summary>
/// Buzón contador de notificaciones de un cliente. Acumula el total de envíos
/// confirmados y el historial de transiciones.
/// </summary>
public class NotificationInbox
{
    public string Id { get; private set; } = string.Empty;
    public string CustomerTaxId { get; private set; } = string.Empty;
    public string CustomerName { get; private set; } = string.Empty;
    public string RecipientEmail { get; private set; } = string.Empty;
    public int TotalRemindersSent { get; private set; }

    private readonly List<NotificationLogEntry> _entries = new();
    public IReadOnlyCollection<NotificationLogEntry> Entries => _entries.AsReadOnly();

    public NotificationInbox(
        string customerTaxId,
        string customerName,
        string recipientEmail,
        int totalRemindersSent = 0,
        IEnumerable<NotificationLogEntry>? entries = null,
        string id = "")
    {
        if (string.IsNullOrWhiteSpace(customerTaxId))
            throw new ArgumentException("CustomerTaxId is required.", nameof(customerTaxId));

        Id = id;
        CustomerTaxId = customerTaxId;
        CustomerName = customerName;
        RecipientEmail = recipientEmail;
        TotalRemindersSent = totalRemindersSent;

        if (entries is not null)
        {
            _entries.AddRange(entries);
        }
    }

    /// <summary>
    /// Registra una notificación confirmada: incrementa el total y agrega la
    /// entrada al historial con la transición de estado aplicada.
    /// </summary>
    public void RegisterConfirmedNotification(
        string invoiceNumber,
        string previousStatus,
        string appliedStatus,
        string subject,
        string providerMessageId,
        DateTime confirmedAtUtc)
    {
        TotalRemindersSent++;
        _entries.Add(new NotificationLogEntry(
            InvoiceNumber: invoiceNumber,
            PreviousStatus: previousStatus,
            AppliedStatus: appliedStatus,
            Subject: subject,
            ProviderMessageId: providerMessageId,
            ConfirmedAtUtc: confirmedAtUtc
        ));
    }
}

public record NotificationLogEntry(
    string InvoiceNumber,
    string PreviousStatus,
    string AppliedStatus,
    string Subject,
    string ProviderMessageId,
    DateTime ConfirmedAtUtc
);