using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace QuickJwt.AspNetCore;

public class JwtMiddleware
{
    private readonly RequestDelegate _next;
    private readonly JwtSecurityTokenHandler _tokenHandler = new();
    private readonly TokenValidationParameters _validationParameters;

    public JwtMiddleware(RequestDelegate next, IOptions<JwtOptions> options)
    {
        _next = next;
        var key = Encoding.UTF8.GetBytes(options.Value.Key);
        _validationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(key),
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var auth = context.Request.Headers.Authorization.ToString();
        if (AuthenticationHeaderValue.TryParse(auth, out var header) &&
            header.Scheme.Equals("Bearer", StringComparison.OrdinalIgnoreCase) &&
            !string.IsNullOrEmpty(header.Parameter) &&
            TryValidateToken(header.Parameter, out var principal))
        {
            context.User = principal!;
        }

        await _next(context);
    }

    private bool TryValidateToken(string token, out ClaimsPrincipal? principal)
    {
        try
        {
            principal = _tokenHandler.ValidateToken(token, _validationParameters, out _);
            return true;
        }
        catch (SecurityTokenException)
        {
            principal = null;
            return false;
        }
    }
}
