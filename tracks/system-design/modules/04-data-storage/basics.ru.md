---
title: "Хранение данных: базовая теория"
lang: ru
track: system-design
kind: module
doc: basics
slug: 04-data-storage
part: 1
tags: [data-storage, sql, nosql, index, query-plan, sqlite]
versions: ".NET 11, C# 15, Microsoft.Data.Sqlite 11.0.0 (код проверен запуском на .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Хранение данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [03 · Кэширование](../03-caching/basics.ru.md), основы SQL · **Время:** ~2 ч

## О чём этот модуль

Кэш из [модуля 03](../03-caching/basics.ru.md) снимает с хранилища часть чтений, но сами данные — сообщения, пользователи, чаты — всё равно где-то лежат, и от выбора места зависит почти всё: какие запросы быстрые, какие невозможны, сколько стоит рост. Сменить хранилище позже дорого: меняются запросы, транзакции и эксплуатация. Поэтому выбор начинают не с названия базы данных, а с вопросов: что читаем, по какому ключу, в каком порядке и как часто пишем.

Модуль отвечает на вопросы:

1. **Какие бывают модели хранилищ** и под какие задачи каждая подходит.
2. **Как по сценарию работы выбрать хранилище** (паттерны доступа).
3. **Что такое индекс**, почему он ускоряет чтение на порядки и чем за это платит.

После модуля можно выписать запросы мессенджера, выбрать под них хранилища, увидеть по плану запроса, использует ли база индекс, и измерить разницу. Следующий шаг — [проектирование API](../05-api-design/basics.ru.md): как сервис предоставляет эти данные клиентам.

## Модели хранилищ

Аналогия: для вещей в доме нужны разные ёмкости. Шкаф с полками и ярлыками (реляционная база) удобен для всего, что нужно находить по разным признакам; ячейки с номерами (ключ-значение) — когда номер известен; архив папок (документная база) — когда нужен целый документ; склад для крупногабаритного (объектное хранилище) — когда вещь тяжёлая и ищется по имени. Универсальной ёмкости нет.

```mermaid
flowchart TD
    Q{Какой доступ нужен?}
    Q -->|связи, транзакции, любые запросы| R[Реляционная БД]
    Q -->|по ключу, очень быстро| K[Ключ-значение]
    Q -->|целый вложенный объект| D[Документная БД]
    Q -->|огромный поток записи по ключу| W[Wide-column]
    Q -->|поиск по тексту| S[Поисковый индекс]
    Q -->|большие файлы| O[Объектное хранилище]
```

| Модель | Сильная сторона | Типичное применение | Примеры |
|---|---|---|---|
| Реляционная | связи между таблицами, транзакции, произвольные запросы | основные данные приложения | [PostgreSQL](../../../postgresql/overview.ru.md), SQL Server |
| Ключ-значение | доступ по ключу за доли миллисекунды | кэш, сессии, счётчики | [Redis](../../../redis/overview.ru.md) |
| Документная | вложенный объект читается и пишется целиком | каталоги, профили | [MongoDB](../../../mongodb/overview.ru.md) |
| Wide-column | огромный поток записи, данные разложены по ключу партиции | события, лента сообщений | Cassandra |
| Поисковый индекс | полнотекстовый поиск, фильтры, агрегации | поиск по каталогу и логам | [OpenSearch](../../../opensearch/modules/01-opensearch-basics/overview.ru.md) |
| Колоночная аналитическая | быстрые суммы и группировки по миллиардам строк | отчёты, аналитика | [ClickHouse](../../../clickhouse/overview.ru.md) |
| Объектное хранилище | большие неизменяемые файлы | медиа, резервные копии | S3, Azure Blob Storage |

**Транзакция** — группа операций, которая выполняется целиком или не выполняется вообще; про неё подробнее в [модуле 07](../07-consistency-and-cap/basics.ru.md). Если нет веской причины, начинают с реляционной базы: она умеет почти всё, а ограничения проявляются только на больших объёмах. Несколько хранилищ в одной системе допустимы (профили в базе, поиск в OpenSearch, фото в объектном хранилище), но каждое нужно сопровождать, а данные между ними — согласовывать ([модуль 10](../10-distributed-transactions/basics.ru.md)).

## Паттерны доступа

**Паттерн доступа** — описание того, как приложение читает и пишет данные. Выбор хранилища выводят из паттернов, а не из популярности технологии. Для мессенджера:

| Операция | Частота | Что нужно |
|---|---|---|
| Последние 20 сообщений чата | очень часто (чтение) | быстрый поиск по `(chat_id, время)` |
| Добавить сообщение | очень часто (запись) | дешёвая запись, порядок внутри чата |
| Найти сообщение по тексту | редко | полнотекстовый поиск |
| Загрузить фото | иногда | большие файлы |
| Профиль пользователя по id | часто | чтение по ключу |

