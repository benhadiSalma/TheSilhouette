using Microsoft.AspNetCore.Http;

namespace TheSilhouette.Middleware;

// Centrale browserbeveiliging, ook voor statische bestanden en foutantwoorden.
public sealed class SecurityHeadersMiddleware(RequestDelegate next)
{
    public Task InvokeAsync(HttpContext context)
    {
        context.Response.OnStarting(() =>
        {
            var headers = context.Response.Headers;
            headers["X-Content-Type-Options"] = "nosniff";
            headers["X-Frame-Options"] = "DENY";
            headers["Referrer-Policy"] = "no-referrer";
            // Moderne browsers: verbied embedding zonder scripts of afbeeldingen te beperken.
            if (!headers.ContainsKey("Content-Security-Policy"))
                headers["Content-Security-Policy"] = "frame-ancestors 'none'";
            return Task.CompletedTask;
        });
        return next(context);
    }
}
