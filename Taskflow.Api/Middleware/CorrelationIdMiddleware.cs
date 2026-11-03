namespace Taskflow.Api.Middleware;

public class CorrelationIdMiddleware
{
    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        const string headerName = "X-Correlation-ID";

        string correlationId;

        if(Guid.TryParse(context.Request.Headers[headerName], out var existingId))
        {
            correlationId = existingId.ToString("N");
        }
        else
        {
            correlationId = Guid.NewGuid().ToString("N");
        }

        // Set the identifier for the current request context
        context.TraceIdentifier = correlationId;

        // Make the normalized ID available to downstream components by adding it to the request headers
        context.Request.Headers[headerName] = correlationId;

        // Add ID to the outgoing response
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[headerName] = correlationId;
            return Task.CompletedTask;
        });

        await _next(context);
    }   
}