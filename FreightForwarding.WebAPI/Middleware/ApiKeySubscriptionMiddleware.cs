using FreightForwarding.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace FreightForwarding.WebAPI.Middleware;

public class ApiKeySubscriptionMiddleware(RequestDelegate next)
{
    private const string ApiKeyHeader = "X-Api-Key";

    public async Task InvokeAsync(HttpContext context, IAppDbContext dbContext, ITenantContext tenantContext)
    {
        var path = context.Request.Path.Value ?? string.Empty;
        if (path.StartsWith("/swagger", StringComparison.OrdinalIgnoreCase))
        {
            await next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(ApiKeyHeader, out var providedKeyValues) ||
            string.IsNullOrWhiteSpace(providedKeyValues))
        {
            await WriteErrorAsync(context, StatusCodes.Status401Unauthorized, "Missing API key.");
            return;
        }

        var providedKey = providedKeyValues.ToString().Trim();
        var keyHash = ComputeSha256(providedKey);
        var now = DateTime.UtcNow;

        var apiKey = await dbContext.ApiKeys
            .Where(x => x.KeyHash == keyHash && x.IsActive)
            .FirstOrDefaultAsync(context.RequestAborted);

        if (apiKey is null || (apiKey.ExpiresAtUtc.HasValue && apiKey.ExpiresAtUtc.Value <= now))
        {
            await WriteErrorAsync(context, StatusCodes.Status401Unauthorized, "Invalid or expired API key.");
            return;
        }

        var tenant = await dbContext.Tenants
            .Where(x => x.Id == apiKey.TenantId && x.IsActive)
            .FirstOrDefaultAsync(context.RequestAborted);

        if (tenant is null)
        {
            await WriteErrorAsync(context, StatusCodes.Status403Forbidden, "Tenant is inactive.");
            return;
        }

        var hasActiveSubscription = await dbContext.TenantSubscriptions.AnyAsync(
            x => x.TenantId == tenant.Id &&
                 x.Status == "active" &&
                 x.StartDateUtc <= now &&
                 x.EndDateUtc >= now,
            context.RequestAborted);

        if (!hasActiveSubscription)
        {
            await WriteErrorAsync(context, StatusCodes.Status403Forbidden, "Subscription is inactive.");
            return;
        }

        tenantContext.SetTenantId(tenant.Id);
        await dbContext.UpdateApiKeyLastUsedAsync(apiKey.Id, now, context.RequestAborted);
        await dbContext.SaveChangesAsync(context.RequestAborted);

        context.Response.Headers["X-Tenant"] = tenant.Slug;
        await next(context);
    }

    private static async Task WriteErrorAsync(HttpContext context, int statusCode, string message)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(JsonSerializer.Serialize(new { message }));
    }

    private static string ComputeSha256(string raw)
    {
        var bytes = Encoding.UTF8.GetBytes(raw);
        var hash = SHA256.HashData(bytes);
        return Convert.ToHexString(hash);
    }
}
