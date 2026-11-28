using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceNotifier.Domain.Entities;

/// <summary>
/// Estados posibles de una factura. El flujo de recordatorios avanza
/// primerrecordatorio → segundorecordatorio → desactivado.
/// </summary>
public static class InvoiceStatuses
{
    public const string FirstReminder = "primerrecordatorio";
    public const string SecondReminder = "segundorecordatorio";
    public const string Deactivated = "desactivado";
    public const string Paid = "pagada";
}

/// <summary>
/// Factura sujeta a recordatorios de pago. Almacena datos del cliente, montos y
/// estado, y encapsula la transición de estados tras confirmar una notificación.
/// </summary>
public class Invoice
{
    public string Id { get; private set; } = string.Empty;
    public string InvoiceNumber { get; private set; } = string.Empty;
    public string PolicyNumber { get; private set; } = string.Empty;
    public string CustomerTaxId { get; private set; } = string.Empty;
    public string CustomerName { get; private set; } = string.Empty;
    public string CustomerEmail { get; private set; } = string.Empty;
    public DateTime IssueDate { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public decimal Subtotal { get; private set; }
    public decimal TaxAmount { get; private set; } // IVA
    public decimal TotalAmount { get; private set; }
    public string Status { get; private set; } = string.Empty;
    public int ReminderCount { get; private set; }
    public DateTime? LastNotifiedAtUtc { get; private set; }

    public Invoice(
        string invoiceNumber,
        string policyNumber,
        string customerTaxId,
        string customerName,
        string customerEmail,
        DateTime issueDate,
        string description,
        decimal subtotal,
        decimal taxAmount,
        decimal totalAmount,
        string status,
        int reminderCount = 0,
        DateTime? lastNotifiedAtUtc = null,
        string id = "")
    {
        if (string.IsNullOrWhiteSpace(invoiceNumber))
            throw new ArgumentException("InvoiceNumber is required.", nameof(invoiceNumber));

        Id = id;
        InvoiceNumber = invoiceNumber;
        PolicyNumber = policyNumber;
        CustomerTaxId = customerTaxId;
        CustomerName = customerName;
        CustomerEmail = customerEmail;
        IssueDate = issueDate;
        Description = description;
        Subtotal = subtotal;
        TaxAmount = taxAmount;
        TotalAmount = totalAmount;
        Status = status;
        ReminderCount = reminderCount;
        LastNotifiedAtUtc = lastNotifiedAtUtc;
    }

    /// <summary>
    /// Indica si la factura se encuentra en un estado que requiere recordatorio
    /// (primer o segundo).
    /// </summary>
    public bool RequiresReminderNotification() =>
        Status is InvoiceStatuses.FirstReminder or InvoiceStatuses.SecondReminder;

    /// <summary>
    /// Avanza al siguiente estado tras un envío confirmado: primer → segundo
    /// recordatorio, segundo → desactivado. Incrementa ReminderCount y registra
    /// la fecha de la última notificación.
    /// </summary>
    public void AdvanceStatusAfterNotificationConfirmed(DateTime notifiedAtUtc)
    {
        Status = Status switch
        {
            InvoiceStatuses.FirstReminder => InvoiceStatuses.SecondReminder,
            InvoiceStatuses.SecondReminder => InvoiceStatuses.Deactivated,
            _ => throw new InvalidOperationException($"Cannot advance invoice status from '{Status}'.")
        };

        ReminderCount++;
        LastNotifiedAtUtc = notifiedAtUtc;
    }
}
