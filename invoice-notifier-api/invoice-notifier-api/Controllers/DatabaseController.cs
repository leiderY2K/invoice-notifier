using InvoiceNotifier.Infrastructure.Seed;
using Microsoft.AspNetCore.Mvc;

namespace invoice_notifier_api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DatabaseController : ControllerBase
{
    private readonly MongoDbInitializer _initializer;

    public DatabaseController(MongoDbInitializer initializer)
    {
        _initializer = initializer;
    }

    /// <summary>
    /// Inicializa la base de datos MongoDB con 3 clientes, facturas de ejemplo y buzón limpio.
    /// </summary>
    [HttpPost("initialize")]
    public async Task<IActionResult> Initialize(CancellationToken cancellationToken)
    {
        var result = await _initializer.InitializeAsync(cancellationToken);
        return Ok(result);
    }
}