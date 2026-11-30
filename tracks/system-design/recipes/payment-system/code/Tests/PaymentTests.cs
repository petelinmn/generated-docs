using Payments.Examples;
using Payments.Solutions;

namespace Payments.Tests;

public class IdempotencyTests
{
    private static readonly PaymentRequest Request = new("ann", 1_000, "EUR");

    [Fact]
    public void A_retry_returns_the_first_payment()
    {
        var api = new PaymentApi();

        var first = api.Create("k1", Request);
        var retry = api.Create("k1", Request);

        Assert.Equal(PaymentApi.Outcome.Replayed, retry.Outcome);
        Assert.Equal(first.Payment.Id, retry.Payment.Id);
        Assert.Equal(1, api.Created);
    }

    [Fact]
    public void Reusing_a_key_for_other_data_is_refused()
    {
        var api = new PaymentApi();
        api.Create("k1", Request);

        Assert.Equal(PaymentApi.Outcome.KeyReused, api.Create("k1", Request with { AmountCents = 2_000 }).Outcome);
    }

    [Fact]
    public async Task Concurrent_retries_create_one_payment()
    {
        var api = new PaymentApi();

        await Task.WhenAll(Enumerable.Range(0, 100)
            .Select(_ => Task.Run(() => api.Create("k", Request), TestContext.Current.CancellationToken)));

        Assert.Equal(1, api.Created);
    }
}

public class LedgerTests
{
    private static Ledger Funded()
    {
        var ledger = new Ledger();
        ledger.Transfer("deposit", "bank", "ann", 1_000, allowOverdraft: true);
        return ledger;
    }

    [Fact]
    public void Entries_always_sum_to_zero()
    {
        var ledger = Funded();
        ledger.Transfer("t1", "ann", "shop", 300);

        Assert.Equal(0, ledger.Entries.Sum(e => e.AmountCents));
        Assert.Equal(700, ledger.Balance("ann"));
    }

    [Fact]
    public async Task Concurrent_spending_cannot_overdraw()
    {
        var ledger = Funded();

        var results = await Task.WhenAll(Enumerable.Range(0, 50)
            .Select(i => Task.Run(() => ledger.Transfer($"t{i}", "ann", "shop", 100), TestContext.Current.CancellationToken)));

        Assert.Equal(10, results.Count(ok => ok));
        Assert.Equal(0, ledger.Balance("ann"));
    }

    [Fact]
    public void The_same_transaction_is_posted_once()
    {
        var ledger = Funded();
        ledger.Transfer("t1", "ann", "shop", 300);
        ledger.Transfer("t1", "ann", "shop", 300);

        Assert.Equal(300, ledger.Balance("shop"));
    }
}

public class StateTests
{
    [Fact]
    public void A_late_or_repeated_event_does_not_change_a_final_state()
    {
        var state = PaymentStateMachine.Apply(PaymentState.Pending, PaymentState.Succeeded);

        Assert.Equal(PaymentState.Succeeded, PaymentStateMachine.Apply(state, PaymentState.Failed));
        Assert.Equal(PaymentState.Succeeded, PaymentStateMachine.Apply(state, PaymentState.Pending));
        Assert.True(PaymentStateMachine.IsFinal(state));
    }

    [Fact]
    public void Unknown_can_still_be_resolved() =>
        Assert.Equal(PaymentState.Succeeded, PaymentStateMachine.Apply(PaymentState.Unknown, PaymentState.Succeeded));
}

public class ReconciliationTests
{
    [Fact]
    public void Missing_and_different_records_are_reported()
    {
        var differences = Reconciliation.Compare(
            [new("a", 100), new("b", 200), new("c", 300)],
            [new("a", 100), new("b", 250), new("d", 400)]);

        Assert.Equal(
            [new Difference("b", 200, 250), new Difference("c", 300, null), new Difference("d", null, 400)],
            differences);
    }
}

public class SolutionsTests
{
    [Fact]
    public void Split_keeps_every_cent() => Assert.Equal([34L, 33L, 33L], Exercises.Split(100, 3));

    [Theory]
    [InlineData(40, true)]
    [InlineData(41, false)]
    [InlineData(0, false)]
    public void Refunds_are_limited(long requested, bool allowed) =>
        Assert.Equal(allowed, Exercises.CanRefund(100, [60], requested));

    [Fact]
    public void A_changed_body_fails_verification()
    {
        byte[] secret = [7, 7, 7];
        var signature = Exercises.Sign(secret, "amount=10");

        Assert.True(Exercises.IsGenuine(secret, "amount=10", signature));
        Assert.False(Exercises.IsGenuine(secret, "amount=99", signature));
    }
}