Первые две операции указывают на ключ `(chat_id, sent_at)` — реляционная база с индексом или wide-column хранилище; третья — на отдельный поисковый индекс; четвёртая — на объектное хранилище, а в базе остаётся только ссылка. Профиль по id — классическое «ключ-значение» или обычная таблица плюс кэш.

## Подготовка

Нужен .NET SDK (код трека нацелен на .NET 11, примеры проверены на .NET 10). Создайте консольный проект с пакетом SQLite — встроенной базой, которой не нужен сервер:

```bash
dotnet new console -o storage
cd storage
dotnet add package Microsoft.Data.Sqlite
```

Файлы `Ex02_SecondaryIndex.cs` и `Ex03_QueryPlans.cs` из разделов ниже положите рядом с `Program.cs`; готовые версии — [code/Examples/](code/Examples/), тесты к ним — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Файл `Program.cs` собирается по частям. SQLite выбрана, потому что план запроса и работа индекса в ней такие же по смыслу, как в серверных СУБД, а запускается она одной командой.

## Индексы

Представьте таблицу с миллионом сообщений и запрос «последние 20 сообщений чата 7». Без подсказки базе придётся просмотреть все миллион строк. **Индекс** — отдельная упорядоченная структура: по значению она находит нужные строки без просмотра всей таблицы (как предметный указатель в конце книги). Платой за скорость чтения служит скорость записи: каждая запись обновляет все индексы таблицы и занимает место.

Файл `Ex02_SecondaryIndex.cs` показывает идею на объектах в памяти: таблица ищет заказ по ключу в словаре (`_rows`), а **вторичный индекс** `_byTotal` хранит пары «сумма, id» в отсортированном виде.

```csharp
// Example: a secondary index is a second sorted structure kept in step with the data.
// Module: system-design/04-data-storage (basics)
// Tests: dotnet test --filter "FullyQualifiedName~SecondaryIndex"
namespace DataStorage.Examples;

public sealed record Order(int Id, int CustomerId, decimal Total);

public sealed class OrderTable
{
    private readonly Dictionary<int, Order> _rows = [];                    // primary key
    private readonly SortedSet<(decimal Total, int Id)> _byTotal = [];     // secondary index

    // Every write pays for every index.
    public void Upsert(Order order)
    {
        if (_rows.TryGetValue(order.Id, out Order? old)) _byTotal.Remove((old.Total, old.Id));
        _rows[order.Id] = order;
        _byTotal.Add((order.Total, order.Id));
    }

    public Order? Find(int id) => _rows.GetValueOrDefault(id);

    // The id is part of the index key, so equal totals do not collide.
    public IEnumerable<Order> TotalBetween(decimal min, decimal max) =>
        _byTotal.GetViewBetween((min, int.MinValue), (max, int.MaxValue)).Select(e => _rows[e.Id]);
}
```

В `Upsert` видна цена индекса: при изменении заказа старая запись удаляется из индекса и добавляется новая. Идентификатор входит в ключ индекса, чтобы заказы с одинаковой суммой не конфликтовали. Благодаря сортировке диапазон «сумма от 10 до 250» читается без перебора всех заказов. Начало `Program.cs`:

```csharp
using System.Diagnostics;
using DataStorage.Examples;

// 1. A secondary index: a range query without scanning every order.
var table = new OrderTable();
table.Upsert(new Order(1, 7, 50m));
table.Upsert(new Order(2, 7, 300m));
table.Upsert(new Order(3, 8, 120m));
table.Upsert(new Order(4, 9, 120m));
Console.WriteLine("total 10..250: " + string.Join(", ", table.TotalBetween(10m, 250m).Select(o => o.Id)));
table.Upsert(new Order(2, 7, 200m)); // the order total changed: the index entry moves
Console.WriteLine("total 10..250: " + string.Join(", ", table.TotalBetween(10m, 250m).Select(o => o.Id)));
```

```text
total 10..250: 1, 3, 4
total 10..250: 1, 3, 4, 2
```

Заказ 2 на 300 не попал в диапазон; после изменения суммы на 200 запись в индексе переместилась, и он оказался в конце результата (результат упорядочен по сумме: 50, 120, 120, 200).

## План запроса

Как узнать, использует ли база индекс? Запросить **план запроса** — описание того, как база будет выполнять запрос. В SQLite это `EXPLAIN QUERY PLAN`: слово `SCAN` означает просмотр всей таблицы, `SEARCH` — обращение только к нужной части по индексу.

