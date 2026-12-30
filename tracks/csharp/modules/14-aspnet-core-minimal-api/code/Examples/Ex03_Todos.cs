// Example: a CRUD group: body binding, DI and result types
// Module: csharp/14-aspnet-core-minimal-api (basics)
// Tests: dotnet test --filter "FullyQualifiedName~TodoTests"
namespace Examples;

public record Todo(int Id, string Title);
public record CreateTodo(string Title);

public interface ITodoStore
{
    IReadOnlyList<Todo> All();
    Todo? Find(int id);
    Todo Add(string title);
    bool Remove(int id);
}

public class TodoStore : ITodoStore
{
    private readonly Lock _gate = new();                  // a singleton is shared by parallel requests
    private readonly List<Todo> _items = [];
    private int _next = 1;

    public IReadOnlyList<Todo> All() { lock (_gate) return [.. _items]; }
    public Todo? Find(int id) { lock (_gate) return _items.FirstOrDefault(t => t.Id == id); }
    public Todo Add(string title) { lock (_gate) { var t = new Todo(_next++, title); _items.Add(t); return t; } }
    public bool Remove(int id) { lock (_gate) return _items.RemoveAll(t => t.Id == id) > 0; }
}

public static class TodoEndpoints
{
    public static void MapTodos(this IEndpointRouteBuilder app)
    {
        var todos = app.MapGroup("/todos");               // a common prefix for related endpoints

        todos.MapGet("/", (ITodoStore s) => s.All());
        todos.MapGet("/{id:int}", (int id, ITodoStore s) =>
            s.Find(id) is { } t ? Results.Ok(t) : Results.NotFound());
        todos.MapPost("/", (CreateTodo dto, ITodoStore s) =>
        {
            var t = s.Add(dto.Title);
            return TypedResults.Created($"/todos/{t.Id}", t);     // 201 + Location header
        });
        todos.MapDelete("/{id:int}", (int id, ITodoStore s) =>
            s.Remove(id) ? Results.NoContent() : Results.NotFound());
    }
}
