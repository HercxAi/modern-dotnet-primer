namespace Primer.Samples.Aspire;

/// <summary>
/// Documents the Aspire app-host shape introduced with .NET 8 and refined through Aspire 9-13.
/// Why it matters: distributed apps declare resources, references, and endpoints in C#
/// instead of composing Docker Compose files by hand.
/// The live AppHost is not started in CI because it needs the Aspire dashboard and container runtime.
/// </summary>
public static class AspireAppHostSample
{
    public static string Example1_DescribeAppHost() =>
        """
        var builder = DistributedApplication.CreateBuilder(args);
        var cache = builder.AddRedis("cache");
        var api = builder.AddProject<Projects.Api>("api").WithReference(cache);
        builder.AddProject<Projects.Web>("web").WithReference(api);
        builder.Build().Run();
        """;

    public static string Example2_ServiceDefaults() =>
        "AddServiceDefaults wires OpenTelemetry, health checks, and service discovery for every Aspire service.";

    public static string Example3_ConnectionStringReference() =>
        "builder.AddProject(\"api\").WithReference(cache) injects ConnectionStrings:cache into the API.";

    public static string Example4_WhyNotStartedInCi() =>
        "CI compiles the primer without launching the Aspire dashboard or pulling container images.";
}
