using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Musharaka.Web.Middleware;

/// <summary>
/// Redirects legacy ABP account management routes to the unified Musharaka profile page.
/// </summary>
public class AccountManageRedirectMiddleware
{
    private readonly RequestDelegate _next;

    public AccountManageRedirectMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? string.Empty;
        if (!path.StartsWith("/Account/Manage", StringComparison.OrdinalIgnoreCase))
        {
            return _next(context);
        }

        var redirectPath = "/Profile";
        if (path.Contains("ChangePassword", StringComparison.OrdinalIgnoreCase))
        {
            redirectPath = "/Profile?tab=security";
        }

        context.Response.Redirect(redirectPath);
        return Task.CompletedTask;
    }
}
