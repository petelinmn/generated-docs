using Chat.Examples;
using Chat.Solutions;
using Microsoft.Extensions.Time.Testing;

namespace Chat.Tests;

public class ConversationTests
{
    [Fact]
    public void A_resend_returns_the_same_message()
    {
        var chat = new Conversation();
        var id = Guid.NewGuid();

        var first = chat.Append(id, "ann", "hi");
        var again = chat.Append(id, "ann", "hi");

        Assert.Same(first, again);
        Assert.Single(chat.After(0));
    }

    [Fact]
    public async Task Concurrent_senders_get_consecutive_numbers()
    {
        var chat = new Conversation();
        await Task.WhenAll(Enumerable.Range(0, 200).Select(i =>
            Task.Run(() => chat.Append(Guid.NewGuid(), "u", i.ToString()), TestContext.Current.CancellationToken)));

        Assert.Equal(Enumerable.Range(1, 200).Select(i => (long)i), chat.After(0, 500).Select(m => m.Seq));
    }

    [Fact]
    public void Sync_returns_only_newer_messages()
    {
        var chat = new Conversation();
        for (var i = 1; i <= 5; i++) chat.Append(Guid.NewGuid(), "ann", i.ToString());

        Assert.Equal(["4", "5"], chat.After(3).Select(m => m.Text));
    }
}

public class ReceiptsTests
{
    [Fact]
    public void Watermarks_never_move_back()
    {
        var receipts = new Receipts();
        receipts.Read("bob", 5);
        receipts.Read("bob", 3);                 // a late receipt

        Assert.Equal(2, receipts.Unread("bob", 7));
        Assert.Equal(5, receipts.DeliveredUpTo("bob"));
        Assert.True(receipts.IsReadByAll(5, ["bob"]));
        Assert.False(receipts.IsReadByAll(5, ["bob", "cat"]));
    }
}

public class PresenceTests
{
    [Fact]
    public void A_silent_connection_expires()
    {
        var clock = new FakeTimeProvider();
        var presence = new Presence(clock, TimeSpan.FromSeconds(30));
        presence.Beat("ann", "phone", "gw-1");
        presence.Beat("ann", "laptop", "gw-2");

        clock.Advance(TimeSpan.FromSeconds(20));
        presence.Beat("ann", "laptop", "gw-2");
        clock.Advance(TimeSpan.FromSeconds(15));

        Assert.Equal(["gw-2"], presence.GatewaysOf("ann"));
    }
}

public class InboxTests
{
    private static Message M(long seq) => new(seq, Guid.NewGuid(), "ann", seq.ToString());

    [Fact]
    public void A_gap_is_reported_and_filled_later()
    {
        var inbox = new ClientInbox();

        Assert.Null(inbox.Receive(M(1)));
        Assert.Equal(1, inbox.Receive(M(3)));    // 2 is missing
        Assert.Null(inbox.Receive(M(2)));
        Assert.Null(inbox.Receive(M(2)));        // delivered twice

        Assert.Equal([1L, 2L, 3L], inbox.Shown.Select(m => m.Seq));
    }
}

public class SolutionsTests
{
    [Fact]
    public void Direct_chat_id_is_symmetric() =>
        Assert.Equal(Exercises.DirectChatId("bob", "ann"), Exercises.DirectChatId("ann", "bob"));

    [Fact]
    public void Recipients_are_grouped_by_gateway()
    {
        var map = new Dictionary<string, string[]> { ["a"] = ["g1"], ["b"] = ["g1", "g2"], ["c"] = [] };

        var routes = Exercises.Route(["a", "b", "c"], u => map[u], out var offline);

        Assert.Equal(["a", "b"], routes["g1"]);
        Assert.Equal(["b"], routes["g2"]);
        Assert.Equal(["c"], offline);
    }

    [Fact]
    public void Storage_estimate() =>
        Assert.Equal(21.9, Exercises.TerabytesPerYear(1_000_000_000, 20, 3), 1);
}

public class ReconnectTests
{
    [Fact]
    public void Delays_stay_under_a_ceiling_that_grows_up_to_the_cap()
    {
        var random = new Random(1);

        for (var attempt = 0; attempt < 20; attempt++)
        {
            var delay = ReconnectDelay.For(attempt, random);
            Assert.InRange(delay.TotalSeconds, 0, Math.Min(60, Math.Pow(2, attempt)));
        }
    }

    [Fact]
    public void Clients_of_the_same_attempt_are_spread_out()
    {
        var random = new Random(1);

        var delays = Enumerable.Range(0, 1_000).Select(_ => ReconnectDelay.For(5, random).TotalSeconds).ToList();

        Assert.InRange(delays.Count(d => d < 16), 400, 600);   // the ceiling is 32 s
    }
}
