// Task 01: each problem is shown on the original code and checked on the fixed one.
using Review.Shared;
using Old = Original;
using New = Fixed;

public class UserCardTests : BunitContext
{
    private sealed class FakeApi : IUserApi
    {
        public List<TaskCompletionSource<User>> Calls { get; } = [];

        public Task<User> GetAsync(int id, CancellationToken cancellationToken = default)
        {
            var call = new TaskCompletionSource<User>();
            Calls.Add(call);
            return call.Task;
        }
    }

    private readonly FakeApi _api = new();

    public UserCardTests() => Services.AddSingleton<IUserApi>(_api);

    [Fact]
    public void The_original_ignores_a_new_user_id()
    {
        var cut = Render<Old.UserCard>(p => p.Add(c => c.UserId, 1));
        _api.Calls[0].SetResult(new User(1, "Ann", "first"));
        cut.WaitForAssertion(() => Assert.Equal("Ann", cut.Find("h2").TextContent));

        cut.Render(p => p.Add(c => c.UserId, 2));

        Assert.Single(_api.Calls);
        Assert.Equal("Ann", cut.Find("h2").TextContent);
    }

    [Fact]
    public void The_fixed_card_reloads_and_ignores_a_late_reply()
    {
        var cut = Render<New.UserCard>(p => p.Add(c => c.UserId, 1));
        cut.Render(p => p.Add(c => c.UserId, 2));
        cut.Find(".loading");

        _api.Calls[1].SetResult(new User(2, "Bob", "second"));
        cut.WaitForAssertion(() => Assert.Equal("Bob", cut.Find("h2").TextContent));

        // the reply to the first request comes last
        _api.Calls[0].SetResult(new User(1, "Ann", "first"));
        Assert.Equal("Bob", cut.Find("h2").TextContent);
    }

    [Fact]
    public void The_biography_is_rendered_as_markup_by_the_original()
    {
        var user = new User(1, "Ann", "<img src=x onerror=alert(1)>");

        var original = Render<Old.UserCard>(p => p.Add(c => c.UserId, 1));
        _api.Calls[0].SetResult(user);
        original.WaitForAssertion(() => Assert.Single(original.FindAll(".bio img")));

        var fixedCard = Render<New.UserCard>(p => p.Add(c => c.UserId, 1));
        _api.Calls[1].SetResult(user);
        fixedCard.WaitForAssertion(() => Assert.Equal(user.Bio, fixedCard.Find(".bio").TextContent));
        Assert.Empty(fixedCard.FindAll(".bio img"));
    }

    [Fact]
    public void A_failure_is_not_shown_by_the_original()
    {
        var original = Render<Old.UserCard>(p => p.Add(c => c.UserId, 1));
        _api.Calls[0].SetException(new HttpRequestException("down"));
        Assert.ThrowsAny<Exception>(() => original.WaitForAssertion(() => original.Find("h2")));

        var fixedCard = Render<New.UserCard>(p => p.Add(c => c.UserId, 1));
        _api.Calls[1].SetException(new HttpRequestException("down"));
        fixedCard.WaitForAssertion(() => Assert.Equal("Failed to load", fixedCard.Find(".error").TextContent));
    }
}
