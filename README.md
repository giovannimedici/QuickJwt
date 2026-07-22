# QuickJwt.AspNetCore

Lightweight middleware for validating JWT Bearer tokens in ASP.NET Core Minimal API applications.

## Requirements

- .NET 8.0 or later
- A JWT secret key configured in the `Jwt` section

## Installation

```bash
dotnet add package QuickJwt.AspNetCore
```

## Configuration

Add the signing key to `appsettings.json`:

```json
{
  "Jwt": {
    "Key": "a-long-and-secure-secret-key-with-at-least-32-characters"
  }
}
```

Register the services and middleware in `Program.cs`:

```csharp
using QuickJwt.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddJwtAuth(builder.Configuration);

var app = builder.Build();

app.UseJwtAuthentication();

app.MapGet("/public", () => Results.Ok("Public"));

app.MapGet("/private", () => Results.Ok("Protected"))
   .AddEndpointFilter<JwtEndpointFilter>();

app.Run();
```

The middleware reads the `Authorization` header, validates tokens in the `Bearer <token>` format, and assigns the authenticated principal to `HttpContext.User`. `JwtEndpointFilter` returns `401 Unauthorized` for requests without an authenticated user.

## Applied validation

- Signature: required, using the configured symmetric key.
- Expiration: required, with no clock-skew tolerance (`ClockSkew = TimeSpan.Zero`).
- Issuer and audience: not validated.

> Keep the JWT key out of source control—use User Secrets, environment variables, or a secret manager in production.
