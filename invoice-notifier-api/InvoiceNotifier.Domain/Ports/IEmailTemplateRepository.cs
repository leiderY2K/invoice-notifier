using InvoiceNotifier.Domain.Entities;

namespace InvoiceNotifier.Domain.Ports;

/// <summary>Acceso a las plantillas de correo.</summary>
public interface IEmailTemplateRepository
{
    /// <summary>Busca una plantilla por su código único; devuelve null si no existe.</summary>
    Task<EmailTemplate?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
}