Файл `Ex03_QueryPlans.cs` создаёт базу в памяти с таблицей сообщений и умеет показывать план:

```csharp
// Example: how an index changes the query plan (SQLite, in memory).
// Module: system-design/04-data-storage (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~QueryPlan"
using Microsoft.Data.Sqlite;

namespace DataStorage.Examples;

public sealed class MessagesDb : IDisposable
{
    // The in-memory database lives as long as this connection.
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    public MessagesDb()
    {
        _connection.Open();
        Execute("CREATE TABLE messages (id INTEGER PRIMARY KEY, chat_id INTEGER, sent_at INTEGER, body TEXT)");
    }

    public void Execute(string sql)
    {
        using SqliteCommand command = _connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }

    // Runs a query that returns one number, such as COUNT(*).
    public long Scalar(string sql)
    {
        using SqliteCommand command = _connection.CreateCommand();
        command.CommandText = sql;
        return (long)command.ExecuteScalar()!;
    }

    // The wording of the plan may change between SQLite releases: for humans, not for program logic.
    public string Plan(string query)
    {
        using SqliteCommand command = _connection.CreateCommand();
        command.CommandText = "EXPLAIN QUERY PLAN " + query;
        using SqliteDataReader reader = command.ExecuteReader();

        var steps = new List<string>();
        while (reader.Read()) steps.Add(reader.GetString(3));
        return string.Join("; ", steps);
    }

    public void Dispose() => _connection.Dispose();
}
```

Продолжение `Program.cs`:

```csharp
// 2. A query plan before and after an index.
const string Query = "SELECT body FROM messages WHERE chat_id = 1 ORDER BY sent_at DESC LIMIT 20";
using var db = new MessagesDb();
Console.WriteLine("without index: " + db.Plan(Query));
db.Execute("CREATE INDEX ix_chat ON messages (chat_id, sent_at)");
Console.WriteLine("with index:    " + db.Plan(Query));
```

```text
without index: SCAN messages; USE TEMP B-TREE FOR ORDER BY
with index:    SEARCH messages USING INDEX ix_chat (chat_id=?)
```

Разбор:

- Без индекса: `SCAN messages` — перебор всей таблицы, а `USE TEMP B-TREE FOR ORDER BY` — ещё и сортировка найденного во временной структуре.
- С составным индексом `(chat_id, sent_at)`: `SEARCH ... USING INDEX` — прямой переход к сообщениям нужного чата, уже упорядоченным по времени, поэтому сортировка не нужна.
- Порядок столбцов в индексе важен: сначала равенство (`chat_id`), потом порядок (`sent_at`). Этот индекс ускоряет «последние сообщения чата», но не поможет искать по `sent_at` отдельно.

Формат плана меняется между версиями SQLite: он предназначен для человека, и логику программы на него не опирают. Теперь измерим выигрыш на миллионе строк: 100 запросов «последние 20 сообщений чата» без индекса и с ним. Конец `Program.cs`:

```csharp
// 3. The same index on a million rows: time of 100 queries with and without it.
using var big = new MessagesDb();
big.Execute("""
    WITH RECURSIVE n(i) AS (SELECT 1 UNION ALL SELECT i + 1 FROM n WHERE i < 1000000)
    INSERT INTO messages SELECT i, i % 1000, i, 'text' FROM n
    """);
Console.WriteLine("rows: " + big.Scalar("SELECT COUNT(*) FROM messages"));

long Measure()
{
    var sw = Stopwatch.StartNew();
    for (int chat = 0; chat < 100; chat++)
        big.Scalar($"SELECT COUNT(*) FROM (SELECT body FROM messages WHERE chat_id = {chat} ORDER BY sent_at DESC LIMIT 20)");
    return sw.ElapsedMilliseconds;
}
long scan = Measure();
big.Execute("CREATE INDEX ix_chat ON messages (chat_id, sent_at)");
long indexed = Measure();
Console.WriteLine($"100 queries without index: {scan} ms");
Console.WriteLine($"100 queries with index:    {indexed} ms");
```

```text
rows: 1000000
100 queries without index: 6934 ms
100 queries with index:    2 ms
```

Абсолютные значения зависят от компьютера, важно отношение: на миллионе строк запросы без индекса медленнее на три порядка. Каждый запрос без индекса просматривал всю таблицу (около 70 мс), с индексом — десятки микросекунд. Рост данных линейно замедляет просмотр, а поиск по индексу почти не замедляется: он логарифмически зависит от числа строк.

## Когда использовать

