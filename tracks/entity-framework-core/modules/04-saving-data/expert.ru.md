---
title: "Сохранение данных: экспертная теория"
lang: ru
track: entity-framework-core
kind: module
doc: expert
slug: 04-saving-data
part: 1
tags: [ef-core, savechanges, detectchanges, batching, interview]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Сохранение данных: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

```mermaid
flowchart LR
    A["SaveChanges()"] --> B["DetectChanges<br/>сравнение со снимком"]
    B --> C["Сбор команд<br/>INSERT/UPDATE/DELETE"]
    C --> D["Сортировка по зависимостям<br/>родители раньше детей"]
    D --> E["Транзакция<br/>пакеты команд"]
    E --> F["Чтение сгенерированных значений<br/>RETURNING"]
    F --> G["AcceptAllChanges<br/>состояния → Unchanged"]
```

- **DetectChanges.** Трекер хранит снимок исходных значений и перед сохранением сравнивает с ним текущие. Это же вызывается при обращении `Entry(e)`, поэтому изменённое свойство видно как `Modified` сразу (проверено); при `AutoDetectChangesEnabled = false` состояние остаётся `Unchanged` до явного `DetectChanges()`.
- **Порядок команд.** EF Core сортирует операции топологически: родитель вставляется до детей, дети удаляются до родителя. Порядок вызовов `Add` не важен.
- **Транзакция.** Если нет внешней, `SaveChanges` открывает свою и фиксирует её после всех команд; ошибка — откат.
- **Сгенерированные значения.** Ключи и значения по умолчанию читаются обратно: SQLite и PostgreSQL используют `RETURNING`, SQL Server — `OUTPUT`.
- **`AcceptAllChanges`.** После успеха `Added`/`Modified` становятся `Unchanged`, `Deleted` исчезают из трекера. При ошибке состояния не меняются.

## Справочник

| Что | Деталь |
|---|---|
| `SaveChanges()` | число затронутых строк; `DbUpdateException` при ошибке БД |
| `SaveChangesAsync(ct)` | то же без блокировки потока |
| `SaveChanges(bool acceptAllChangesOnSuccess)` | `false` — не принимать изменения (редко, для внешних транзакций) |
| `Entry(e).State` | `Detached/Unchanged/Added/Modified/Deleted` |
| `Entry(e).Property(x).IsModified` | пометка отдельного столбца |
| `Entry(e).Reload()` | перечитать значения из базы |
| `ChangeTracker.Clear()` | забыть все отслеживаемые объекты |
| `ChangeTracker.TrackGraph` | правило состояния для каждого узла графа |
| `ChangeTracker.AutoDetectChangesEnabled` | автоматический `DetectChanges` |
| `ExecuteUpdate`, `ExecuteDelete` | массовые команды мимо трекера |
| `EnableDetailedErrors`, `EnableSensitiveDataLogging` | подробности ошибок записи |
| `MaxBatchSize` (в `UseSqlServer(o => o.MaxBatchSize(n))`) | размер пакета, зависит от провайдера |

## Подвохи

### Подвох 1. `Entry(...).State` сам запускает `DetectChanges`

```csharp
product.Price = 27m;
context.Entry(product).State   // Modified, without SaveChanges or DetectChanges
```

Результат запуска: `Modified`. Если нужно, чтобы состояние оставалось `Unchanged`, отключите `AutoDetectChangesEnabled`: тогда оно меняется только после явного `DetectChanges()`.

### Подвох 2. `Update` перезаписывает все столбцы

`Update(new Product { Id = 3, Name = "Robot", Price = 26m, ... })` даёт `UPDATE ... SET "CategoryId", "Name", "Price", "Stock"`. Всё, что не пришло от клиента, обнулится.

### Подвох 3. После `ExecuteUpdate` трекер устарел

Результат: `tracked = 25`, в базе `100`, пока не вызван `Reload`. `SaveChanges` по такому объекту может перезаписать свежее значение старым, если вы изменили другое поле: обновляются только изменённые, но снимок — прежний.

### Подвох 4. Ошибка сохранения оставляет сущности `Added`

После `DbUpdateException` `good` остался `Added`, а в базе 6 товаров (всё откатилось). Повторный `SaveChanges` без исправления причины упадёт снова.

### Подвох 5. SQLite не пакетирует

Десять вставок — десять команд. Выводы о количестве запросов, сделанные на SQLite, для SQL Server неверны: там они объединяются в пакеты.

### Подвох 6. Удаление по заглушке с лишними данными

`Remove(new Product { Id = 6, Name = "stub" })` — одна команда `DELETE ... WHERE "Id" = @p0`. Остальные поля заглушки игнорируются, если не настроена конкурентность: с токеном конкурентности заглушка должна нести его значение.

## Чек-лист code review

