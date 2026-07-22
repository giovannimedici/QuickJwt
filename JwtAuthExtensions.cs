using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace QuickJwt.AspNetCore;

public static class JwtAuthExtensions
{
    public static IApplicationBuilder UseJwtAuthentication(this IApplicationBuilder app)
        => app.UseMiddleware<JwtMiddleware>();

    public static IServiceCollection AddJwtAuth(this IServiceCollection services, IConfiguration config)
    {
        services.Configure<JwtOptions>(config.GetSection(JwtOptions.SectionName));
        services.AddOptions<JwtOptions>()
            .Validate(o => !string.IsNullOrWhiteSpace(o.Key), "Jwt:Key is required")
            .ValidateOnStart();
        return services;
    }
}