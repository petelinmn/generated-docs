---
title: "Microsoft.Data.SqlClient: expert"
lang: en
track: mssql
kind: library
doc: expert
slug: sqlclient
part: 2
tags: [mssql,ado-net,sqlclient,connection-pool,parameters]
versions: "Microsoft.Data.SqlClient 8.0.0, .NET 11"
status: draft
updated: 2026-12-01
---

# Microsoft.Data.SqlClient: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Retries

There is configurable retry logic for connections and commands:

```csharp
c.RetryLogicProvider = SqlConfigurableRetryFactory.CreateExponentialRetryProvider(
    new SqlRetryLogicOption
    {
        NumberOfTries = 3,
        DeltaTime = TimeSpan.FromSeconds(1),
        MaxTimeInterval = TimeSpan.FromSeconds(5),
    });
```

Retry only what is safe to run twice.

## Parameter types

Set type and size explicitly. `AddWithValue` infers the type from the value: a string becomes `nvarchar`, and comparing it with a `varchar` column may disable an [index seek](../../modules/05-indexes/advanced.en.md); differing string lengths breed different plans.

## Gotchas

- `localhost` and `127.0.0.1` may reach different processes.
- `Encrypt=True` by default: old connection strings to a server without a trusted certificate stop working.
- A forgotten reader or connection exhausts the pool.
- After a timeout the connection stays open, but check the transaction state.

## Trade-offs

| Choice | When |
|---|---|
| plain SqlClient | maximum control, TVPs, bulk |
| [Dapper](../dapper/overview.en.md) | your own SQL without manual mapping |
| [EF Core](../../../csharp/modules/15-ef-core/overview.en.md) | a model, migrations, LINQ |

## Interview questions

**1. How does the pool work?**

<details><summary>Answer</summary>

It reuses connections by connection string.

</details>

**2. Why parameters?**

<details><summary>Answer</summary>

Injection protection and plan reuse.

</details>

**3. What is wrong with `AddWithValue`?**

<details><summary>Answer</summary>

Type and length are inferred from the value.

</details>

**4. The default command timeout?**

<details><summary>Answer</summary>

30 seconds.

</details>

**5. How do you insert 100 thousand rows quickly?**

<details><summary>Answer</summary>

`SqlBulkCopy` or a table-valued parameter.

</details>

**6. What is `SqlException.Number` for a deadlock?**

<details><summary>Answer</summary>

1205\.

</details>

**7. Must a command be given the transaction?**

<details><summary>Answer</summary>

Yes.

</details>

**8. Trick: is it safe to retry an `INSERT` after a drop?**

<details><summary>Answer</summary>

You do not know whether it ran; idempotency is needed.

</details>

**9. What is MARS?**

<details><summary>Answer</summary>

Several active result sets on a connection; off by default.

</details>

**10. Why not keep one connection for the application?**

<details><summary>Answer</summary>

It is not meant for concurrent use.

</details>

## Cheat sheet

- `await using`.
- Parameters with type and size.
- Pass the transaction to the command.

## Sources

- [Configurable retry logic](https://learn.microsoft.com/sql/connect/ado-net/configurable-retry-logic)
- [SqlParameterCollection.AddWithValue](https://learn.microsoft.com/dotnet/api/microsoft.data.sqlclient.sqlparametercollection.addwithvalue)

## Related materials

- [Performance](../../modules/09-performance-plans/overview.en.md)
