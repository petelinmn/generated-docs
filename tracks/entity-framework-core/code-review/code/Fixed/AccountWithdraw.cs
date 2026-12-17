using Microsoft.EntityFrameworkCore;

namespace Review.Accounts.Fixed;

public sealed class Account
{
    public int Id { get; set; }
    public long BalanceCents { get; set; }
}

public sealed class BankDb(DbContextOptions<BankDb> options) : DbContext(options)
{
    public DbSet<Account> Accounts => Set<Account>();
}

public static class Bank
{
    public static async Task<bool> Withdraw(BankDb db, int accountId, long amountCents)
    {
        if (amountCents <= 0)
        {
            return false;
        }

        // The check and the change are one atomic UPDATE ... WHERE BalanceCents >= @amount
        var changed = await db.Accounts
            .Where(a => a.Id == accountId && a.BalanceCents >= amountCents)
            .ExecuteUpdateAsync(set => set.SetProperty(a => a.BalanceCents, a => a.BalanceCents - amountCents));
        return changed == 1;
    }
}
