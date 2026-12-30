using System.Net;
using System.Net.Http.Json;
using Examples;

namespace Tests;

// Exercise 1: a smoke test — the app starts and answers.
public class Ex1_Smoke(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task GetTodos_Returns200_Json()
    {
        var r = await factory.CreateClient().GetAsync("/todos", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, r.StatusCode);
        Assert.Equal("application/json", r.Content.Headers.ContentType!.MediaType);
    }
}

// Exercises 2-4 share one factory and one database per class.
public class Ex2To4_Api(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _http = factory.CreateClient();

    // Exercise 2: a round trip through the real pipeline.
    [Fact]
    public async Task Post_Then_Get_RoundTrips()
    {
        var ct = TestContext.Current.CancellationToken;
        var created = await _http.PostAsJsonAsync("/todos", new NewTodo("write docs"), ct);

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var todo = await created.Content.ReadFromJsonAsync<Todo>(ct);
        Assert.Equal("write docs", todo!.Title);
        Assert.Equal($"/todos/{todo.Id}", created.Headers.Location!.OriginalString);

        var fetched = await _http.GetFromJsonAsync<Todo>($"/todos/{todo.Id}", ct);
        Assert.Equal("write docs", fetched!.Title);
    }

    // Exercise 3: the replaced clock reaches the application.
    [Fact]
    public async Task Post_UsesTheInjectedClock()
    {
        var ct = TestContext.Current.CancellationToken;
        var created = await _http.PostAsJsonAsync("/todos", new NewTodo("with fixed time"), ct);
        var todo = await created.Content.ReadFromJsonAsync<Todo>(ct);
        Assert.Equal(ApiFactory.Now, todo!.CreatedAt);
    }

    // Exercise 4: error paths at the boundary.
    [Fact]
    public async Task Post_EmptyTitle_Returns400_WithProblemDetails()
    {
        var ct = TestContext.Current.CancellationToken;
        var r = await _http.PostAsJsonAsync("/todos", new NewTodo(""), ct);
        Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode);
        Assert.Equal("application/problem+json", r.Content.Headers.ContentType!.MediaType);
        Assert.Contains("\"Title\"", await r.Content.ReadAsStringAsync(ct));   // the errors key of the field
    }

    [Fact]
    public async Task Get_Unknown_Returns404() =>
        Assert.Equal(HttpStatusCode.NotFound, (await _http.GetAsync("/todos/999", TestContext.Current.CancellationToken)).StatusCode);

}

// Exercise 5: a fresh factory (and database) per test.
public class Ex5_Isolation : IAsyncLifetime
{
    private ApiFactory _factory = null!;
    public ValueTask InitializeAsync() { _factory = new ApiFactory(); return ValueTask.CompletedTask; }
    public async ValueTask DisposeAsync() => await _factory.DisposeAsync();

    [Fact] public async Task First_SeesOnlyItsOwnData() => await Run("one");
    [Fact] public async Task Second_SeesOnlyItsOwnData() => await Run("two");

    private async Task Run(string title)
    {
        var ct = TestContext.Current.CancellationToken;
        var http = _factory.CreateClient();
        await http.PostAsJsonAsync("/todos", new NewTodo(title), ct);
        var list = await http.GetFromJsonAsync<List<Todo>>("/todos", ct);
        Assert.Single(list!);
        Assert.Equal(title, list![0].Title);
    }
}
