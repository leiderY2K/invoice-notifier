using InvoiceNotifier.Domain.Entities;
using InvoiceNotifier.Infrastructure.Persistence;
using InvoiceNotifier.Infrastructure.Persistence.Documents;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceNotifier.Infrastructure.Seed;

/// <summary>
/// Seeder de un clic: elimina y recrea clientes, facturas y la plantilla de
/// correo para dejar la base en un estado conocido.
/// </summary>
public class MongoDbInitializer
{
    private readonly IMongoDatabase _database;

    public MongoDbInitializer(IMongoDatabase database)
    {
        _database = database;
    }

    /// <summary>
    /// Reinicia las colecciones y carga datos de ejemplo: 3 clientes, 4 facturas
    /// (incluida una ya pagada) y la plantilla INVOICE_REMINDER.
    /// </summary>
    public async Task<object> InitializeAsync(CancellationToken cancellationToken = default)
    {
        await _database.DropCollectionAsync("customers", cancellationToken);
        await _database.DropCollectionAsync("invoices", cancellationToken);
        await _database.DropCollectionAsync("notification_inboxes", cancellationToken);

        var customersCol = _database.GetCollection<CustomerDocument>("customers");
        var invoicesCol = _database.GetCollection<InvoiceDocument>("invoices");

        var customers = new List<Customer>
        {
            new("90170477", "ARISTA INFRAESTRUCTURA SAS", "leiderre@gmail.com", "CL 26 38 26 OF 1125", "MEDELLIN"),
            new("900451892-3", "CONSTRUCTORA ANDINA DEL SUR S.A.S.", "lachaverrac@udistrital.edu.co", "CR 15 93 47 OF 402", "BOGOTA"),
            new("890903938-8", "LOGISTICA INTEGRAL DEL PACIFICO S.A.", "pagos.pacifico@yopmail.com", "AV 6N 23 45", "CALI")
        };

        await customersCol.InsertManyAsync(
            customers.Select(CustomerDocument.FromDomain),
            cancellationToken: cancellationToken);

        var invoices = new List<Invoice>
        {
            // Cliente 1 -> primerrecordatorio
            new("C2530269", "2201326000004", "90170477", "ARISTA INFRAESTRUCTURA SAS", "leiderre@gmail.com",
                new DateTime(2026, 6, 17, 8, 0, 0, DateTimeKind.Utc),
                "CUMPLIMIENTO ENTIDADES ESTAT.", 75638.66m, 14371.34m, 90010.00m,
                InvoiceStatuses.FirstReminder),

            // Cliente 2 -> segundorecordatorio (pasará a desactivado)
            new("C2530270", "2201326000089", "900451892-3", "CONSTRUCTORA ANDINA DEL SUR S.A.S.", "lachaverrac@udistrital.edu.co",
                new DateTime(2026, 6, 10, 10, 30, 0, DateTimeKind.Utc),
                "CUMPLIMIENTO PARTICULARES", 150000.00m, 28500.00m, 178500.00m,
                InvoiceStatuses.SecondReminder),

            // Cliente 3 -> primerrecordatorio (pasará a segundorecordatorio)
            new("C2530271", "2201326000112", "890903938-8", "LOGISTICA INTEGRAL DEL PACIFICO S.A.", "pagos.pacifico@yopmail.com",
                new DateTime(2026, 6, 18, 14, 15, 0, DateTimeKind.Utc),
                "SERIEDAD DE LA OFERTA", 210000.00m, 39900.00m, 249900.00m,
                InvoiceStatuses.FirstReminder),

            // Factura ya pagada (control negativo: no debe notificarse)
            new("C2530265", "2201326000001", "90170477", "ARISTA INFRAESTRUCTURA SAS", "cartera.arista@yopmail.com",
                new DateTime(2026, 5, 15, 9, 0, 0, DateTimeKind.Utc),
                "RESPONSABILIDAD CIVIL EXTRACONTRACTUAL", 100000.00m, 19000.00m, 119000.00m,
                InvoiceStatuses.Paid)
        };

        await invoicesCol.InsertManyAsync(
            invoices.Select(InvoiceDocument.FromDomain),
            cancellationToken: cancellationToken);

        await _database.DropCollectionAsync("email_templates", cancellationToken);
        var templatesCol = _database.GetCollection<EmailTemplateDocument>("email_templates");

        // Índice único por código de plantilla
        await templatesCol.Indexes.CreateOneAsync(
            new CreateIndexModel<EmailTemplateDocument>(
                Builders<EmailTemplateDocument>.IndexKeys.Ascending(t => t.Code),
                new CreateIndexOptions { Unique = true }),
            cancellationToken: cancellationToken);

        var htmlTemplate = """
            <!DOCTYPE html>
            <html lang="es">
            <head>
              <meta charset="UTF-8" />
              <meta name="viewport" content="width=device-width, initial-scale=1.0" />
            </head>
            <body style="margin:0; padding:0; background-color:#f4f6f9; font-family:'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; color:#334155;">
              <table role="presentation" width="100%" cellspacing="0" cellpadding="0" style="padding:32px 16px;">
                <tr>
                  <td align="center">
                    <table role="presentation" width="600" cellspacing="0" cellpadding="0" style="max-width:600px; width:100%; background-color:#ffffff; border-radius:12px; overflow:hidden; box-shadow:0 4px 12px rgba(15,23,42,0.08);">

                      <!-- Encabezado -->
                      <tr>
                        <td style="background-color:{{HeaderStart}}; background:linear-gradient(135deg, {{HeaderStart}} 0%, {{HeaderEnd}} 100%); padding:28px 32px; text-align:left;">
                          <p style="margin:0; font-size:12px; letter-spacing:1.2px; text-transform:uppercase; color:{{HeaderSubtitle}}; font-weight:600;">
                            Gestión de Cartera &amp; Facturación
                          </p>
                          <h1 style="margin:6px 0 0; font-size:22px; color:#ffffff; font-weight:700;">
                            {{Title}}
                          </h1>
                        </td>
                      </tr>

                      <!-- Cuerpo -->
                      <tr>
                        <td style="padding:32px;">
                          <p style="margin:0 0 16px; font-size:15px; line-height:1.6;">
                            Hola, <strong>{{CustomerName}}</strong>:
                          </p>
                          <p style="margin:0 0 24px; font-size:15px; line-height:1.6; color:#475569;">
                            {{IntroMessage}}
                          </p>

                          <!-- Tarjeta de Resumen de Factura -->
                          <table role="presentation" width="100%" cellspacing="0" cellpadding="0" style="background-color:#f8fafc; border:1px solid #e2e8f0; border-radius:8px; margin-bottom:24px;">
                            <tr>
                              <td style="padding:20px;">
                                <table role="presentation" width="100%" cellspacing="0" cellpadding="0">
                                  <tr>
                                    <td style="padding:6px 0; font-size:13px; color:#64748b;">Número de Factura</td>
                                    <td align="right" style="padding:6px 0; font-size:14px; font-weight:700; color:#0f172a;">#{{InvoiceNumber}}</td>
                                  </tr>
                                  <tr>
                                    <td style="padding:6px 0; font-size:13px; color:#64748b;">Estado de Notificación</td>
                                    <td align="right" style="padding:6px 0;">
                                      <span style="display:inline-block; padding:4px 10px; font-size:12px; font-weight:600; border-radius:999px; background-color:{{BadgeBg}}; color:{{BadgeColor}};">
                                        {{StatusLabel}}
                                      </span>
                                    </td>
                                  </tr>
                                  <tr>
                                    <td colspan="2" style="border-top:1px solid #e2e8f0; padding-top:12px; margin-top:8px;"></td>
                                  </tr>
                                  <tr>
                                    <td style="font-size:14px; font-weight:600; color:#0f172a;">Total Pendiente</td>
                                    <td align="right" style="font-size:20px; font-weight:700; color:#1d4ed8;">{{Amount}}</td>
                                  </tr>
                                </table>
                              </td>
                            </tr>
                          </table>

                          <p style="margin:0; font-size:13px; line-height:1.5; color:#64748b;">
                            Si ya realizaste el pago correspondiente, por favor haz caso omiso a este mensaje o responde con tu comprobante para actualizar nuestro sistema.
                          </p>
                        </td>
                      </tr>

                      <!-- Pie de página -->
                      <tr>
                        <td style="background-color:#f8fafc; padding:20px 32px; border-top:1px solid #e2e8f0; text-align:center;">
                          <p style="margin:0; font-size:12px; color:#94a3b8;">
                            Este es un mensaje automático generado por <strong>Invoice Notifier</strong>.
                          </p>
                        </td>
                      </tr>

                    </table>
                  </td>
                </tr>
              </table>
            </body>
            </html>
            """;

        await templatesCol.InsertOneAsync(new EmailTemplateDocument
        {
            Code = "INVOICE_REMINDER",
            Name = "Plantilla Estándar de Recordatorio de Factura",
            SubjectTemplate = "{{StatusLabel}} - Factura #{{InvoiceNumber}}",
            HtmlBodyTemplate = htmlTemplate,
            UpdatedAtUtc = DateTime.UtcNow
        }, cancellationToken: cancellationToken);

        return new
        {
            message = "Base de datos MongoDB inicializada correctamente.",
            customersCreated = customers.Count,
            invoicesCreated = invoices.Count
        };

    }
}
