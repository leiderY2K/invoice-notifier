namespace InvoiceNotifier.Domain.Entities;

/// <summary>
/// Plantilla de correo con placeholders del tipo {"{{Key}}"}. Render combina el
/// asunto y el cuerpo con los valores provistos.
/// </summary>
public class EmailTemplate
{
    public string Id { get; private set; }
    public string Code { get; private set; }
    public string Name { get; private set; }
    public string SubjectTemplate { get; private set; }
    public string HtmlBodyTemplate { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    public EmailTemplate(
        string id,
        string code,
        string name,
        string subjectTemplate,
        string htmlBodyTemplate,
        DateTime updatedAtUtc)
    {
        Id = id;
        Code = code;
        Name = name;
        SubjectTemplate = subjectTemplate;
        HtmlBodyTemplate = htmlBodyTemplate;
        UpdatedAtUtc = updatedAtUtc;
    }

    /// <summary>
    /// Sustituye los placeholders {"{{Key}}"} por sus valores (ignorando
    /// mayúsculas/minúsculas) en asunto y cuerpo. Los tokens desconocidos quedan tal cual.
    /// </summary>
    public (string Subject, string HtmlBody) Render(IReadOnlyDictionary<string, string> placeholders)
    {
        var subject = SubjectTemplate;
        var html = HtmlBodyTemplate;

        foreach (var (key, value) in placeholders)
        {
            var token = $"{{{{{key}}}}}"; // Reemplaza {{Key}}
            subject = subject.Replace(token, value, StringComparison.OrdinalIgnoreCase);
            html = html.Replace(token, value, StringComparison.OrdinalIgnoreCase);
        }

        return (subject, html);
    }
}