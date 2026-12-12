using System.Diagnostics;

namespace TheSilhouette.Middleware
{
    // Registreert HTTP-aanvragen en hun uitvoeringstijd.
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(
            RequestDelegate next,
            ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            string requestId = context.TraceIdentifier;
            string method = context.Request.Method;

            // Voegt een unieke identificatie toe aan het antwoord.
            context.Response.OnStarting(() =>
            {
                context.Response.Headers["X-Request-Id"] =
                    requestId;

                return Task.CompletedTask;
            });

            try
            {
                // Geeft de aanvraag door aan de volgende middleware.
                await _next(context);

                stopwatch.Stop();

                int statusCode = context.Response.StatusCode;

                string endpoint = context.GetEndpoint()?.DisplayName
                    ?? "Onbekend endpoint";

                LogLevel level = statusCode >= 500
                    ? LogLevel.Error
                    : statusCode >= 400
                        ? LogLevel.Warning
                        : LogLevel.Information;

                _logger.Log(
                    level,
                    "HTTP {Method} | Endpoint: {Endpoint} | " +
                    "Status: {StatusCode} | Duur: {ElapsedMs} ms | " +
                    "RequestId: {RequestId}",
                    method,
                    endpoint,
                    statusCode,
                    stopwatch.ElapsedMilliseconds,
                    requestId);
            }
            catch (OperationCanceledException)
                when (context.RequestAborted.IsCancellationRequested)
            {
                _logger.LogInformation(
                    "Aanvraag geannuleerd | RequestId: {RequestId}",
                    requestId);

                throw;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();

                _logger.LogError(
                    "Onverwachte fout: {ErrorType} | " +
                    "Duur: {ElapsedMs} ms | RequestId: {RequestId}",
                    ex.GetType().Name,
                    stopwatch.ElapsedMilliseconds,
                    requestId);

                // Geeft de fout door aan de globale foutafhandeling.
                throw;
            }
        }
    }
}