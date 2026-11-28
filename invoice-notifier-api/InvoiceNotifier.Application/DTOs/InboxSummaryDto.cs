using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceNotifier.Application.DTOs;

/// <summary>Entrada individual del historial de notificaciones de un cliente.</summary>
public record InboxLogItemDto(
    string InvoiceNumber,
    string PreviousStatus,
    string AppliedStatus,
    string Subject,
    string ProviderMessageId,
    DateTime ConfirmedAtUtc
);

/// <summary>Buzón contador de un cliente: total de recordatorios e historial.</summary>
public record InboxSummaryDto(
    string CustomerTaxId,
    string CustomerName,
    string RecipientEmail,
    int TotalRemindersSent,
    IReadOnlyCollection<InboxLogItemDto> History
);