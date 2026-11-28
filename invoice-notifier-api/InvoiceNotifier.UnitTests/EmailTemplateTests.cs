using InvoiceNotifier.Domain.Entities;
using Xunit;

namespace InvoiceNotifier.UnitTests;

/// <summary>Pruebas del rellenado de placeholders en EmailTemplate.Render.</summary>
public class EmailTemplateTests
{
    [Fact]
    public void Render_ReplacesPlaceholdersInSubjectAndBody()
    {
        var template = new EmailTemplate(
            id: "tpl-1",
            code: "INVOICE_REMINDER",
            name: "Recordatorio",
            subjectTemplate: "{{StatusLabel}} - Factura #{{InvoiceNumber}}",
            htmlBodyTemplate: "<h1>{{CustomerName}}</h1><p>{{Amount}}</p>",
            updatedAtUtc: DateTime.UtcNow);

        var placeholders = new Dictionary<string, string>
        {
            ["StatusLabel"] = "Segundo Recordatorio",
            ["InvoiceNumber"] = "C2530269",
            ["CustomerName"] = "ARISTA INFRAESTRUCTURA SAS",
            ["Amount"] = "$90.010"
        };

        var (subject, html) = template.Render(placeholders);

        Assert.Equal("Segundo Recordatorio - Factura #C2530269", subject);
        Assert.Equal("<h1>ARISTA INFRAESTRUCTURA SAS</h1><p>$90.010</p>", html);
    }

    [Fact]
    public void Render_ReplacesPlaceholdersCaseInsensitively()
    {
        var template = new EmailTemplate(
            id: "tpl-1",
            code: "X",
            name: "X",
            subjectTemplate: "{{statuslabel}}",
            htmlBodyTemplate: "{{customername}}",
            updatedAtUtc: DateTime.UtcNow);

        var (subject, html) = template.Render(new Dictionary<string, string>
        {
            ["StatusLabel"] = "Aviso",
            ["CustomerName"] = "Cliente"
        });

        Assert.Equal("Aviso", subject);
        Assert.Equal("Cliente", html);
    }

    [Fact]
    public void Render_LeavesUnknownTokensUntouched()
    {
        var template = new EmailTemplate(
            id: "tpl-1",
            code: "X",
            name: "X",
            subjectTemplate: "Hola {{MissingToken}}",
            htmlBodyTemplate: "<p>{{MissingToken}}</p>",
            updatedAtUtc: DateTime.UtcNow);

        var (subject, html) = template.Render(new Dictionary<string, string>());

        Assert.Equal("Hola {{MissingToken}}", subject);
        Assert.Equal("<p>{{MissingToken}}</p>", html);
    }
}
