// Example: the application under test — a small Todo API with EF Core and a replaceable clock.
// Module: csharp/17-testing-integration (basics)
// Tests: dotnet test
using System.ComponentModel.DataAnnotations;
using Examples;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDb>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("App") ?? "DataSource=todos.db"));
builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddValidation();
builder.Services.AddProblemDetails();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<AppDb>().Database.EnsureCreated();

app.MapGet("/todos", async (AppDb db, CancellationToken ct) => await db.Todos.OrderBy(t => t.Id).ToListAsync(ct));

app.MapGet("/todos/{id:int}", async (int id, AppDb db, CancellationToken ct) =>
    await db.Todos.FindAsync([id], ct) is { } todo ? Results.Ok(todo) : Results.NotFound());

app.MapPost("/todos", async (NewTodo dto, AppDb db, IClock clock, CancellationToken ct) =>
{
    var todo = new Todo { Title = dto.Title, CreatedAt = clock.UtcNow };
    db.Todos.Add(todo);
    await db.SaveChangesAsync(ct);
    return TypedResults.Created($"/todos/{todo.Id}", todo);
});

app.Run();

namespace Examples
{
    public record NewTodo([property: Required] string Title);

    public class Todo
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class AppDb(DbContextOptions<AppDb> options) : DbContext(options)
    {
        public DbSet<Todo> Todos => Set<Todo>();
    }

    public interface IClock { DateTime UtcNow { get; } }
    public class SystemClock : IClock { public DateTime UtcNow => DateTime.UtcNow; }
}
