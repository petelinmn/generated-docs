---
title: "Конкурентный доступ: экспертная теория"
lang: ru
track: entity-framework-core
kind: module
doc: expert
slug: 09-concurrency
part: 2
tags: [ef-core, concurrency, optimistic-concurrency, concurrency-token, rowversion]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Конкурентный доступ: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Код: [Ex04_Edges.cs](code/Examples/Ex04_Edges.cs).

## Под капотом

- **Обнаружение.** Команды `UPDATE`/`DELETE` читают число затронутых строк (в SQLite — `RETURNING 1`, в SQL Server — `@@ROWCOUNT`). Если оно меньше ожидаемого, `SaveChanges` бросает `DbUpdateConcurrencyException` и откатывает всю транзакцию.
- **Какие столбцы в `WHERE`.** Первичный ключ и все свойства-маркеры исходными значениями — для любого обновления строки.
- **`rowversion` / `[Timestamp]`.** Для SQL Server `byte[]` с `IsRowVersion()` — столбец, который база обновляет сама при каждой записи; маркером служит он один. В PostgreSQL используют системный столбец `xmin` (`UseXminAsConcurrencyToken` в старых версиях провайдера Npgsql, в новых — настройка свойства `uint` как `xmin`). В SQLite автоматической версии нет, версию ведёт приложение (пример с `Ticket.Version`).
- **Новое значение у маркера.** Для версии, которую генерирует база, EF Core читает её обратно после записи; для версии приложения — нет, увеличивать нужно самому.
- **Исключение.** `DbUpdateConcurrencyException : DbUpdateException`; в `Entries` — сущности, не прошедшие проверку.
- **`GetDatabaseValues()`** возвращает `null`, если строки больше нет.

> ⚠️ Проверить: детали `rowversion` в SQL Server и `xmin` в PostgreSQL описаны по документации провайдеров, запуском не проверялись.

## Справочник

| Способ | Описание |
|---|---|
| `IsConcurrencyToken()` / `[ConcurrencyCheck]` | любое свойство как маркер |
| `IsRowVersion()` / `[Timestamp]` | версия, которую генерирует база (SQL Server и др.) |
| `DbUpdateConcurrencyException.Entries` | сущности с конфликтом |
| `Entry.OriginalValues`, `CurrentValues`, `GetDatabaseValues()` | три набора значений |
| `Entry.Reload()` | взять значения базы |
| `ExecuteUpdate` с выражением | атомарное изменение без проверки маркера |
| Пессимистичные блокировки | `SELECT ... FOR UPDATE` и подсказки через сырой SQL (нет API EF Core) |

## Подвохи

### Подвох 1. Обновление удалённой строки

Если строку удалили, `SaveChanges` бросает `DbUpdateConcurrencyException`, а `GetDatabaseValues()` равен `null` (проверено). Решайте отдельно: создать заново или сообщить об ошибке.

### Подвох 2. `DELETE` с устаревшим маркером

Удаление объекта, чей маркер уже изменили, тоже даёт исключение (проверено).

### Подвох 3. Версию приложения нужно увеличивать самому

`Ticket.Version++` при каждой записи; забыв, получите обычное последнее-записывает-побеждает. Конфликт при двух писателях виден лишь потому, что оба увеличили версию (проверено: исключение, в базе `Version == 2`).

### Подвох 4. Маркер проверяется для любого столбца

Менялась только `Note`, а маркером был `Balance` — всё равно конфликт (проверено).

### Подвох 5. `ExecuteUpdate` не проверяет маркеры

Массовое обновление игнорирует маркеры конкурентности: `Balance + 10` дважды дал `120`, но и проверка «не изменилось ли что-то ещё» не выполняется.

> ⚠️ Проверить: что `ExecuteUpdate` не добавляет маркеры в `WHERE`, описано по документации; запуском подтверждена только корректность атомарного прироста.

### Подвох 6. Откат транзакции при конфликте

Вся `SaveChanges` откатывается: изменения других сущностей из той же операции тоже не применяются. После `Reload` одной сущности остальные правки нужно сохранить повторно.

## Компромиссы и альтернативы

