using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceNotifier.Application.DTOs;

/// <summary>Resumen de una factura para el panel de control.</summary>
public record InvoiceSummaryDto(
    string Id,
    string InvoiceNumber,
    string PolicyNumber,
    string CustomerTaxId,
    string CustomerName,
    string CustomerEmail,
    DateTime IssueDate,
    string Description,
    decimal Subtotal,
    decimal TaxAmount,
    decimal TotalAmount,
    string Status,
    int ReminderCount,
    DateTime? LastNotifiedAtUtc
);