using InvoiceNotifier.Application.UseCases;
using InvoiceNotifier.Domain.Ports;
using InvoiceNotifier.Infrastructure.Notifications;
using InvoiceNotifier.Infrastructure.Notifications.Email;
using InvoiceNotifier.Infrastructure.Persistence;
using InvoiceNotifier.Infrastructure.Seed;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

// MVC + Swagger/OpenAPI para documentar y probar la API
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Invoice Notifier API",
        Version = "v1",
        Description = "API de gestión de recordatorios de facturas, buzón contador y seeder MongoDB."
    });
});
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Conexión a MongoDB: cliente y base de datos compartidos por todos los repositorios
builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var connectionString = builder.Configuration["MongoDbSettings:ConnectionString"];

    if (string.IsNullOrWhiteSpace(connectionString))
        throw new InvalidOperationException(
            "MongoDbSettings:ConnectionString no está configurado. " +
            "Defínelo mediante la variable de entorno MongoDbSettings__ConnectionString o con " +
            "dotnet user-secrets set \"MongoDbSettings:ConnectionString\" \"<tu-cadena-de-conexion>\".");

    return new MongoClient(connectionString);
});

builder.Services.AddSingleton<IMongoDatabase>(sp =>
{
    var client = sp.GetRequiredService<IMongoClient>();
    var databaseName = builder.Configuration["MongoDbSettings:DatabaseName"]
        ?? throw new InvalidOperationException("MongoDbSettings:DatabaseName is missing.");
    return client.GetDatabase(databaseName);
});

// 4. Repositorios y Unidad de Trabajo ACID (Infrastructure -> Domain Ports)
builder.Services.AddScoped<IUnitOfWork, MongoUnitOfWork>();
builder.Services.AddScoped<IInvoiceRepository, InvoiceRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<INotificationInboxRepository, NotificationInboxRepository>();
builder.Services.AddScoped<IEmailTemplateRepository, EmailTemplateRepository>();

// 5. Adaptador de Notificaciones (Intercambiable por Resend, SendGrid, SMS, etc.)
builder.Services.Configure<SmtpSettings>(
    builder.Configuration.GetSection("SmtpSettings"));

builder.Services.AddScoped<INotificationChannel, SmtpNotificationChannel>();

// 6. Casos de Uso (Application) y Seeder de 1 Clic
builder.Services.AddScoped<ProcessRemindersUseCase>();
builder.Services.AddScoped<GetInvoicesSummaryUseCase>();
builder.Services.AddScoped<MongoDbInitializer>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Invoice Notifier API v1");
    c.RoutePrefix = string.Empty;
});

app.UseCors("AllowFrontend");

app.UseAuthorization();

app.MapControllers();

app.Run();
