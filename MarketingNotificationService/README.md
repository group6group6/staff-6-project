# Marketing Notification Service

A .NET microservice for sending marketing emails, storing delivery logs, and retrying failed sends.

This project was developed as part of my practical engineering studies.

## Project Overview

The service exposes an API endpoint to send emails, saves each request to SQLite, and sends messages through SMTP.  
Failed emails are retried automatically by a background service.

## Folder Structure

- `Controllers/` - API endpoints (e.g., `EmailsController`)
- `Data/` - EF Core context and entities (e.g., `AppDbContext`, `EmailLog`)
- `DTOs/` - Request models for API input (e.g., `SendEmailRequest`)
- `Services/` - Core business logic, SMTP sender, and retry background worker

## Run with dotnet

1. Update SMTP settings in `appsettings.json`:
   - `Smtp:Host`, `Smtp:Port`, `Smtp:User`, `Smtp:Password`, `Smtp:From`
2. From the `MarketingNotificationService` folder, run:

```bash
dotnet restore
dotnet run
```

The service will create `emails.db` automatically on first run.
