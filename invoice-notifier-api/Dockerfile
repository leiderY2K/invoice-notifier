# Etapa 1: compilar y publicar
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copiar solo los archivos de proyecto y restaurar (aprovecha la caché de capas de Docker)
COPY invoice-notifier-api/invoice-notifier-api.csproj invoice-notifier-api/
COPY InvoiceNotifier.Application/InvoiceNotifier.Application.csproj InvoiceNotifier.Application/
COPY InvoiceNotifier.Domain/InvoiceNotifier.Domain.csproj InvoiceNotifier.Domain/
COPY InvoiceNotifier.Infrastructure/InvoiceNotifier.Infrastructure.csproj InvoiceNotifier.Infrastructure/
RUN dotnet restore invoice-notifier-api/invoice-notifier-api.csproj

# Copiar el resto del código y publicar en modo Release
COPY . .
RUN dotnet publish invoice-notifier-api/invoice-notifier-api.csproj -c Release -o /app/publish --no-restore

# Etapa 2: imagen de ejecución
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# En el contenedor se sirve por HTTP (la API no usa HTTPS internamente)
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 8080
ENTRYPOINT ["dotnet", "invoice-notifier-api.dll"]
