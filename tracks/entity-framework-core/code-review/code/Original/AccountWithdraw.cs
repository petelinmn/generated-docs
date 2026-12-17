using Microsoft.EntityFrameworkCore;

namespace Review.Accounts;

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
        var account = await db.Accounts.FindAsync(accountId);
        if (account is null || account.BalanceCents < amountCents)
        {
            return false;
        }

        account.BalanceCents -= amountCents;
        await db.SaveChangesAsync();
        return true;
    }
}
