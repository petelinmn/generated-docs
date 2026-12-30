// Solutions to the exercises of csharp/14-aspnet-core-minimal-api.
// Tests: dotnet test --filter "FullyQualifiedName~SolutionsTests"
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Solutions;

public record Todo(int Id, string Title);
public record CreateTodo(string Title);
public record NewTodo([property: Required, MinLength(1)] string Title);

public interface ITodoStore
{
    IReadOnlyList<Todo> All();
    Todo? Find(int id);
    Todo Add(string title);
    bool Remove(int id);
}

public class TodoStore : ITodoStore
{
    private readonly Lock _gate = new();
    private readonly List<Todo> _items = [];
    private int _next = 1;

    public IReadOnlyList<Todo> All() { lock (_gate) return [.. _items]; }
    public Todo? Find(int id) { lock (_gate) return _items.FirstOrDefault(t => t.Id == id); }
    public Todo Add(string title) { lock (_gate) { var t = new Todo(_next++, title); _items.Add(t); return t; } }
    public bool Remove(int id) { lock (_gate) return _items.RemoveAll(t => t.Id == id) > 0; }
}

public class NotFoundException(string message) : Exception(message);

public class NotFoundHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct)
    {
        if (ex is not NotFoundException) return false;
        ctx.Response.StatusCode = 404;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = ctx,
            ProblemDetails = new ProblemDetails { Status = 404, Title = "Not found", Detail = ex.Message }
        });
    }
}

public static class Exercises
{
    // Exercise 1: route and query parameters.
    public static void MapRoutes(WebApplication app)
    {
        app.MapGet("/hello/{name}", (string name) => $"hello {name}");
        app.MapGet("/search", (string? q, int page = 1) => $"q={q ?? "-"} page={page}");
    }

    // Exercise 2: a CRUD group backed by a DI service.
    public static void MapCrud(WebApplication app)
    {
        var todos = app.MapGroup("/todos");
        todos.MapGet("/", (ITodoStore s) => s.All());
        todos.MapGet("/{id:int}", Results<Ok<Todo>, NotFound> (int id, ITodoStore s) =>
            s.Find(id) is { } t ? TypedResults.Ok(t) : TypedResults.NotFound());
        todos.MapPost("/", (CreateTodo dto, ITodoStore s) =>
        {
            var t = s.Add(dto.Title);
            return TypedResults.Created($"/todos/{t.Id}", t);
        });
        todos.MapDelete("/{id:int}", (int id, ITodoStore s) => s.Remove(id) ? Results.NoContent() : Results.NotFound());
    }

    // Exercise 3: built-in validation of DataAnnotations (.NET 10+) with ProblemDetails.
    public static void AddValidatedTodos(IServiceCollection services)
    {
        services.AddValidation();
        services.AddProblemDetails();
    }

    public static void MapValidated(WebApplication app) =>
        app.MapPost("/todos", (NewTodo dto) => TypedResults.Created("/todos/1", new Todo(1, dto.Title)));

    // Exercise 4: an endpoint filter sees typed arguments and can short-circuit.
    public static void MapFiltered(WebApplication app) =>
        app.MapPost("/filtered", (string v) => v).AddEndpointFilter(async (ctx, next) =>
        {
            if (ctx.GetArgument<string>(0) == "bad") return Results.BadRequest("filtered out");
            return await next(ctx);
        });

    // Exercise 5: correlation id middleware and a centralized exception mapping.
    public static void AddErrorHandling(IServiceCollection services)
    {
        services.AddProblemDetails();
        services.AddExceptionHandler<NotFoundHandler>();
    }

    public static void MapOrders(WebApplication app)
    {
        app.UseExceptionHandler();
        app.Use(async (ctx, next) =>
        {
            var id = ctx.Request.Headers["X-Request-Id"].FirstOrDefault() ?? Guid.NewGuid().ToString("N")[..8];
            ctx.Response.Headers["X-Request-Id"] = id;
            await next(ctx);
        });
        app.Map("/health", () => Results.Text("ok"));
        app.MapGet("/orders/{id:int}", (int id) =>
            id == 42 ? Results.Ok(new { id }) : throw new NotFoundException($"Order {id} not found"));
        app.MapGet("/crash", IResult () => throw new InvalidOperationException("secret details"));
    }
}
