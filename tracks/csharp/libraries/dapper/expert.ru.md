---
title: "Dapper: экспертный уровень"
lang: ru
track: csharp
kind: library
doc: expert
slug: dapper
part: 2
tags: [dapper, ef-core-comparison, il-emit, caching, interview-questions]
versions: ".NET 11, C# 15; Dapper 2.1.100, Dapper.AOT 1.1.0, Microsoft.Data.Sqlite 11.0.0, Npgsql 11.0.0"
status: verified
updated: 2026-12-22
---

# Dapper: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Основы](basics.ru.md) · [2. Продвинутый](advanced.ru.md) · **3. Эксперт** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы](basics.ru.md) и [продвинутый](advanced.ru.md). **Время:** ~30 мин.

## Внутреннее устройство

Dapper при первом выполнении запроса генерирует через IL-эмит (`System.Reflection.Emit`) метод разбора `IDataReader` в объект и кэширует его по «идентичности» запроса (SQL, тип параметров, тип результата, строка соединения). Повторные вызовы с тем же SQL используют готовый десериализатор — поэтому Dapper близок по скорости к ручному коду на `DbDataReader`.

Следствие, которое проверено: настройки сопоставления имён влияют только на ещё не закэшированные типы ([продвинутый](advanced.ru.md#сопоставление-имён)).

Проверено:

- ключ кэша — текст SQL: 5 разных строк `SELECT 0`…`SELECT 4` добавили 5 записей (`SqlMapper.GetCachedSQLCount()`), а один параметризованный `SELECT @i`, вызванный 5 раз, — 1 запись; `SqlMapper.PurgeQueryCache()` очистил кэш. Поэтому склейка SQL не только открывает инъекции, но и раздувает кэш;
- под Native AOT (публикация в образе `mcr.microsoft.com/dotnet/sdk:11.0-aot`) `Execute` без параметров сработал, а `Query<T>` и любой вызов с параметрами бросили `PlatformNotSupportedException: Dynamic code generation is not supported on this platform.`;
- **Dapper.AOT** (1.1.0) решает это генератором исходного кода и перехватчиками ([20 · Рефлексия и генераторы кода](../../modules/20-reflection-and-source-generators/expert.ru.md#перехватчики)): `[module: DapperAot]` плюс `<InterceptorsNamespaces>$(InterceptorsNamespaces);Dapper.AOT</InterceptorsNamespaces>`, и те же `Query<Row>` и `ExecuteScalar` с параметром вернули `Ann` в нативном исполняемом файле. Генератор также даёт советы анализатора (`DAP027: Use QuerySingle() instead of Query(...).Single()`).

## Dapper или EF Core

| | Dapper | EF Core |
|---|---|---|
| SQL | вручную | генерируется из LINQ |
| Трекинг и `SaveChanges` | нет | есть |
| Миграции | нет | есть |
| Скорость на простых запросах | близка к ADO.NET | чуть ниже, зависит от настроек |
| Сложные отчёты, специфичный SQL | удобно | возможно через raw SQL |
| Смена СУБД | переписывать SQL | в основном провайдер |

Они хорошо сочетаются: записи и модель — в EF Core, тяжёлые отчёты — Dapper на том же соединении.

## Справочник

| Метод | Что возвращает / поведение |
|---|---|
| `Execute` | число затронутых строк; для коллекции параметров — выполняется для каждого элемента |
| `ExecuteScalar<T>` | первый столбец первой строки |
| `Query<T>` (`buffered: false`) | `IEnumerable<T>`: `List<T>` или ленивый итератор |
| `QueryFirst`/`QueryFirstOrDefault` | первая строка; при 0 строк — исключение / `default` |
| `QuerySingle`/`QuerySingleOrDefault` | ровно одна строка; больше одной — исключение в обоих |
| `QueryMultiple` → `Read<T>`, `ReadSingle<T>` | несколько наборов результатов за один запрос |
| `Query<T1, T2, TResult>(…, splitOn)` | multi-mapping |
| `…Async`, `QueryUnbufferedAsync` | асинхронные варианты, `IAsyncEnumerable<T>` |
| `Query` (без `T`) | строки `dynamic` (`DapperRow`) |

| Возможность | Использование |
|---|---|
| `DynamicParameters` | `Add(name, value, dbType, direction)`, `Get<T>(name)` для выходных параметров |
| `CommandDefinition` | SQL, параметры, транзакция, `commandType`, `CancellationToken` в одном объекте |
| `SqlMapper.TypeHandler<T>` + `SqlMapper.AddTypeHandler` | свой тип в параметрах и результатах |
| `DbString { IsAnsi, Length }` | `varchar` вместо `nvarchar`, фиксированная длина |
| `{=name}` | литерал, вставляемый в SQL вместо параметра (числа, enum) |
| `DefaultTypeMap.MatchNamesWithUnderscores`, `SqlMapper.SetTypeMap` | сопоставление имён |
| `SqlMapper.GetCachedSQLCount`, `PurgeQueryCache` | кэш запросов |

Проверено на SQLite: правила `QueryFirstOrDefault`/`QuerySingle`/`QuerySingleOrDefault` (`Sequence contains more than one element`, `Sequence contains no elements`); `QueryFirst` без `T` вернул `DapperRow` с `.Name = Ann`; `{=id}` с `id = 3` нашёл `Cid`; `TypeHandler<Email>` прочитал `Email { Value = a@x }` и записал `c@x`; `DbString { IsAnsi = true, Length = 10 }` сработал как параметр.

## Грани и подвохи

**1. Нет трекинга.** Изменили объект — в БД ничего не ушло, пока вы сами не выполнили `UPDATE`.

**2. Кэш сопоставления имён.** Проверено: `MatchNamesWithUnderscores` после первого использования типа не влияет на него.

**3. `QuerySingle` строг.** Проверено: 0 строк или больше одной — `InvalidOperationException`; `QueryFirstOrDefault` на 0 строк даёт `null`.

**4. Конкатенация SQL.** Проверено: инъекция `x' OR '1'='1` вернула все строки; параметр — 0.

**5. Multi-mapping и `splitOn`.** Несуществующий столбец в `splitOn` даёт `ArgumentException: Multi-map error: splitOn column 'Missing' was not found`; существующий, но неверный столбец ошибки не даёт, столбцы просто распределяются неправильно (проверено: с `splitOn: "Name"` у всех `User.Id` оказалось `0`).

**6. Один ко многим.** Без группировки родитель повторяется на каждую дочернюю строку.

**7. Для Dapper транзакция не неявная.** Сам он транзакцию не подставляет; что будет без `transaction:`, решает провайдер: SQLite и Npgsql выполняют команду в активной транзакции (проверено на обоих: строка откатилась), SqlClient бросает исключение. Передавайте её всегда явно, чтобы код не зависел от провайдера.

**8. Буферизация.** `Query<T>` по умолчанию буферизует результат; для больших выборок — `buffered: false` и потоковая обработка при открытом соединении.

**9. Значения `NULL` и типы значений.** `NULL` в свойство `int` (не `int?`) **не даёт ошибки** — свойство молча остаётся `0`, и `ExecuteScalar<int>` для `NULL` тоже возвращает `0` (проверено); объявляйте nullable-типы там, где столбец допускает `NULL`. Значение не того типа падает: `'abc'` в `int` — `DataException: Error parsing column 0 (Age=abc - String)`.

**10. `IN @ids` в PostgreSQL.** Npgsql поддерживает массивы, поэтому Dapper не разворачивает список: `WHERE id IN @ids` дал `42601: syntax error at or near "$1"`, а `WHERE id = ANY(@ids)` вернул `Ann,Cid` (проверено).

**11. `buffered: false` возвращает ленивую последовательность.** `Query<T>` вернул `List<T>`, с `buffered: false` — итератор (проверено): он читает, только пока соединение открыто, и только один раз.

## Компромиссы и альтернативы

| Подход | Плюсы | Минусы |
|---|---|---|
| Dapper | скорость, контроль, простота | SQL вручную, нет миграций |
| EF Core | продуктивность, миграции, трекинг | абстракция «течёт», накладные расходы |
| Чистый ADO.NET | максимум контроля | много шаблонного кода |
| RepoDB, linq2db | другие микро-ORM/провайдеры | меньше сообщества |
| Source-generated маппинг (Dapper.AOT) | AOT-совместимость | отдельная настройка |

## Чек-лист code review

- Передаются ли все значения параметрами, без склейки и интерполяции в SQL (`{=…}` — только для доверенных литералов)?
- Короткоживущее ли соединение (`using`), используются ли в веб-коде асинхронные методы с `CancellationToken`?
- Передаётся ли `transaction:` в каждый вызов внутри транзакции?
- Совпадают ли типы столбцов и свойств (nullable там, где столбец допускает `NULL`), перечислены ли столбцы явно вместо `SELECT *`?
- Выбран ли `QuerySingle`/`QueryFirst`/`…OrDefault` по реальному ожиданию числа строк?
- Учтён ли диалект провайдера (`= ANY(@ids)` в PostgreSQL), сгруппировано ли «один ко многим»?
- Под Native AOT — подключён ли Dapper.AOT?

## Вопросы с собеседований

<details><summary>1. Что такое Dapper и чем он отличается от EF Core?</summary>

Микро-ORM: методы расширения над `IDbConnection`, SQL пишется вручную, маппинг в объекты автоматический; нет трекинга, миграций и LINQ.

</details>

<details><summary>2. Почему Dapper быстрый?</summary>

Он генерирует и кэширует код разбора `IDataReader` в объект (IL-эмит) и не добавляет слоёв трекинга.

</details>

<details><summary>3. Как защититься от SQL-инъекций в Dapper?</summary>

Параметры (`@name` и анонимный объект). Проверено: параметр — 0 строк, конкатенация — все строки.

</details>

<details><summary>4. Как сопоставить `created_at` со свойством `CreatedAt`?</summary>

`DefaultTypeMap.MatchNamesWithUnderscores = true` до первого использования типа, алиас в SQL или собственная карта типов.

</details>

<details><summary>5. Как загрузить связанные сущности?</summary>

Multi-mapping: `Query<A, B, A>(sql, map, splitOn: …)`; для «один ко многим» — группировка.

</details>

<details><summary>6. В чём разница `QueryFirst` и `QuerySingle`?</summary>

`First` берёт первую строку, `Single` требует ровно одну (проверено: иначе `InvalidOperationException`).

</details>

<details><summary>7. Как работать с транзакциями?</summary>

`BeginTransaction()` и передача `transaction:` в каждый вызов; `Commit/Rollback` (проверено: после `Rollback` строк не прибавилось).

</details>

<details><summary>8. Как передать список в `IN`?</summary>

Параметр-коллекция: `WHERE Id IN @ids` (проверено).

</details>

<details><summary>9. Подвох: включили `MatchNamesWithUnderscores`, но `CreatedAt` по-прежнему `null`. Почему?</summary>

Тип уже был сопоставлен и закэширован до включения настройки (проверено); включайте на старте приложения.

</details>

<details><summary>10. Подвох: запрос вернул родителя несколько раз при multi-mapping. Почему?</summary>

Связь «один ко многим» в JOIN даёт строку на каждого ребёнка; нужно сгруппировать по ключу родителя.

</details>

<details><summary>11. Когда выбрать Dapper, а когда EF Core?</summary>

Dapper — отчёты, горячие пути, сложный SQL, существующая БД; EF Core — CRUD с моделью, миграции, трекинг. Часто — вместе.

</details>

<details><summary>12. Вопрос с подвохом: столбец равен `NULL`, свойство — `int`. Что будет?</summary>

Ничего заметного: свойство останется `0` без ошибки (проверено). Поэтому nullable-типы должны следовать схеме.

</details>

<details><summary>13. Работает ли Dapper в Native AOT?</summary>

Обычный Dapper — нет: он генерирует IL, и `Query<T>` бросил `PlatformNotSupportedException` (проверено). Dapper.AOT подменяет вызовы на этапе компиляции через перехватчики, и тот же код заработал (проверено).

</details>

<details><summary>14. Почему `WHERE id IN @ids` падает в PostgreSQL?</summary>

Npgsql передаёт массив одним параметром, и Dapper его не разворачивает; получается `IN $1` — синтаксическая ошибка (проверено). Используйте `= ANY(@ids)`.

</details>

## Связанные материалы

- Назад: [продвинутый](advanced.ru.md). Проверьте себя: [квиз](quiz.ru.md) и [упражнения](exercises.ru.md).
- [15 · EF Core](../../modules/15-ef-core/overview.ru.md)
- [20 · Reflection и source generators](../../modules/20-reflection-and-source-generators/overview.ru.md) — IL-эмит и генераторы.
- [BenchmarkDotNet](../benchmarkdotnet/overview.ru.md) — как измерять.

## Источники

- [Dapper README](https://github.com/DapperLib/Dapper#readme)
- [Dapper.AOT](https://github.com/DapperLib/DapperAOT)
