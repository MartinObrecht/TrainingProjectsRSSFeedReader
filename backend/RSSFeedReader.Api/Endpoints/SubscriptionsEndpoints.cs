using Microsoft.AspNetCore.Mvc;
using RSSFeedReader.Api.Models;
using RSSFeedReader.Api.Services;

namespace RSSFeedReader.Api.Endpoints;

public static class SubscriptionsEndpoints
{
    public static IEndpointRouteBuilder MapSubscriptionsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/subscriptions");

        group.MapGet("", (ISubscriptionService service) =>
        {
            var list = service.List();
            return Results.Ok(new ListSubscriptionsResponse(list));
        });

        group.MapPost("", (AddSubscriptionRequest request, ISubscriptionService service, HttpContext httpContext) =>
        {
            try
            {
                var entry = service.Add(request.Url);
                return Results.Created($"/api/subscriptions/{entry.Id}", new AddSubscriptionResponse(entry));
            }
            catch (ArgumentException)
            {
                return Results.BadRequest(new ProblemDetails
                {
                    Title = "Validation failed",
                    Status = StatusCodes.Status400BadRequest,
                    Detail = "Url must be a non-empty string.",
                    Extensions =
                    {
                        ["traceId"] = httpContext.TraceIdentifier
                    }
                });
            }
        });

        return app;
    }
}
