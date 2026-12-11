namespace SimpleService;

internal static class RootEndpoints
{
    internal static void MapRoot(this WebApplication app)
    {
        app.MapGet("/", () => TypedResults.Ok(new RootResponse("ok", "SimpleService")))
            .WithName("GetRoot")
            .WithSummary("Check that the API root responds")
            .WithDescription("Returns a minimal service descriptor without checking external dependencies.");
    }
}

/// <summary>Describes the running service at the API root.</summary>
public sealed record RootResponse(string Status, string Service);
