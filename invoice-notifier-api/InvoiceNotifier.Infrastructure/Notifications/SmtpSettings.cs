namespace InvoiceNotifier.Infrastructure.Notifications;

/// <summary>Configuración SMTP inyectada desde appsettings.json o secretos.</summary>
public class SmtpSettings
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public string SenderName { get; set; } = "Invoice Notifier";
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool EnableSsl { get; set; } = true;
}