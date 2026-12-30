using System.Net;
using System.Net.Http.Json;
using Examples;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace Tests;

public class HelloTests
{
    [Theory]
    [InlineData("/", "hello")]
    [InlineData("/hello/Ann", "hello Ann")]
    [InlineData("/items/5", "item 5")]
    public async Task Get_returns_text(string url, string expected)
    {
        await using var app = await TestApp.StartAsync(a => a.MapHello());
        Assert.Equal(expected, await app.GetTestClient().GetStringAsync(url, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Route_constraint_does_not_match_text()
    {
        await using var app = await TestApp.StartAsync(a => a.MapHello());
        var response = await app.GetTestClient().GetAsync("/items/abc", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}

public class SearchTests
{
    [Theory]
    [InlineData("/search", "q=- page=1")]
    [InlineData("/search?q=net&page=2", "q=net page=2")]
    public async Task Query_parameters(string url, string expected)
    {
        await using var app = await TestApp.StartAsync(a => a.MapSearch());
        Assert.Equal(expected, await app.GetTestClient().GetStringAsync(url, TestContext.Current.CancellationToken));
    }
}

public class TodoTests
{
    [Fact]
    public async Task Create_read_delete()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var app = await TestApp.StartAsync(a => a.MapTodos(), s => s.AddSingleton<ITodoStore, TodoStore>());
        var http = app.GetTestClient();

        var created = await http.PostAsJsonAsync("/todos", new CreateTodo("write docs"), ct);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("/todos/1", created.Headers.Location!.OriginalString);
        Assert.Equal(new Todo(1, "write docs"), await http.GetFromJsonAsync<Todo>("/todos/1", ct));
        Assert.Equal(HttpStatusCode.NoContent, (await http.DeleteAsync("/todos/1", ct)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await http.GetAsync("/todos/1", ct)).StatusCode);
    }
}

public class MiddlewareTests
{
    [Fact]
    public async Task Code_runs_before_and_after_the_endpoint()
    {
        var log = new List<string>();
        await using var app = await TestApp.StartAsync(a =>
        {
            a.UseTracing(log);
            a.MapHello();
        });

        await app.GetTestClient().GetAsync("/", TestContext.Current.CancellationToken);

        Assert.Equal(["before /", "after 200"], log);
    }
}
