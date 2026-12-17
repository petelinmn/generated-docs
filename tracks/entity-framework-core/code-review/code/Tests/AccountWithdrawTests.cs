// Task 02: each problem is shown on the original code and checked on the fixed one.
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Old = Review.Accounts;
using New = Review.Accounts.Fixed;

public class AccountWithdrawTests : IDisposable
{
    private readonly string _file = Path.Combine(Path.GetTempPath(), $"review-{Guid.NewGuid():N}.db");

    public void Dispose()
    {
        foreach (var path in Directory.GetFiles(Path.GetTempPath(), Path.GetFileName(_file) + "*"))
        {
            File.Delete(path);
        }
    }

    // Makes two contexts reach SaveChanges together, as two simultaneous requests would
    private sealed class MeetBeforeSave : SaveChangesInterceptor
    {
        private int _arrived;
        private readonly TaskCompletionSource _both = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            if (Interlocked.Increment(ref _arrived) == 2)
            {
                _both.SetResult();
            }
            await Task.WhenAny(_both.Task, Task.Delay(1000, CancellationToken.None));
            return result;
        }
    }

    private DbContextOptions<T> Options<T>(string name, params IInterceptor[] interceptors) where T : DbContext =>
        new DbContextOptionsBuilder<T>().UseSqlite($"Data Source={_file}-{name};Pooling=False").AddInterceptors(interceptors).Options;

    private static async Task<long> Balance<T>(DbContextOptions<T> options, Func<T, IQueryable<long>> read) where T : DbContext
    {
        await using var db = (T)Activator.CreateInstance(typeof(T), options)!;
        return await read(db).SingleAsync();
    }

    [Fact]
    public async Task Two_simultaneous_withdrawals_both_succeed_in_the_original()
    {
        var meet = new MeetBeforeSave();
        var options = Options<Old.BankDb>("race", meet);
        await using (var setup = new Old.BankDb(Options<Old.BankDb>("race")))
        {
            await setup.Database.EnsureCreatedAsync();
            setup.Accounts.Add(new Old.Account { Id = 1, BalanceCents = 100 });
            await setup.SaveChangesAsync();
        }

        async Task<bool> Request()
        {
            await using var db = new Old.BankDb(options);
            return await Old.Bank.Withdraw(db, 1, 80);
        }

        var results = await Task.WhenAll(Request(), Request());

        Assert.Equal([true, true], results);
        // 160 withdrawn from 100, and the balance shows only one of the withdrawals
        Assert.Equal(20, await Balance(options, db => db.Accounts.Select(a => a.BalanceCents)));
    }

    [Fact]
    public async Task The_fixed_withdrawal_lets_only_one_through()
    {
        var options = Options<New.BankDb>("fixed");
        await using (var setup = new New.BankDb(options))
        {
            await setup.Database.EnsureCreatedAsync();
            setup.Accounts.Add(new New.Account { Id = 1, BalanceCents = 100 });
            await setup.SaveChangesAsync();
        }

        async Task<bool> Request()
        {
            await using var db = new New.BankDb(options);
            return await New.Bank.Withdraw(db, 1, 80);
        }

        var results = await Task.WhenAll(Request(), Request());

        Assert.Equal([false, true], results.Order());
        Assert.Equal(20, await Balance(options, db => db.Accounts.Select(a => a.BalanceCents)));
    }

    [Fact]
    public async Task A_negative_amount_adds_money_in_the_original()
    {
        var options = Options<Old.BankDb>("negative");
        await using var db = new Old.BankDb(options);
        await db.Database.EnsureCreatedAsync();
        db.Accounts.Add(new Old.Account { Id = 1, BalanceCents = 100 });
        await db.SaveChangesAsync();

        Assert.True(await Old.Bank.Withdraw(db, 1, -50));
        Assert.Equal(150, db.Accounts.Single().BalanceCents);

        var fixedOptions = Options<New.BankDb>("negative-fixed");
        await using var fixedDb = new New.BankDb(fixedOptions);
        await fixedDb.Database.EnsureCreatedAsync();
        fixedDb.Accounts.Add(new New.Account { Id = 1, BalanceCents = 100 });
        await fixedDb.SaveChangesAsync();
        Assert.False(await New.Bank.Withdraw(fixedDb, 1, -50));
        Assert.False(await New.Bank.Withdraw(fixedDb, 2, 10));
    }
}
