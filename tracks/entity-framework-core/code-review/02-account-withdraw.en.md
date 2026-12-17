---
title: "02 · Withdrawing from an account"
lang: en
track: entity-framework-core
kind: code-review
doc: task
slug: 02-account-withdraw
part: 2
tags: [code-review]
versions: ".NET 11, EF Core 11, SQLite, xUnit v3"
status: draft
updated: 2026-12-16
---


# 02 · Withdrawing from an account 🟡

🌐 [Русский](02-account-withdraw.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A service withdraws money from an account; requests arrive concurrently. Requirements:

- The balance (in cents) never goes negative.
- `Withdraw` returns `true` when the money was taken and `false` when there are insufficient funds or no such account.
- Two concurrent requests must not both withdraw the same remaining balance.

## Code

`AccountWithdraw.cs`:

```csharp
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
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**2 problems:** 1 blocker and 1 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 20 · blocker · the check and the change are not atomic**

The balance is read, checked in the application, changed and written back. Between the read and the write another request reads the same value: both see 100, both withdraw 80 and the database ends with 20 after 160 were paid out (a lost update). The operation must be atomic in the database: `ExecuteUpdate` with the condition `BalanceCents >= @amount`, or a concurrency token (`IsRowVersion`/`[ConcurrencyCheck]`) and a retry on `DbUpdateConcurrencyException`.

**PR comment:** "Blocker: a lost balance update"

</details>

<details><summary>Problem 2</summary>

**Line 26 · important · a negative amount tops the account up**

`amountCents` is not validated: `Withdraw(1, -50)` subtracts minus fifty, that is it increases the balance, and returns `true`. Require `amountCents > 0`.

**PR comment:** "Check `amountCents > 0`"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 21.** The check looks like a possible `null` dereference, but the `||` operator does not evaluate the right side when `account` is `null`. There is no bug here.

</details>

<details><summary>Comments that do not count</summary>

If a log entry and the balance change must go together, wrap both in a transaction (`BeginTransactionAsync`). SQLite serializes writers; on other databases the isolation level has to be chosen.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/Fixed/AccountWithdraw.cs](code/Fixed/AccountWithdraw.cs), [code/Tests/AccountWithdrawTests.cs](code/Tests/AccountWithdrawTests.cs).

```bash
cd tracks/entity-framework-core/code-review/code
dotnet test --filter "FullyQualifiedName~AccountWithdrawTests"
```

</details>

<details><summary>Related materials</summary>

- [Concurrency](../modules/09-concurrency/overview.en.md)
- [Transactions](../modules/10-transactions/overview.en.md)
- [Change tracking](../modules/08-change-tracking/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Handling concurrency conflicts](https://learn.microsoft.com/en-us/ef/core/saving/concurrency)
- [ExecuteUpdate and ExecuteDelete](https://learn.microsoft.com/en-us/ef/core/saving/execute-insert-update-delete)
- [Transactions](https://learn.microsoft.com/en-us/ef/core/saving/transactions)

</details>
