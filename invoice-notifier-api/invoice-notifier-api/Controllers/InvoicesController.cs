using InvoiceNotifier.Application.UseCases;
using Microsoft.AspNetCore.Mvc;

namespace invoice_notifier_api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private readonly GetInvoicesSummaryUseCase _getSummaryUseCase;
    private readonly ProcessRemindersUseCase _processRemindersUseCase;

    public InvoicesController(
        GetInvoicesSummaryUseCase getSummaryUseCase,
        ProcessRemindersUseCase processRemindersUseCase)
    {
        _getSummaryUseCase = getSummaryUseCase;
        _processRemindersUseCase = processRemindersUseCase;
    }

    /// <summary>
    /// Extrae el resumen de todas las facturas para la interfaz gráfica.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var invoices = await _getSummaryUseCase.GetAllInvoicesAsync(cancellationToken);
        return Ok(invoices);
    }

    /// <summary>
    /// Consulta el buzón contador de recordatorios confirmados por cliente.
    /// </summary>
    [HttpGet("inbox")]
    public async Task<IActionResult> GetInbox(CancellationToken cancellationToken)
    {
        var inboxes = await _getSummaryUseCase.GetAllInboxesAsync(cancellationToken);
        return Ok(inboxes);
    }

    /// <summary>
    /// Procesa facturas en 'primerrecordatorio' o 'segundorecordatorio', envía correo
    /// y actualiza estado + buzón. Responde con { processedCount, details }.
    /// </summary>
    [HttpPost("process-reminders")]
    public async Task<IActionResult> ProcessReminders(CancellationToken cancellationToken)
    {
        var results = await _processRemindersUseCase.ExecuteAsync(cancellationToken);
        return Ok(new
        {
            processedCount = results.Count,
            details = results
        });
    }
}