- [ ] Один `SaveChanges` на единицу работы, а не вызов в цикле.
- [ ] Для объектов извне используются DTO + загрузка или `Attach` с `IsModified`, а не слепой `Update`.
- [ ] Массовые изменения идут через `ExecuteUpdate`/`ExecuteDelete`, а не через загрузку тысяч строк.
- [ ] `DbUpdateException` обрабатывается, и после неё контекст не используется «как есть».
- [ ] После `ExecuteUpdate` загруженные объекты не используются без `Reload`.

## Компромиссы и альтернативы

| Подход | Плюс | Минус |
|---|---|---|
| Трекер + `SaveChanges` | граф, транзакция, переносимость | загрузка и память |
| `ExecuteUpdate`/`ExecuteDelete` | скорость, одна команда | мимо трекера, перехватчиков и транзакции `SaveChanges` |
| Сырой SQL (`ExecuteSql`) | полный контроль | нет типизации |
| Bulk-библиотеки / `COPY` | миллионы строк | внешняя зависимость, зависит от СУБД |

## Вопросы с собеседований

**1. Что делает `SaveChanges()` пошагово?**

<details><summary>Ответ</summary>

Вызывает `DetectChanges`, собирает команды, сортирует их по зависимостям, выполняет в транзакции пакетами, читает сгенерированные значения и принимает изменения (состояния → `Unchanged`).

</details>

**2. Что вернёт `SaveChanges()` и когда он ничего не отправляет?**

<details><summary>Ответ</summary>

Число затронутых строк. Если изменений нет — `0` и ни одной команды (проверено: `(0, 0)`).

</details>

**3. Чем `Update` отличается от `Attach` + `IsModified`?**

<details><summary>Ответ</summary>

`Update` помечает все столбцы изменёнными; `Attach` + `IsModified` — только выбранные. Первый перезапишет всё, что не пришло.

</details>

**4. Что произойдёт при `Add` родителя с новыми детьми?**

<details><summary>Ответ</summary>

Весь граф становится `Added`, `SaveChanges` вставит родителя, затем детей, и проставит внешние ключи (проверено: 3 строки для заказа с двумя строками).

</details>

**5. В чём риск `ExecuteUpdate` для уже загруженных объектов?**

<details><summary>Ответ</summary>

Трекер не обновляется: объект хранит старое значение (`25` против `100` в базе), пока не вызван `Reload` или не создан новый контекст.

</details>

**6. (Подвох) Что покажет `Entry(e).State` после изменения свойства без `SaveChanges`?**

<details><summary>Ответ</summary>

`Modified`: `Entry` сам вызывает `DetectChanges`. Чтобы получить `Unchanged`, нужно отключить `AutoDetectChangesEnabled`.

</details>

**7. Атомарен ли `SaveChanges`?**

<details><summary>Ответ</summary>

Да, он выполняется в одной транзакции: при ошибке откатывается всё (проверено: 6 товаров после неудачи), а сущности остаются в прежних состояниях (`Added`).

</details>

**8. Как удалить строку, не загружая её?**

<details><summary>Ответ</summary>

`Remove` на объекте-заглушке с ключом или `ExecuteDelete`. Обе формы шлют один `DELETE` без `SELECT`.

</details>

**9. Как EF Core упорядочивает команды?**

<details><summary>Ответ</summary>

Топологически, по внешним ключам: родители вставляются раньше детей, дети удаляются раньше родителей. Порядок `Add` в коде значения не имеет.

</details>

**10. (Подвох) Почему число команд на SQLite может не совпасть с SQL Server?**

<details><summary>Ответ</summary>

SQLite не пакетирует: десять вставок — десять команд. SQL Server объединяет их в пакеты (до `MaxBatchSize`), поэтому команд меньше.

</details>

**11. Что делает `ChangeTracker.Clear()` и когда это нужно?**

<details><summary>Ответ</summary>

Забывает все отслеживаемые объекты, не затрагивая базу. Применяется после ошибки сохранения или перед повторным использованием долгоживущего контекста.

</details>

## Шпаргалка

```text
Add/Update/Remove     меняют состояние, база не трогается
SaveChanges           DetectChanges → команды → транзакция → ключи обратно
Update                все столбцы; Attach + IsModified — выбранные
ExecuteUpdate/Delete  мгновенно, мимо трекера
Ошибка                откат всего, сущности остаются Added
SQLite                без пакетирования
```

## Связанные материалы

- [Обзор модуля](overview.ru.md), [базовая](basics.ru.md), [продвинутая](advanced.ru.md)
- [C# · EF Core, экспертная теория](../../../csharp/modules/15-ef-core/expert.ru.md)

## Источники

- [Saving Data](https://learn.microsoft.com/en-us/ef/core/saving/)
- [Change Detection and Notifications](https://learn.microsoft.com/en-us/ef/core/change-tracking/change-detection)
- [Efficient Updating](https://learn.microsoft.com/en-us/ef/core/performance/efficient-updating)
