---
title: "06 · Базы данных: продвинутая теория"
lang: ru
track: cloud
kind: module
doc: advanced
slug: 06-databases
part: 2
tags: [databases, azure-sql, cosmos-db, partitioning, transient-errors]
versions: "Azure SQL Database; Azure Cosmos DB for NoSQL; Azure Database for PostgreSQL; .NET 11"
status: draft
updated: 2026-12-08
---

# 06 · Базы данных: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Ключ партиции

Элементы с одним значением ключа образуют логическую партицию; логические партиции распределяются по физическим. Пределы: 20 ГБ на логическую партицию и 10 000 RU/s на физическую (она хранит до 50 ГБ). Модель распределения 1000 записей по четырём партициям:

```csharp
// 1000 writes: each has a user, a country and a date.
var writes = Enumerable.Range(0, 1000)
    .Select(i => (User: $"user-{i}", Country: i % 10 < 8 ? "DE" : "FR", Date: "2026-12-07"));

Show("by user", writes.Select(w => w.User));
Show("by country", writes.Select(w => w.Country));
Show("by date", writes.Select(w => w.Date));

void Show(string label, IEnumerable<string> keys)
{
    var load = new int[4];
    foreach (var key in keys) load[Partition(key, load.Length)]++;
    Console.WriteLine($"{label,-11} busiest partition takes {load.Max() / 10.0:0}% of writes");
}

// A stable hash: string.GetHashCode differs between runs.
static int Partition(string key, int count) =>
    (int)(BitConverter.ToUInt32(SHA256.HashData(Encoding.UTF8.GetBytes(key))) % (uint)count);
```

```text
by user     busiest partition takes 26% of writes
by country  busiest partition takes 100% of writes
by date     busiest partition takes 100% of writes
```

У страны всего два значения, и здесь оба попали в одну партицию. Ключ с множеством значений и ровной нагрузкой масштабируется; страна и особенно текущая дата — нет. Ключ нельзя изменить на месте: данные переносят в новый контейнер.

## Request units

Request unit (RU) — условная цена операции. Точечное чтение элемента в 1 КБ стоит 1 RU; записи и запросы дороже.

| Режим пропускной способности | Оплата |
|---|---|
| Provisioned | за назначенные RU/s по часам, шаг 100 |
| Autoscale | пропускная способность меняется по нагрузке в заданных пределах |
| Serverless | за израсходованные RU |

Арифметика бюджета (цена запроса здесь выбрана для примера):

```csharp
const int provisioned = 400; // RU per second
var costs = new Dictionary<string, int> { ["point read"] = 1, ["query across partitions"] = 50 };
foreach (var (operation, cost) in costs)
    Console.WriteLine($"{operation}: up to {provisioned / cost} per second, the rest get 429");
```

```text
point read: up to 400 per second, the rest get 429
query across partitions: up to 8 per second, the rest get 429
```

Запрос без ключа партиции обходит все партиции и дорожает вместе с ростом данных. Смотрите фактическую цену запроса, а не угадывайте.

## Уровни согласованности

| Уровень (от строгого к слабому) | Гарантия простыми словами |
|---|---|
| Strong | читается последняя подтверждённая запись |
| Bounded staleness | отставание ограничено числом версий или временем |
| Session | клиент видит свои записи в пределах сессии |
| Consistent prefix | видны записи в порядке, без «дыр» (для транзакционных пакетов) |
| Eventual | копии сходятся когда-нибудь, порядок не гарантирован |

Чтение на Strong и Bounded staleness стоит примерно вдвое больше RU. Выбирайте самый слабый уровень, при котором приложение ведёт себя верно.

> ⚠️ Проверить: 

## Временные ошибки

Облачные базы переконфигурируются, обновляются и переключаются; соединение иногда рвётся. Azure SQL сообщает об этом кодами вроде `40613` («база сейчас недоступна, повторите позже») и `40501` («сервис занят»). Рекомендация: первая пауза 5 секунд, дальше экспоненциально, не больше 60. Модель:

```csharp
var attempt = 0;
var result = await WithRetry(() =>
{
    // The first connections to a paused serverless database fail with 40613.
    if (++attempt < 4) throw new TransientException(40613);
    return Task.FromResult("connected");
});
Console.WriteLine($"{result} on attempt {attempt}");

static async Task<T> WithRetry<T>(Func<Task<T>> action, int maxAttempts = 6)
{
    var delay = TimeSpan.FromSeconds(5);
    for (var i = 1; ; i++)
    {
        try { return await action(); }
        catch (TransientException e) when (i < maxAttempts)
        {
            Console.WriteLine($"error {e.Number}, next try in {delay.TotalSeconds} s");
            await Task.Delay(delay / 1000); // shortened for the demo
            delay = TimeSpan.FromSeconds(Math.Min(delay.TotalSeconds * 2, 60));
        }
    }
}

sealed class TransientException(int number) : Exception { public int Number => number; }
```

```text
error 40613, next try in 5 s
error 40613, next try in 10 s
error 40613, next try in 20 s
connected on attempt 4
```

Тот же `40613` получает первое подключение к приостановленной serverless-базе: auto-pause (по умолчанию после 60 минут простоя в General Purpose) экономит деньги, но первое обращение должно уметь повторить. В коде используйте готовое: стратегии повторов EF Core и SqlClient или библиотеку [Polly](../../../csharp/libraries/polly/overview.ru.md).

Повторяйте целую транзакцию, а не одну команду из неё. Если результат фиксации неизвестен, повтор без идемпотентности может выполнить операцию дважды.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [04 · Хранилище](../../modules/04-storage/overview.ru.md)
- [Репликация и партиционирование](../../../system-design/modules/06-replication-and-partitioning/overview.ru.md)
- [Согласованность](../../../system-design/modules/07-consistency-and-cap/overview.ru.md)
- [Microsoft SQL Server](../../../mssql/modules/01-mssql-basics/overview.ru.md)

## Источники

- [Cosmos DB consistency levels](https://learn.microsoft.com/en-us/azure/cosmos-db/consistency-levels)
- [Request units](https://learn.microsoft.com/en-us/azure/cosmos-db/request-units)
- [Partitioning](https://learn.microsoft.com/en-us/azure/cosmos-db/partitioning-overview)
- [Cosmos DB limits](https://learn.microsoft.com/en-us/azure/cosmos-db/concepts-limits)
- [vCore service tiers](https://learn.microsoft.com/en-us/azure/azure-sql/database/service-tiers-sql-database-vcore)
- [Serverless compute](https://learn.microsoft.com/en-us/azure/azure-sql/database/serverless-tier-overview)
- [Common connection errors](https://learn.microsoft.com/en-us/azure/azure-sql/database/troubleshoot-common-errors-issues)
- [Automated backups](https://learn.microsoft.com/en-us/azure/azure-sql/database/automated-backups-overview)
- [PostgreSQL flexible server](https://learn.microsoft.com/en-us/azure/postgresql/flexible-server/overview)
