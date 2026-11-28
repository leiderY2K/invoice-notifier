using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceNotifier.Domain.Ports;

public enum NotificationChannelType
{
    Email,
    Sms
}

/// <summary>
/// Datos de un envío de notificación. RecipientAddress es el correo o el teléfono (+57...).
/// </summary>
public record NotificationRequest(
    string RecipientAddress,
    string RecipientName,
    string Subject,
    string Body,
    bool IsHtml = true
);

/// <summary>
/// Resultado del envío. ProviderMessageId identifica el mensaje en el proveedor;
/// los envíos fallidos devuelven IsSuccess=false sin lanzar excepción.
/// </summary>
public record NotificationSendResult(
    bool IsSuccess,
    string? ProviderMessageId = null,
    string? ErrorMessage = null
);

/// <summary>
/// Canal por el que se envía la notificación (SMTP, Resend, SMS, etc.).
/// </summary>
public interface INotificationChannel
{
    NotificationChannelType ChannelType { get; }

    /// <summary>Envía la notificación y devuelve el resultado.</summary>
    Task<NotificationSendResult> SendAsync(
        NotificationRequest request,
        CancellationToken cancellationToken = default);
}