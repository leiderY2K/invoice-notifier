using InvoiceNotifier.Domain.Ports;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;
using MimeKit.Text;
using InvoiceNotifier.Infrastructure.Notifications;
using Microsoft.Extensions.Options;

namespace InvoiceNotifier.Infrastructure.Notifications.Email;

/// <summary>
/// Envía notificaciones por SMTP. Si no hay host/usuario configurado, simula el
/// envío (éxito con identificador SIM-SMTP) y lo registra en el log.
/// </summary>
public class SmtpNotificationChannel : INotificationChannel
{
    private readonly SmtpSettings _settings;
    private readonly ILogger<SmtpNotificationChannel> _logger;

    public NotificationChannelType ChannelType => NotificationChannelType.Email;

    public SmtpNotificationChannel(
        IOptions<SmtpSettings> settings,
        ILogger<SmtpNotificationChannel> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    /// <summary>
    /// Envía el correo por SMTP. Los errores se capturan y devuelven un resultado
    /// con IsSuccess=false en lugar de propagarse.
    /// </summary>
    public async Task<NotificationSendResult> SendAsync(
        NotificationRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_settings.Host) || string.IsNullOrWhiteSpace(_settings.Username))
        {
            var simulatedId = $"SIM-SMTP-{Guid.NewGuid():N}"[..21].ToUpperInvariant();
            _logger.LogInformation(
                "[SMTP SIMULADO] Para: {Recipient} | Asunto: {Subject} | ID: {Id}",
                request.RecipientAddress, request.Subject, simulatedId);

            return new NotificationSendResult(IsSuccess: true, ProviderMessageId: simulatedId);
        }

        try
        {
            var mimeMessage = new MimeMessage();
            mimeMessage.From.Add(new MailboxAddress(_settings.SenderName, _settings.Username));
            mimeMessage.To.Add(new MailboxAddress(request.RecipientName, request.RecipientAddress));
            mimeMessage.Subject = request.Subject;

            var bodyBuilder = new BodyBuilder();
            if (request.IsHtml)
                bodyBuilder.HtmlBody = request.Body;
            else
                bodyBuilder.TextBody = request.Body;

            mimeMessage.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            var socketOptions = _settings.EnableSsl
                ? SecureSocketOptions.StartTls
                : SecureSocketOptions.Auto;

            await client.ConnectAsync(_settings.Host, _settings.Port, socketOptions, cancellationToken);
            await client.AuthenticateAsync(_settings.Username, _settings.Password, cancellationToken);
            await client.SendAsync(mimeMessage, cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);

            var messageId = $"SMTP-{Guid.NewGuid():N}"[..21].ToUpperInvariant();
            return new NotificationSendResult(IsSuccess: true, ProviderMessageId: messageId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error enviando correo SMTP a {Recipient}", request.RecipientAddress);
            return new NotificationSendResult(IsSuccess: false, ErrorMessage: ex.Message);
        }
    }
}