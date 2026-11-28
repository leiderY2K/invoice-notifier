using System.Globalization;
using InvoiceNotifier.Application.DTOs;
using InvoiceNotifier.Domain.Entities;
using InvoiceNotifier.Domain.Ports;

namespace InvoiceNotifier.Application.UseCases;

/// <summary>
/// Procesa las facturas en primer/segundo recordatorio: renderiza la plantilla,
/// envía el correo y, solo si el envío se confirma, avanza el estado de la
/// factura, registra la notificación en el buzón y desactiva al cliente si
/// corresponde.
/// </summary>
public class ProcessRemindersUseCase
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly INotificationInboxRepository _inboxRepository;
    private readonly INotificationChannel _notificationChannel;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailTemplateRepository _emailTemplateRepository;

    public ProcessRemindersUseCase(
        IInvoiceRepository invoiceRepository,
        ICustomerRepository customerRepository,
        INotificationInboxRepository inboxRepository,
        INotificationChannel notificationChannel,
        IUnitOfWork unitOfWork,
        IEmailTemplateRepository emailTemplateRepository)
    {
        _invoiceRepository = invoiceRepository;
        _customerRepository = customerRepository;
        _inboxRepository = inboxRepository;
        _notificationChannel = notificationChannel;
        _unitOfWork = unitOfWork;
        _emailTemplateRepository = emailTemplateRepository;
    }

    /// <summary>
    /// Ejecuta el flujo completo y devuelve un resultado por cada envío confirmado.
    /// Lanza si la plantilla INVOICE_REMINDER no existe en la base.
    /// </summary>
    public async Task<List<ReminderExecutionResultDto>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        var pendingInvoices = await _invoiceRepository.GetPendingRemindersAsync(cancellationToken);
        var results = new List<ReminderExecutionResultDto>();

        // Consultamos la plantilla una sola vez antes del bucle para no golpear MongoDB por cada factura
        var template = await _emailTemplateRepository.GetByCodeAsync("INVOICE_REMINDER", cancellationToken);

        if (template is null)
            throw new InvalidOperationException(
                "No se encontró la plantilla de correo 'INVOICE_REMINDER' en MongoDB. " +
                "Inicializa la base de datos (POST /api/Database/initialize) antes de procesar recordatorios.");

        foreach (var invoice in pendingInvoices)
        {
            if (!invoice.RequiresReminderNotification())
                continue;

            // Datos dinámicos según el estado de la factura
            var (statusLabel, introMessage, headerStart, headerEnd, headerSubtitle, badgeBg, badgeColor) = invoice.Status switch
            {
                "primerrecordatorio" => (
                    "Primer Recordatorio de Pago",
                    "Queremos informarte que tienes una factura pendiente de pago. Agradecemos gestionarla a la brevedad.",
                    "#1e3a8a", "#2563eb", "#bfdbfe", // Encabezado azul
                    "#dbeafe", "#1d4ed8"),
                "segundorecordatorio" => (
                    "Segundo Recordatorio de Pago",
                    "Este es tu segundo y último aviso antes de proceder con la suspensión temporal del servicio por mora.",
                    "#b45309", "#f59e0b", "#fef3c7", // Encabezado ámbar
                    "#fef3c7", "#b45309"),
                _ => throw new InvalidOperationException($"Invoice status '{invoice.Status}' is not eligible for reminder notification.")
            };

            var customerDisplayName = string.IsNullOrWhiteSpace(invoice.CustomerName)
                ? invoice.CustomerEmail
                : invoice.CustomerName;

            var placeholders = new Dictionary<string, string>
            {
                ["Title"] = statusLabel,
                ["CustomerName"] = customerDisplayName,
                ["IntroMessage"] = introMessage,
                ["InvoiceNumber"] = invoice.InvoiceNumber,
                ["StatusLabel"] = statusLabel,
                ["HeaderStart"] = headerStart,
                ["HeaderEnd"] = headerEnd,
                ["HeaderSubtitle"] = headerSubtitle,
                ["BadgeBg"] = badgeBg,
                ["BadgeColor"] = badgeColor,
                ["Amount"] = invoice.TotalAmount.ToString("C2", CultureInfo.GetCultureInfo("es-CO"))
            };

            var (subject, htmlBody) = template.Render(placeholders);

            // 1. Enviar notificación mediante el adaptador configurado (SMTP, Resend, SMS, etc.)
            var request = new NotificationRequest(
                RecipientAddress: invoice.CustomerEmail,
                RecipientName: customerDisplayName,
                Subject: subject,
                Body: htmlBody,
                IsHtml: true
            );

            var sendResult = await _notificationChannel.SendAsync(request, cancellationToken);

            // Solo mutamos estado y contamos en el buzón si el envío fue confirmado
            if (!sendResult.IsSuccess)
                continue;

            var nowUtc = DateTime.UtcNow;
            string previousStatus = invoice.Status;

            await using var session = await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                invoice.AdvanceStatusAfterNotificationConfirmed(nowUtc);

                var inbox = await _inboxRepository.GetOrCreateByCustomerAsync(
                    invoice.CustomerTaxId,
                    invoice.CustomerName,
                    invoice.CustomerEmail,
                    session,
                    cancellationToken);

                inbox.RegisterConfirmedNotification(
                    invoice.InvoiceNumber,
                    previousStatus,
                    invoice.Status,
                    subject,
                    sendResult.ProviderMessageId ?? "N/A",
                    nowUtc);

                await _invoiceRepository.UpdateAsync(invoice, session, cancellationToken);
                await _inboxRepository.UpsertAsync(inbox, session, cancellationToken);

                bool customerDeactivated = false;
                if (invoice.Status == InvoiceStatuses.Deactivated)
                {
                    var customer = await _customerRepository.GetByTaxIdAsync(invoice.CustomerTaxId, cancellationToken);
                    if (customer is not null && customer.IsActive)
                    {
                        customer.Deactivate();
                        await _customerRepository.UpdateAsync(customer, session, cancellationToken);
                        customerDeactivated = true;
                    }
                }

                await session.CommitAsync(cancellationToken);

                results.Add(new ReminderExecutionResultDto(
                    InvoiceNumber: invoice.InvoiceNumber,
                    CustomerTaxId: invoice.CustomerTaxId,
                    CustomerName: invoice.CustomerName,
                    RecipientEmail: invoice.CustomerEmail,
                    PreviousStatus: previousStatus,
                    NewStatus: invoice.Status,
                    CustomerDeactivated: customerDeactivated,
                    TotalRemindersInCustomerInbox: inbox.TotalRemindersSent,
                    ProcessedAtUtc: nowUtc
                ));
            }
            catch
            {
                await session.RollbackAsync(cancellationToken);
                throw;
            }
        }

        return results;
    }
}
