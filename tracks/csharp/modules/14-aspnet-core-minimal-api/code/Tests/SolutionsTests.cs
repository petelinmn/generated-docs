using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Solutions;

namespace Tests;

public class SolutionsTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task S01_routes_and_query()
    {
        await using var app = await TestApp.StartAsync(Exercises.MapRoutes);
        var http = app.GetTestClient();

        Assert.Equal("hello Ann", await http.GetStringAsync("/hello/Ann", Ct));
        Assert.Equal("q=- page=1", await http.GetStringAsync("/search", Ct));
        Assert.Equal(HttpStatusCode.BadRequest, (await http.GetAsync("/search?page=abc", Ct)).StatusCode);
    }

    [Fact]
    public async Task S02_crud()
    {
        await using var app = await TestApp.StartAsync(Exercises.MapCrud, s => s.AddSingleton<ITodoStore, TodoStore>());
        var http = app.GetTestClient();

        var created = await http.PostAsJsonAsync("/todos", new CreateTodo("write docs"), Ct);
        Assert.Equal("{\"id\":1,\"title\":\"write docs\"}", await created.Content.ReadAsStringAsync(Ct));
        Assert.Equal(HttpStatusCode.NotFound, (await http.GetAsync("/todos/99", Ct)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await http.DeleteAsync("/todos/1", Ct)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await http.DeleteAsync("/todos/1", Ct)).StatusCode);
    }

    [Fact]
    public async Task S03_validation_returns_problem_details()
    {
        await using var app = await TestApp.StartAsync(Exercises.MapValidated, Exercises.AddValidatedTodos);
        var response = await app.GetTestClient().PostAsJsonAsync("/todos", new { title = "" }, Ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(Ct));
        Assert.Equal("The Title field is required.", json.RootElement.GetProperty("errors").GetProperty("Title")[0].GetString());
    }

    [Theory]
    [InlineData("good", HttpStatusCode.OK, "good")]
    [InlineData("bad", HttpStatusCode.BadRequest, "\"filtered out\"")]
    public async Task S04_endpoint_filter(string value, HttpStatusCode status, string body)
    {
        await using var app = await TestApp.StartAsync(Exercises.MapFiltered);
        var response = await app.GetTestClient().PostAsync($"/filtered?v={value}", null, Ct);

        Assert.Equal(status, response.StatusCode);
        Assert.Equal(body, await response.Content.ReadAsStringAsync(Ct));
    }

    [Fact]
    public async Task S05_errors_and_request_id()
    {
        await using var app = await TestApp.StartAsync(Exercises.MapOrders, Exercises.AddErrorHandling);
        var http = app.GetTestClient();

        using var request = new HttpRequestMessage(HttpMethod.Get, "/orders/42");
        request.Headers.Add("X-Request-Id", "abc");
        var found = await http.SendAsync(request, Ct);
        Assert.Equal(HttpStatusCode.OK, found.StatusCode);
        Assert.Equal("abc", Assert.Single(found.Headers.GetValues("X-Request-Id")));

        var missing = await http.GetAsync("/orders/7", Ct);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Contains("Order 7 not found", await missing.Content.ReadAsStringAsync(Ct));

        var crash = await http.GetAsync("/crash", Ct);
        Assert.Equal(HttpStatusCode.InternalServerError, crash.StatusCode);
        Assert.DoesNotContain("secret details", await crash.Content.ReadAsStringAsync(Ct));

        Assert.Equal("ok", await http.GetStringAsync("/health", Ct));
    }
}
