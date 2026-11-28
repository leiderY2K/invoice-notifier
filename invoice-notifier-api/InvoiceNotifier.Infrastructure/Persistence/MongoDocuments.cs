using System;
using System.Collections.Generic;
using System.Text;

using InvoiceNotifier.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace InvoiceNotifier.Infrastructure.Persistence;

/// <summary>
/// Documentos de persistencia MongoDB y su mapeo a entidades de dominio.
/// </summary>
internal class CustomerDocument
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;
    public string TaxId { get; set; } = string.Empty;
    public string BusinessName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public bool IsActive { get; set; }

    public Customer ToDomain() =>
        new(TaxId, BusinessName, Email, Address, City, IsActive, Id);

    public static CustomerDocument FromDomain(Customer c) => new()
    {
        Id = string.IsNullOrEmpty(c.Id) ? ObjectId.GenerateNewId().ToString() : c.Id,
        TaxId = c.DocumentNumber,
        BusinessName = c.Name,
        Email = c.Email,
        Address = c.Address,
        City = c.City,
        IsActive = c.IsActive
    };
}

/// <summary>Documento MongoDB de la factura y su mapeo a dominio.</summary>
internal class InvoiceDocument
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;
    public string InvoiceNumber { get; set; } = string.Empty;
    public string PolicyNumber { get; set; } = string.Empty;
    public string CustomerTaxId { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public string Description { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.Decimal128)]
    public decimal Subtotal { get; set; }

    [BsonRepresentation(BsonType.Decimal128)]
    public decimal TaxAmount { get; set; }

    [BsonRepresentation(BsonType.Decimal128)]
    public decimal TotalAmount { get; set; }

    public string Status { get; set; } = string.Empty;
    public int ReminderCount { get; set; }
    public DateTime? LastNotifiedAtUtc { get; set; }

    public Invoice ToDomain() => new(
        InvoiceNumber, PolicyNumber, CustomerTaxId, CustomerName, CustomerEmail,
        IssueDate, Description, Subtotal, TaxAmount, TotalAmount,
        Status, ReminderCount, LastNotifiedAtUtc, Id);

    public static InvoiceDocument FromDomain(Invoice i) => new()
    {
        Id = string.IsNullOrEmpty(i.Id) ? ObjectId.GenerateNewId().ToString() : i.Id,
        InvoiceNumber = i.InvoiceNumber,
        PolicyNumber = i.PolicyNumber,
        CustomerTaxId = i.CustomerTaxId,
        CustomerName = i.CustomerName,
        CustomerEmail = i.CustomerEmail,
        IssueDate = i.IssueDate,
        Description = i.Description,
        Subtotal = i.Subtotal,
        TaxAmount = i.TaxAmount,
        TotalAmount = i.TotalAmount,
        Status = i.Status,
        ReminderCount = i.ReminderCount,
        LastNotifiedAtUtc = i.LastNotifiedAtUtc
    };
}

/// <summary>Entrada del historial dentro de un buzón de notificaciones.</summary>
internal class NotificationLogEntryDocument
{
    public string InvoiceNumber { get; set; } = string.Empty;
    public string PreviousStatus { get; set; } = string.Empty;
    public string AppliedStatus { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string ProviderMessageId { get; set; } = string.Empty;
    public DateTime ConfirmedAtUtc { get; set; }
}

/// <summary>Documento MongoDB del buzón y su mapeo a dominio.</summary>
internal class NotificationInboxDocument
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;
    public string CustomerTaxId { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string RecipientEmail { get; set; } = string.Empty;
    public int TotalRemindersSent { get; set; }
    public List<NotificationLogEntryDocument> Entries { get; set; } = new();

    public NotificationInbox ToDomain() => new(
        CustomerTaxId,
        CustomerName,
        RecipientEmail,
        TotalRemindersSent,
        Entries.Select(e => new NotificationLogEntry(
            e.InvoiceNumber, e.PreviousStatus, e.AppliedStatus,
            e.Subject, e.ProviderMessageId, e.ConfirmedAtUtc)),
        Id);

    public static NotificationInboxDocument FromDomain(NotificationInbox inbox) => new()
    {
        Id = string.IsNullOrEmpty(inbox.Id) ? ObjectId.GenerateNewId().ToString() : inbox.Id,
        CustomerTaxId = inbox.CustomerTaxId,
        CustomerName = inbox.CustomerName,
        RecipientEmail = inbox.RecipientEmail,
        TotalRemindersSent = inbox.TotalRemindersSent,
        Entries = inbox.Entries.Select(e => new NotificationLogEntryDocument
        {
            InvoiceNumber = e.InvoiceNumber,
            PreviousStatus = e.PreviousStatus,
            AppliedStatus = e.AppliedStatus,
            Subject = e.Subject,
            ProviderMessageId = e.ProviderMessageId,
            ConfirmedAtUtc = e.ConfirmedAtUtc
        }).ToList()
    };
}
