using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Hybrid;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddHybridCache();
builder.Services.AddKeyedSingleton<IClockCache, SystemClockCache>("system");
builder.Services.AddKeyedSingleton<IClockCache, FrozenClockCache>("frozen");
builder.Services.AddSingleton<TodoStore>();

var app = builder.Build();

app.MapOpenApi();

app.MapGet("/", () => Results.Ok(new { name = "modern-dotnet-primer", runtime = Environment.Version.ToString() }));

app.MapGet("/time/{kind}", (
    string kind,
    [FromKeyedServices("system")] IClockCache system,
    [FromKeyedServices("frozen")] IClockCache frozen) =>
{
    IClockCache cache = kind.Equals("frozen", StringComparison.OrdinalIgnoreCase) ? frozen : system;
    return Results.Ok(new { kind = cache.Name, utc = cache.UtcNow });
});

app.MapGet("/todos", (TodoStore store) => store.All());

app.MapGet("/todos/{id:int}", (int id, TodoStore store) =>
    store.Find(id) is { } todo ? Results.Ok(todo) : Results.NotFound());

app.MapPost("/todos", (CreateTodo request, TodoStore store) =>
{
    if (string.IsNullOrWhiteSpace(request.Title))
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            ["title"] = ["Title is required."],
        });
    }

    var created = store.Add(request.Title);
    return Results.Created($"/todos/{created.Id}", created);
});

app.MapGet("/cache/{key}", async (string key, HybridCache cache, CancellationToken cancellationToken) =>
{
    var value = await cache.GetOrCreateAsync(
        key,
        async token =>
        {
            await Task.Yield();
            return $"generated:{key}";
        },
        cancellationToken: cancellationToken);
    return Results.Ok(new { key, value });
});

app.MapGet("/lookup/{id:int}", (int id) =>
{
    ProductLookup result = id == 42
        ? new Product(42, "Keyboard")
        : new ProductNotFound(id);

    return result switch
    {
        Product product => Results.Ok(product),
        ProductNotFound missing => Results.NotFound(missing),
        _ => Results.Problem(),
    };
});

app.Run();

public partial class Program;

public interface IClockCache
{
    string Name { get; }
    DateTimeOffset UtcNow { get; }
}

public sealed class SystemClockCache : IClockCache
{
    public string Name => "system";
    public DateTimeOffset UtcNow => TimeProvider.System.GetUtcNow();
}

public sealed class FrozenClockCache : IClockCache
{
    public string Name => "frozen";
    public DateTimeOffset UtcNow { get; } = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
}

public sealed record Todo(int Id, string Title);

public sealed record CreateTodo(string Title);

public sealed class TodoStore
{
    private readonly List<Todo> _todos = [new(1, "Read the primer")];
    private readonly Lock _gate = new();

    public IReadOnlyList<Todo> All()
    {
        lock (_gate)
        {
            return [.. _todos];
        }
    }

    public Todo? Find(int id)
    {
        lock (_gate)
        {
            return _todos.FirstOrDefault(todo => todo.Id == id);
        }
    }

    public Todo Add(string title)
    {
        lock (_gate)
        {
            var todo = new Todo(_todos.Count + 1, title);
            _todos.Add(todo);
            return todo;
        }
    }
}

public sealed record Product(int Id, string Name);
public sealed record ProductNotFound(int Id);
public union ProductLookup(Product, ProductNotFound);
