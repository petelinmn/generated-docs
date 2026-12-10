---
title: "Квиз: ClickHouse.Driver"
lang: ru
track: clickhouse
kind: library
doc: quiz
slug: clickhouse-driver-dotnet
part: 2
tags: [clickhouse-driver-dotnet, clickhouse, csharp]
status: draft
updated: 2026-12-10
---

# Квиз: ClickHouse.Driver

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами. Метка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как правильно использовать `ClickHouseClient` в веб-приложении?

- A) Создавать в каждом обработчике запроса и освобождать после него
- B) Один экземпляр на приложение (синглтон)
- C) Один экземпляр на поток
- D) Один экземпляр на таблицу

<details><summary>Ответ</summary>

**B.** Клиент потокобезопасен и держит пул HTTP-соединений; новый экземпляр на каждый запрос — лишние соединения и риск исчерпать сокеты.
→ [Базовая теория](basics.ru.md#установка-и-подключение)

</details>

## 2. 🟢 Что вернёт `ExecuteScalarAsync("SELECT count() FROM events")`?

- A) `int`
- B) `long`
- C) `ulong` в виде `object`
- D) `string`

<details><summary>Ответ</summary>

**C.** `count()` в ClickHouse — `UInt64`, в .NET это `ulong`; метод возвращает `object`.
→ [Базовая теория](basics.ru.md#три-метода-выполнения)

</details>

## 3. 🟢 Как передать значение в запрос?

- A) `$"... WHERE user = {user}"`
- B) `"... WHERE user = {user:UInt32}"` и `ps.AddParameter("user", user)`
- C) `string.Format("... WHERE user = {0}", user)`
- D) `"... WHERE user = ?"` и позиционный параметр

<details><summary>Ответ</summary>

**B.** Серверный параметр с типом: значение уходит отдельно от SQL. Интерполяция и `string.Format` открывают путь к инъекциям, `?` не поддерживается.
→ [Базовая теория](basics.ru.md#параметры-запроса)

</details>

## 4. 🟢 Нужно загрузить 1 млн строк. Как лучше?

- A) `ExecuteNonQueryAsync("INSERT ... VALUES (...)")` для каждой строки
- B) `InsertBinaryAsync` со всей коллекцией строк
- C) По одной строке через `InsertBinaryAsync`
- D) Через `ExecuteScalarAsync`

<details><summary>Ответ</summary>

**B.** Драйвер сам режет коллекцию на пакеты по `BatchSize` (100 000) и отправляет их в `RowBinary`.
→ [Базовая теория](basics.ru.md#вставка)

</details>

## 5. 🟢 Почему ридер нужно оборачивать в `using`?

<details><summary>Ответ</summary>

Незакрытый ридер держит HTTP-соединение и буферы из пула; при нагрузке соединения кончаются.
→ [Базовая теория](basics.ru.md#чтение)

</details>

## 6. 🟡 POCO со свойством `City` читает колонку `city`, и вставка падает с `UNKNOWN_IDENTIFIER`. Как исправить?

- A) Переименовать колонку в таблице в `City` или добавить `[ClickHouseColumn(Name = "city")]`
- B) Включить `UseSession=true`
- C) Добавить `ToLower()` в SQL
- D) Увеличить `BatchSize`

<details><summary>Ответ</summary>

**A.** Сопоставление имён учитывает регистр; атрибут задаёт имя колонки явно.
→ [Продвинутая теория](advanced.ru.md#poco-вставка-и-чтение-объектов)

</details>

## 7. 🟡 Как задать `max_threads=2` для всех запросов клиента?

- A) `"Host=...;max_threads=2"`
- B) `"Host=...;set_max_threads=2"`
- C) `client.Settings.MaxThreads = 2`
- D) Только через `SET` в каждом запросе

<details><summary>Ответ</summary>

**B.** Настройки сервера в строке подключения задаются с префиксом `set_`; для одного запроса — `QueryOptions.CustomSettings`.
→ [Продвинутая теория](advanced.ru.md#настройки-clickhouse)

</details>

## 8. 🟡 Клиент с `UseSession=true` используется как синглтон в ASP.NET Core. Что будет?

- A) Всё работает быстрее
- B) Параллельные запросы получат `SESSION_IS_LOCKED`
- C) Временные таблицы станут видны всем клиентам
- D) Ничего особенного

<details><summary>Ответ</summary>

**B.** Сервер выполняет запросы одной сессии строго по одному; параллельный запрос получает ошибку 373.
→ [Продвинутая теория](advanced.ru.md#сессии)

</details>

## 9. 🟡 Как вызвать Dapper поверх ClickHouse и как он передаёт параметры?

<details><summary>Ответ</summary>

Через ADO.NET: `ClickHouseDataSource` → `OpenConnection()` → `conn.QueryAsync<T>(sql, new { min = 2 })`. Dapper пишет `@min`, а драйвер переписывает это в серверный `{min:Тип}`.
→ [Продвинутая теория](advanced.ru.md#adonet-и-dapper)

</details>

## 10. 🟡 Чем полезен `UseSchemaCache = true` в `InsertOptions`?

- A) Сжимает данные сильнее
- B) Убирает пробный запрос схемы перед повторными вставками в ту же таблицу
- C) Включает асинхронную вставку на сервере
- D) Создаёт таблицу, если её нет

<details><summary>Ответ</summary>

**B.** Перед вставкой драйвер узнаёт типы колонок запросом `SELECT ... WHERE 1=0`; кеш делает это один раз на таблицу.
→ [Продвинутая теория](advanced.ru.md#пакетная-вставка-insertoptions)

</details>

## 11. 🔴 На машине в UTC+4 вставили `new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Local)` в колонку `DateTime` (сервер в UTC). Что в таблице?

- A) `2026-12-01 10:00:00`
- B) `2026-12-01 06:00:00`
- C) `2026-12-01 14:00:00`
- D) Ошибка

<details><summary>Ответ</summary>

**B.** `Local` — момент времени; драйвер переводит его в UTC: 10:00 UTC+4 = 06:00 UTC. С `Unspecified` записалось бы 10:00 в поясе колонки.
→ [Экспертная теория](expert.ru.md#1-datetimekind-решает-как-трактуется-время)

</details>

## 12. 🔴 Что выведет код для колонки `Decimal(10, 2)` при настройках по умолчанию?

```csharp
var v = reader.GetValue(0);
Console.WriteLine(v.GetType().Name);
var d = (decimal)v;
```

- A) `Decimal`, затем всё работает
- B) `ClickHouseDecimal`, затем `InvalidCastException`
- C) `Double`
- D) `String`

<details><summary>Ответ</summary>

**B.** По умолчанию `UseCustomDecimals=true`, и значение — `ClickHouseDecimal`; приведение распаковкой к `decimal` невозможно. Нужен `reader.GetDecimal(0)` или `UseCustomDecimals=false`.
→ [Экспертная теория](expert.ru.md#2-decimal-читается-как-clickhousedecimal)

</details>
