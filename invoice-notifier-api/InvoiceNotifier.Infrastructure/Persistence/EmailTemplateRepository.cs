using InvoiceNotifier.Domain.Entities;
using InvoiceNotifier.Domain.Ports;
using InvoiceNotifier.Infrastructure.Persistence.Documents;
using MongoDB.Driver;

namespace InvoiceNotifier.Infrastructure.Persistence;

/// <summary>Implementación MongoDB del repositorio de plantillas de correo.</summary>
public class EmailTemplateRepository : IEmailTemplateRepository
{
    private readonly IMongoCollection<EmailTemplateDocument> _collection;

    public EmailTemplateRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<EmailTemplateDocument>("email_templates");
    }

    /// <summary>Busca una plantilla por su código único.</summary>
    public async Task<EmailTemplate?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        var doc = await _collection
            .Find(x => x.Code == code)
            .FirstOrDefaultAsync(cancellationToken);

        if (doc is null)
            return null;

        return new EmailTemplate(
            doc.Id,
            doc.Code,
            doc.Name,
            doc.SubjectTemplate,
            doc.HtmlBodyTemplate,
            doc.UpdatedAtUtc);
    }
}