using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace InvoiceNotifier.Infrastructure.Persistence.Documents;

/// <summary>Documento MongoDB de la plantilla de correo (campos en snake_case).</summary>
public class EmailTemplateDocument
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    [BsonElement("code")]
    public string Code { get; set; } = string.Empty;

    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;

    [BsonElement("subjectTemplate")]
    public string SubjectTemplate { get; set; } = string.Empty;

    [BsonElement("htmlBodyTemplate")]
    public string HtmlBodyTemplate { get; set; } = string.Empty;

    [BsonElement("updatedAtUtc")]
    public DateTime UpdatedAtUtc { get; set; }
}