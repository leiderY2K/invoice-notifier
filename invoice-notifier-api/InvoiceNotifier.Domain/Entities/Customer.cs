using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceNotifier.Domain.Entities;

/// <summary>
/// Cliente al que se notifica el estado de sus facturas. Se desactiva cuando su
/// factura alcanza el estado "desactivado" tras el segundo recordatorio.
/// </summary>
public class Customer
{
    public string Id { get; private set; } = string.Empty;
    public string DocumentNumber { get; private set; } = string.Empty; // Cédula o NIT
    public string Name { get; private set; } = string.Empty;           // Nombre completo o Razón social
    public string Email { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }

    public Customer(
        string documentNumber,
        string name,
        string email,
        string address = "",
        string city = "",
        bool isActive = true,
        string id = "")
    {
        if (string.IsNullOrWhiteSpace(documentNumber))
            throw new ArgumentException("Document number (CC/NIT) is required.", nameof(documentNumber));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required.", nameof(email));

        Id = id;
        DocumentNumber = documentNumber.Trim();
        Name = name.Trim();
        Email = email.Trim();
        Address = address.Trim();
        City = city.Trim();
        IsActive = isActive;
    }

    /// <summary>Marca al cliente como inactivo (mora: se suspende el servicio).</summary>
    public void Deactivate() => IsActive = false;

    /// <summary>Reactivar el cliente manualmente.</summary>
    public void Activate() => IsActive = true;
}