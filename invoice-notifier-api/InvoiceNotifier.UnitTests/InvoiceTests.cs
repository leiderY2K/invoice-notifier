using InvoiceNotifier.Domain.Entities;
using Xunit;

namespace InvoiceNotifier.UnitTests;

/// <summary>Pruebas de la máquina de estados y la elegibilidad de notificación de Invoice.</summary>
public class InvoiceTests
{
    [Fact]
    public void RequiresReminderNotification_WhenStatusIsFirstOrSecondReminder_ReturnsTrue()
    {
        var first = CreateInvoice(InvoiceStatuses.FirstReminder);
        var second = CreateInvoice(InvoiceStatuses.SecondReminder);
        var paid = CreateInvoice(InvoiceStatuses.Paid);
        var deactivated = CreateInvoice(InvoiceStatuses.Deactivated);

        Assert.True(first.RequiresReminderNotification());
        Assert.True(second.RequiresReminderNotification());
        Assert.False(paid.RequiresReminderNotification());
        Assert.False(deactivated.RequiresReminderNotification());
    }

    [Fact]
    public void AdvanceStatusAfterNotificationConfirmed_FromFirstReminder_TransitionsToSecondReminder()
    {
        var invoice = CreateInvoice(InvoiceStatuses.FirstReminder);
        var notifiedAt = DateTime.UtcNow;

        invoice.AdvanceStatusAfterNotificationConfirmed(notifiedAt);

        Assert.Equal(InvoiceStatuses.SecondReminder, invoice.Status);
        Assert.Equal(1, invoice.ReminderCount);
        Assert.Equal(notifiedAt, invoice.LastNotifiedAtUtc);
    }

    [Fact]
    public void AdvanceStatusAfterNotificationConfirmed_FromSecondReminder_TransitionsToDeactivated()
    {
        var invoice = CreateInvoice(InvoiceStatuses.SecondReminder);
        var notifiedAt = DateTime.UtcNow;

        invoice.AdvanceStatusAfterNotificationConfirmed(notifiedAt);

        Assert.Equal(InvoiceStatuses.Deactivated, invoice.Status);
        Assert.Equal(1, invoice.ReminderCount);
        Assert.Equal(notifiedAt, invoice.LastNotifiedAtUtc);
    }

    [Fact]
    public void AdvanceStatusAfterNotificationConfirmed_FromNonReminderStatus_Throws()
    {
        var invoice = CreateInvoice(InvoiceStatuses.Paid);

        Assert.Throws<InvalidOperationException>(
            () => invoice.AdvanceStatusAfterNotificationConfirmed(DateTime.UtcNow));
    }

    private static Invoice CreateInvoice(string status) =>
        new(
            invoiceNumber: "C-001",
            policyNumber: "POL-001",
            customerTaxId: "900123456",
            customerName: "Cliente Prueba",
            customerEmail: "cliente@correo.com",
            issueDate: DateTime.UtcNow.AddDays(-10),
            description: "Servicio",
            subtotal: 100m,
            taxAmount: 19m,
            totalAmount: 119m,
            status: status);
}
