using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Volo.Abp.Authorization;

namespace Musharaka.Web.Authorization;

public class MusharakaAuthorizationExceptionHandler : IExceptionHandler
{
    public ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (FindAuthorizationException(exception) is null)
        {
            return ValueTask.FromResult(false);
        }

        var isAuthenticated = httpContext.User.Identity?.IsAuthenticated == true;

        if (IsBrowserDocumentRequest(httpContext))
        {
            if (!isAuthenticated)
            {
                var returnUrl = (httpContext.Request.PathBase + httpContext.Request.Path + httpContext.Request.QueryString).ToString();
                httpContext.Response.Redirect(BuildLoginRequiredUrl(returnUrl));
            }
            else
            {
                httpContext.Response.Redirect("/Error/AccessDenied");
            }

            return ValueTask.FromResult(true);
        }

        httpContext.Response.StatusCode = isAuthenticated
            ? StatusCodes.Status403Forbidden
            : StatusCodes.Status401Unauthorized;

        return ValueTask.FromResult(true);
    }

    private static AbpAuthorizationException? FindAuthorizationException(Exception exception)
    {
        if (exception is AbpAuthorizationException authorizationException)
        {
            return authorizationException;
        }

        if (exception is AggregateException aggregateException)
        {
            foreach (var innerException in aggregateException.InnerExceptions)
            {
                var found = FindAuthorizationException(innerException);
                if (found is not null)
                {
                    return found;
                }
            }
        }

        return exception.InnerException is not null
            ? FindAuthorizationException(exception.InnerException)
            : null;
    }

    private static bool IsBrowserDocumentRequest(HttpContext httpContext)
    {
        if (httpContext.Request.Headers.TryGetValue("X-Requested-With", out var requestedWith) &&
            requestedWith.ToString().Equals("XMLHttpRequest", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (httpContext.Request.Path.StartsWithSegments("/api") ||
            httpContext.Request.Path.StartsWithSegments("/swagger"))
        {
            return false;
        }

        var accept = httpContext.Request.Headers.Accept.ToString();
        if (string.IsNullOrWhiteSpace(accept))
        {
            return httpContext.Request.Method.Equals("GET", StringComparison.OrdinalIgnoreCase);
        }

        return accept.Contains("text/html", StringComparison.OrdinalIgnoreCase);
    }

    private static string BuildLoginRequiredUrl(string returnUrl)
    {
        if (string.IsNullOrWhiteSpace(returnUrl) || returnUrl == "/")
        {
            return "/Error/LoginRequired";
        }

        return $"/Error/LoginRequired?returnUrl={Uri.EscapeDataString(returnUrl)}";
    }
}
