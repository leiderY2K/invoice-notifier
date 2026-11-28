using InvoiceNotifier.Application.UseCases;
using InvoiceNotifier.Domain.Entities;
using InvoiceNotifier.Domain.Ports;
using Moq;
using Xunit;

namespace InvoiceNotifier.UnitTests;

/// <summary>Pruebas del caso de uso ProcessRemindersUseCase con repositorios mockeados.</summary>
public class ProcessRemindersUseCaseTests
{
    private readonly Mock<IInvoiceRepository> _invoiceRepoMock = new();
    private readonly Mock<ICustomerRepository> _customerRepoMock = new();
    private readonly Mock<INotificationInboxRepository> _inboxRepoMock = new();
    private readonly Mock<INotificationChannel> _channelMock = new();
    private readonly Mock<IUnitOfWork> _uowMock = new();
    private readonly Mock<IUnitOfWorkSession> _sessionMock = new();
    private readonly Mock<IEmailTemplateRepository> _templateRepoMock = new();

    private ProcessRemindersUseCase CreateSut()
    {
        _uowMock
            .Setup(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(_sessionMock.Object);

        return new ProcessRemindersUseCase(
            _invoiceRepoMock.Object,
            _customerRepoMock.Object,
            _inboxRepoMock.Object,
            _channelMock.Object,
            _uowMock.Object,
            _templateRepoMock.Object);
    }

    [Fact]
    public async Task ExecuteAsync_WhenSecondReminderIsSent_TransitionsToDeactivatedAndDeactivatesCustomer()
    {
        // Arrange
        var invoice = new Invoice(
            invoiceNumber: "C2530270",
            policyNumber: "POL-2026-001",
            customerTaxId: "90170477",
            customerName: "ARISTA INFRAESTRUCTURA SAS",
            customerEmail: "cartera.arista@yopmail.com",
            issueDate: DateTime.UtcNow.AddDays(-40),
            description: "Póliza RC",
            subtotal: 100000m,
            taxAmount: 19000m,
            totalAmount: 119000m,
            status: "segundorecordatorio",
            reminderCount: 2,
            lastNotifiedAtUtc: DateTime.UtcNow.AddDays(-3),
            id: "inv-1");

        var customer = new Customer("90170477", "ARISTA INFRAESTRUCTURA SAS", "cartera.arista@yopmail.com", isActive: true);
        var inbox = new NotificationInbox("90170477", "ARISTA INFRAESTRUCTURA SAS", "cartera.arista@yopmail.com");

        var template = new EmailTemplate(
            "tpl-1",
            "INVOICE_REMINDER",
            "Recordatorio",
            "{{StatusLabel}} - #{{InvoiceNumber}}",
            "<h1>{{CustomerName}} - {{Amount}}</h1>",
            DateTime.UtcNow);

        _invoiceRepoMock
            .Setup(r => r.GetPendingRemindersAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Invoice> { invoice });

        _templateRepoMock
            .Setup(r => r.GetByCodeAsync("INVOICE_REMINDER", It.IsAny<CancellationToken>()))
            .ReturnsAsync(template);

        _channelMock
            .Setup(c => c.SendAsync(It.Is<NotificationRequest>(req =>
                req.IsHtml &&
                req.Body.Contains("ARISTA INFRAESTRUCTURA SAS") &&
                req.Subject.Contains("Segundo Recordatorio") &&
                req.Subject.Contains("C2530270")), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new NotificationSendResult(IsSuccess: true, ProviderMessageId: "SMTP-123456"));

        _inboxRepoMock
            .Setup(r => r.GetOrCreateByCustomerAsync("90170477", It.IsAny<string>(), It.IsAny<string>(), _sessionMock.Object, It.IsAny<CancellationToken>()))
            .ReturnsAsync(inbox);

        _customerRepoMock
            .Setup(r => r.GetByTaxIdAsync("90170477", It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        var sut = CreateSut();

        // Act
        var results = await sut.ExecuteAsync();

        // Assert
        var execution = Assert.Single(results);
        Assert.Equal("segundorecordatorio", execution.PreviousStatus);
        Assert.Equal(InvoiceStatuses.Deactivated, execution.NewStatus);
        Assert.True(execution.CustomerDeactivated);
        Assert.False(customer.IsActive);
        Assert.Equal(1, execution.TotalRemindersInCustomerInbox);

        _invoiceRepoMock.Verify(r => r.UpdateAsync(invoice, _sessionMock.Object, It.IsAny<CancellationToken>()), Times.Once);
        _customerRepoMock.Verify(r => r.UpdateAsync(customer, _sessionMock.Object, It.IsAny<CancellationToken>()), Times.Once);
        _sessionMock.Verify(s => s.CommitAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_WhenNotificationFails_DoesNotMutateInvoiceOrCommitTransaction()
    {
        // Arrange
        var invoice = new Invoice(
            invoiceNumber: "C2530271",
            policyNumber: "POL-2026-002",
            customerTaxId: "80012345",
            customerName: "CLIENTE PRUEBA",
            customerEmail: "test@correo.com",
            issueDate: DateTime.UtcNow.AddDays(-20),
            description: "Servicio",
            subtotal: 50000m,
            taxAmount: 9500m,
            totalAmount: 59500m,
            status: "primerrecordatorio",
            reminderCount: 1,
            lastNotifiedAtUtc: DateTime.UtcNow.AddDays(-2),
            id: "inv-2");

        var template = new EmailTemplate(
            "tpl-1",
            "INVOICE_REMINDER",
            "Recordatorio",
            "{{StatusLabel}} - #{{InvoiceNumber}}",
            "<p>{{CustomerName}}</p>",
            DateTime.UtcNow);

        _invoiceRepoMock
            .Setup(r => r.GetPendingRemindersAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Invoice> { invoice });

        _templateRepoMock
            .Setup(r => r.GetByCodeAsync("INVOICE_REMINDER", It.IsAny<CancellationToken>()))
            .ReturnsAsync(template);

        _channelMock
            .Setup(c => c.SendAsync(It.IsAny<NotificationRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new NotificationSendResult(IsSuccess: false, ErrorMessage: "SMTP Timeout"));

        var sut = CreateSut();

        // Act
        var results = await sut.ExecuteAsync();

        // Assert
        Assert.Empty(results);
        Assert.Equal("primerrecordatorio", invoice.Status);
        _uowMock.Verify(u => u.BeginTransactionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ExecuteAsync_WhenFirstReminder_SendsFirstReminderSubject()
    {
        // Arrange
        var invoice = new Invoice(
            invoiceNumber: "C2530269",
            policyNumber: "POL-2026-003",
            customerTaxId: "90170477",
            customerName: "ARISTA INFRAESTRUCTURA SAS",
            customerEmail: "cartera.arista@yopmail.com",
            issueDate: DateTime.UtcNow.AddDays(-30),
            description: "Servicio",
            subtotal: 90010m,
            taxAmount: 14371m,
            totalAmount: 104381m,
            status: "primerrecordatorio");

        var template = new EmailTemplate(
            "tpl-1",
            "INVOICE_REMINDER",
            "Recordatorio",
            "{{StatusLabel}} - #{{InvoiceNumber}}",
            "<p>{{CustomerName}}</p>",
            DateTime.UtcNow);

        _invoiceRepoMock
            .Setup(r => r.GetPendingRemindersAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Invoice> { invoice });

        _templateRepoMock
            .Setup(r => r.GetByCodeAsync("INVOICE_REMINDER", It.IsAny<CancellationToken>()))
            .ReturnsAsync(template);

        NotificationRequest? captured = null;
        _channelMock
            .Setup(c => c.SendAsync(It.IsAny<NotificationRequest>(), It.IsAny<CancellationToken>()))
            .Callback<NotificationRequest, CancellationToken>((req, _) => captured = req)
            .ReturnsAsync(new NotificationSendResult(IsSuccess: false));

        var sut = CreateSut();

        // Act
        var results = await sut.ExecuteAsync();

        // Assert
        Assert.Empty(results);
        Assert.NotNull(captured);
        Assert.Contains("Primer Recordatorio", captured!.Subject);
    }
}
