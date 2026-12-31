using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Primer.Tests;

public class WebTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public WebTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Root_ReturnsRuntime()
    {
        var response = await _client.GetAsync("/");
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        Assert.Contains("modern-dotnet-primer", json);
    }

    [Fact]
    public async Task KeyedDi_SelectsFrozenClock()
    {
        var json = await _client.GetStringAsync("/time/frozen");
        Assert.Contains("frozen", json);
        Assert.Contains("2026-01-01", json);
    }

    [Fact]
    public async Task Todos_Roundtrip()
    {
        var created = await _client.PostAsJsonAsync("/todos", new { title = "Ship samples" });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        var list = await _client.GetStringAsync("/todos");
        Assert.Contains("Ship samples", list);
    }

    [Fact]
    public async Task HybridCache_ReturnsGeneratedValue()
    {
        var json = await _client.GetStringAsync("/cache/alpha");
        Assert.Contains("generated:alpha", json);
    }

    [Fact]
    public async Task OpenApi_DocumentIsServed()
    {
        var response = await _client.GetAsync("/openapi/v1.json");
        response.EnsureSuccessStatusCode();
        var json = await response.Content.ReadAsStringAsync();
        Assert.Contains("openapi", json, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task UnionLookup_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/lookup/7");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