| Ситуация | Выбор |
|---|---|
| Нужны связи, ограничения целостности, транзакции, разные запросы | реляционная база (по умолчанию) |
| Профиль или сессия читается только по id | ключ-значение или таблица с кэшем |
| Данные — целый документ переменной формы | документная база |
| Огромный поток записи и чтение по ключу партиции | wide-column |
| Поиск по тексту с фильтрами | поисковый индекс рядом с основной базой |
| Фото, видео, резервные копии | объектное хранилище + ссылка в базе |
| Тяжёлая аналитика по миллиардам строк | колоночная аналитическая база, а не основная |

| Критерий | Реляционная | Документная | Ключ-значение | Wide-column |
|---|---|---|---|---|
| Произвольные запросы | отличные | средние | только по ключу | по ключу партиции |
| Связи и join | да | ограниченно | нет | нет |
| Транзакции | полные | в пределах документа (обычно) | на ключ | ограниченные |
| Горизонтальный рост | сложнее ([модуль 06](../06-replication-and-partitioning/basics.ru.md)) | проще | проще | рассчитана на него |
| Изменение схемы | миграции | гибкая | — | жёсткая по ключу |

Индексы нужны, когда запрос читает малую часть большой таблицы. Для таблицы в сотню строк или запроса, читающего большую долю строк, индекс не нужен: база выбрала бы просмотр сама.

## Попробуйте сами

<details>
<summary>1. Создайте индекс только по <code>sent_at</code> вместо <code>(chat_id, sent_at)</code> и посмотрите план того же запроса.</summary>

План будет `SCAN messages USING INDEX ix_time`: сортировка не нужна, но таблица обходится в порядке времени, а `chat_id` проверяется у каждой строки по ходу обхода; это всё ещё просмотр (`SCAN`), а не поиск (`SEARCH`). Порядок столбцов в составном индексе определяет, какой запрос он ускоряет: сначала столбцы с условием равенства, затем столбцы порядка.

</details>

<details>
<summary>2. Что случится с записью, если на таблице создать ещё пять индексов?</summary>

Каждая вставка и изменение обновит шесть структур вместо одной, поэтому запись замедлится, а объём на диске вырастет. Индексы заводят под реальные запросы и удаляют неиспользуемые.

</details>

<details>
<summary>3. Где хранить фото профиля: в столбце таблицы пользователей или отдельно?</summary>

Отдельно, в объектном хранилище; в таблице остаётся ссылка. Большие значения раздувают строки, замедляют все запросы к таблице, резервное копирование и репликацию, а объектное хранилище рассчитано именно на большие файлы и раздачу через CDN.

</details>

## Типичные ошибки новичков

- ❌ Выбирать базу по популярности → ✅ по паттернам доступа и требованиям к согласованности.
- ❌ Хранить файлы в строках основной таблицы → ✅ объектное хранилище и ссылка.
- ❌ Не смотреть план запроса → ✅ проверять на данных реального объёма: на малой таблице любой запрос быстрый.
- ❌ Считать индекс бесплатным → ✅ он занимает место и замедляет запись.
- ❌ Индексировать каждый столбец → ✅ индексы под конкретные запросы, с учётом порядка столбцов.
- ❌ Брать несколько хранилищ «на всякий случай» → ✅ каждое хранилище нужно сопровождать и согласовывать с остальными.

## Итоги

- Хранилище выбирают по паттернам доступа: что читаем, по какому ключу, как часто пишем.
- По умолчанию берут реляционную базу; ключ-значение, документные, wide-column, поисковые и объектные хранилища решают более узкие задачи.
- Индекс — отдельная упорядоченная структура: ускоряет чтение, но замедляет запись и занимает место.
- План запроса показывает, просматривается ли таблица целиком (`SCAN`) или идёт поиск по индексу (`SEARCH`).
- На миллионе строк индекс сократил 100 запросов с секунд до миллисекунд.

**Дальше:** данные теперь хранятся и находятся быстро, а клиенты и другие сервисы должны получать их через понятный интерфейс. Как спроектировать такой интерфейс — в [модуле 05 · Проектирование API](../05-api-design/basics.ru.md).

## Связанные материалы

- Следующий уровень: [продвинутая теория](advanced.ru.md) — B-дерево и LSM, журнал упреждающей записи, колоночное хранение
- До этого: [03 · Кэширование](../03-caching/basics.ru.md)
- Следующий модуль: [05 · Проектирование API](../05-api-design/basics.ru.md)
- Аналог: [SQL-запросы в PostgreSQL](../../../postgresql/modules/02-sql-queries/overview.ru.md)

## Источники

- [SQLite: EXPLAIN QUERY PLAN](https://www.sqlite.org/eqp.html)
- [SQLite: Query Planning](https://www.sqlite.org/queryplanner.html)