| Подход | Плюс | Минус |
|---|---|---|
| Оптимистичная | без блокировок, масштабируется | нужно решать конфликты |
| Пессимистичная (блокировка строки) | нет конфликтов | блокировки, дедлоки, сырой SQL |
| Атомарный `ExecuteUpdate` | просто и быстро | правила — в SQL |
| Сериализуемая транзакция | максимальная изоляция | повторы и ожидание |
| Очередь на ресурс | порядок гарантирован | сложность архитектуры |

## Вопросы с собеседований

**1. Как EF Core обнаруживает конфликт?**

<details><summary>Ответ</summary>

Добавляет исходное значение маркера в `WHERE`; если затронуто 0 строк — бросает `DbUpdateConcurrencyException`.

</details>

**2. Что такое маркер конкурентности?**

<details><summary>Ответ</summary>

Свойство, исходное значение которого проверяется при `UPDATE`/`DELETE`: `IsConcurrencyToken`, `[ConcurrencyCheck]`, `rowversion`.

</details>

**3. Чем `rowversion` лучше обычного маркера?**

<details><summary>Ответ</summary>

База сама обновляет его при любом изменении строки: один маркер защищает все столбцы, не нужно помнить об увеличении.

</details>

**4. (Подвох) Конкурент менял `Balance`, мы — только `Note`. Будет ли конфликт?**

<details><summary>Ответ</summary>

Да: маркер входит в `WHERE` любого обновления строки (проверено).

</details>

**5. Какие стратегии разрешения конфликта вы знаете?**

<details><summary>Ответ</summary>

Победа базы (`Reload`), победа клиента (`OriginalValues.SetValues`), слияние (применить разницу) и повтор всей операции.

</details>

**6. Что вернёт `GetDatabaseValues()` для удалённой строки?**

<details><summary>Ответ</summary>

`null` (проверено).

</details>

**7. (Подвох) Атомарный `ExecuteUpdate` — оптимистичная конкурентность?**

<details><summary>Ответ</summary>

Нет: он вообще не читает значение и не проверяет маркеры; арифметика выполняется в SQL.

</details>

**8. Как организовать повтор при конфликте?**

<details><summary>Ответ</summary>

Ограниченный цикл: поймать исключение, обновить исходные значения или перечитать данные в новом контексте, применить бизнес-правило, повторить (3 попытки в примерах).

</details>

**9. Как отдать конфликт клиенту HTTP API?**

<details><summary>Ответ</summary>

`409 Conflict` (или `412 Precondition Failed` при ETag) с текущей версией, а не 500.

</details>

**10. Что произойдёт с остальными изменениями при конфликте?**

<details><summary>Ответ</summary>

Вся транзакция `SaveChanges` откатывается: ни одно изменение не применяется.

</details>

**11. Когда нужна пессимистичная блокировка?**

<details><summary>Ответ</summary>

Когда конфликты частые и повтор дорог (горячие строки): `SELECT ... FOR UPDATE` через сырой SQL в транзакции.

</details>

## Шпаргалка

```text
Маркер                IsConcurrencyToken / [Timestamp]
Проверка              WHERE Id = @p1 AND Token = @orig → 0 строк → исключение
Разрешение            Reload | OriginalValues.SetValues | слияние + повтор
Числа                 ExecuteUpdate (атомарно)
Удалённая строка      GetDatabaseValues() == null
SQLite                версию ведёт приложение
```

## Связанные материалы

- [Обзор](overview.ru.md), [базовая](basics.ru.md), [продвинутая](advanced.ru.md)
- [C# · EF Core, экспертная теория](../../../csharp/modules/15-ef-core/expert.ru.md)
- [C# · Параллелизм (потоки и синхронизация)](../../../csharp/modules/18-concurrency/overview.ru.md)

## Источники

- [Handling Concurrency Conflicts](https://learn.microsoft.com/en-us/ef/core/saving/concurrency)
- [Concurrency Tokens](https://learn.microsoft.com/en-us/ef/core/modeling/concurrency)
- [Transactions](https://learn.microsoft.com/en-us/ef/core/saving/transactions)
