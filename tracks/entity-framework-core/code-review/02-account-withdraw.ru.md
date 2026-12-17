---
title: "02 · Снятие со счёта"
lang: ru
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


# 02 · Снятие со счёта 🟡

🌐 **Русский** · [English](02-account-withdraw.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Сервис списывает деньги со счёта; запросы приходят одновременно. Требования:

- Баланс (в копейках) никогда не уходит в минус.
- `Withdraw` возвращает `true`, если деньги списаны, и `false`, если средств не хватает или счёта нет.
- Два одновременных запроса не должны оба списать один и тот же остаток.

## Код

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

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**2 проблемы:** 1 блокер и 1 важная. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 20 · блокер · проверка и изменение не атомарны**

Баланс читается, проверяется в приложении, меняется и записывается обратно. Между чтением и записью другой запрос успевает прочитать то же значение: оба видят 100, оба списывают по 80, и в базе остаётся 20 при выданных 160 (потерянное обновление). Нужна атомарная операция в самой базе: `ExecuteUpdate` с условием `BalanceCents >= @amount`, либо токен конкурентности (`IsRowVersion`/`[ConcurrencyCheck]`) и повтор при `DbUpdateConcurrencyException`.

**Комментарий к PR:** «Блокер: потерянное обновление баланса»

</details>

<details><summary>Проблема 2</summary>

**Строка 26 · важно · отрицательная сумма пополняет счёт**

`amountCents` не проверяется: `Withdraw(1, -50)` вычитает минус пятьдесят, то есть увеличивает баланс и возвращает `true`. Нужно требовать `amountCents > 0`.

**Комментарий к PR:** «Проверь `amountCents > 0`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 21.** Проверка выглядит как возможное обращение к `null`, но оператор `||` не вычисляет правую часть, если `account` равен `null`. Здесь ошибки нет.

</details>

<details><summary>Замечания вне счёта</summary>

Если нужна запись в журнал и изменение баланса одновременно, обе операции оборачивают в транзакцию (`BeginTransactionAsync`). У SQLite транзакции сериализуются, а у других баз уровень изоляции придётся выбирать.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/Fixed/AccountWithdraw.cs](code/Fixed/AccountWithdraw.cs), [code/Tests/AccountWithdrawTests.cs](code/Tests/AccountWithdrawTests.cs).

```bash
cd tracks/entity-framework-core/code-review/code
dotnet test --filter "FullyQualifiedName~AccountWithdrawTests"
```

</details>

<details><summary>Связанные материалы</summary>

- [Конкурентный доступ](../modules/09-concurrency/overview.ru.md)
- [Транзакции](../modules/10-transactions/overview.ru.md)
- [Отслеживание изменений](../modules/08-change-tracking/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Handling concurrency conflicts](https://learn.microsoft.com/en-us/ef/core/saving/concurrency)
- [ExecuteUpdate and ExecuteDelete](https://learn.microsoft.com/en-us/ef/core/saving/execute-insert-update-delete)
- [Transactions](https://learn.microsoft.com/en-us/ef/core/saving/transactions)

</details>
