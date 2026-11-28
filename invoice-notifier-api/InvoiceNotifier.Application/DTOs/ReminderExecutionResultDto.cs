using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceNotifier.Application.DTOs;

/// <summary>Resultado de procesar el recordatorio de una factura (un envío confirmado).</summary>
public record ReminderExecutionResultDto(
    string InvoiceNumber,
    string CustomerTaxId,
    string CustomerName,
    string RecipientEmail,
    string PreviousStatus,
    string NewStatus,
    bool CustomerDeactivated,
    int TotalRemindersInCustomerInbox,
    DateTime ProcessedAtUtc
);