---
title: "Отслеживание изменений: экспертная теория"
lang: ru
track: entity-framework-core
kind: module
doc: expert
slug: 08-change-tracking
part: 2
tags: [ef-core, change-tracking, detectchanges, asnotracking, identity-resolution]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Отслеживание изменений: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Код: [Ex05_Performance.cs](code/Examples/Ex05_Performance.cs).

## Под капотом

- **Снимки.** По умолчанию EF Core при отслеживании сущности копирует исходные значения всех свойств (snapshot change tracking). `DetectChanges` перебирает все отслеживаемые сущности и сравнивает текущие значения со снимками — стоимость линейна по числу объектов и свойств.
- **Когда вызывается `DetectChanges`.** Автоматически при `SaveChanges`, `Entry(...)`, `Local`, `Entries()` и других обращениях к трекеру. `ChangeTracker.AutoDetectChangesEnabled = false` отключает автоматику: изменение остаётся невидимым (`Unchanged`) до явного `DetectChanges()` (проверено).
- **Ссылки и ключи.** `DetectChanges` же выполняет fix-up навигаций и внешних ключей.
- **Прокси изменений.** Альтернатива снимкам — `UseChangeTrackingProxies` (прокси сами сообщают об изменениях, свойства `virtual`) или `INotifyPropertyChanged` с `ChangeTrackingStrategy.ChangedNotifications`: тогда `DetectChanges` не нужен.
- **Идентичность.** Трекер ведёт словарь «тип + ключ → запись»; поэтому два экземпляра с одним ключом в одном контексте невозможны: попытка `Attach` второго вызывает исключение.
- **Память.** Запись и снимок — это дополнительные объекты на каждую сущность; контекст, который живёт долго, держит всё загруженное (9 записей после повторных запросов тех же 6 товаров и 3 клиентов — дубликатов нет, но и освобождения нет).

## Справочник

| API | Что делает |
|---|---|
| `ChangeTracker.Entries()` / `Entries<T>()` | все записи |
| `ChangeTracker.HasChanges()` | есть ли изменения (запускает `DetectChanges`) |
| `ChangeTracker.DetectChanges()` | явный поиск изменений |
| `ChangeTracker.AutoDetectChangesEnabled` | автоматический `DetectChanges` |
| `ChangeTracker.Clear()` | забыть всё |
| `ChangeTracker.QueryTrackingBehavior` | режим запросов по умолчанию |
| `ChangeTracker.DebugView.ShortView / LongView` | текстовый вывод состояния |
| `ChangeTracker.Tracked`, `StateChanged` | события |
| `Entry(e).State`, `.Property`, `.Properties`, `.Reference`, `.Collection` | запись сущности |
| `Entry(e).OriginalValues`, `CurrentValues`, `GetDatabaseValues()` | наборы значений |
| `Entry(e).Reload()` | перечитать |
| `AsNoTracking`, `AsTracking`, `AsNoTrackingWithIdentityResolution` | режимы запроса |
| `Local` (у `DbSet`) | отслеживаемые объекты как коллекция |

## Подвохи

### Подвох 1. `HasChanges()` и `Entries()` дорогие

Они запускают `DetectChanges`: в цикле на тысячах сущностей квадратичная стоимость. Отключите автоматику на время массовой операции и вызовите `DetectChanges()` один раз.

### Подвох 2. При отключённом автодетекте изменения «пропадают»

`ManualDetect`: `Unchanged`, пока не вызван `DetectChanges()`, затем `Modified`. `SaveChanges` при выключенной автоматике тоже может не увидеть правок — вызовите `DetectChanges()` сами.

> ⚠️ Проверить: поведение `SaveChanges` при выключенном `AutoDetectChangesEnabled` описано по документации; запуском подтверждён только `Entry().State`.

### Подвох 3. Запрос не обновляет отслеживаемые объекты

Повторный запрос возвращает старый объект с вашими значениями (`99`), а не данные из базы. Нужен `Reload` или `AsNoTracking`.

### Подвох 4. Два экземпляра с одним ключом

`Attach` второго объекта с уже отслеживаемым ключом вызывает `InvalidOperationException`. Для отключённых объектов используйте `SetValues` на уже отслеживаемом или `Clear()` перед присоединением.

> ⚠️ Проверить: исключение при `Attach` описано по документации и не запускалось.

### Подвох 5. `AsNoTracking` + `Include` без разрешения идентичности

Пять заказов дали пять экземпляров клиента вместо трёх; сравнение клиентов по ссылке сломается.

### Подвох 6. Событие `StateChanged` не срабатывает при загрузке

При загрузке запросом приходит `Tracked`, а `StateChanged` — только при последующих переходах (`Unchanged->Modified`).

## Чек-лист code review

- [ ] Запросы только на чтение используют `AsNoTracking` (с `...WithIdentityResolution`, если нужны общие экземпляры).
- [ ] Контекст короткоживущий: нет контекста-синглтона и накопления сущностей.
- [ ] Входящие DTO применяются через `SetValues` на загруженной сущности, а не заменой объекта.
- [ ] Нет изменения объектов из `AsNoTracking` в расчёте на сохранение.
- [ ] При массовых операциях автоопределение изменений отключено осознанно, а `DetectChanges()` вызывается явно.

## Компромиссы и альтернативы

| Подход | Плюс | Минус |
|---|---|---|
| Снимки (по умолчанию) | работают с любыми POCO | `DetectChanges` линеен |
| Прокси изменений | без сканирования | `virtual`-свойства, прокси-типы |
| `INotifyPropertyChanged` | без сканирования, чистые классы | ручная реализация |
| `AsNoTracking` | быстро и лёгко | нет сохранения изменений |
| Dapper / `ExecuteUpdate` | мимо трекера | нет графа и событий |

## Вопросы с собеседований

**1. Что такое `ChangeTracker` и зачем он нужен?**

<details><summary>Ответ</summary>

Хранит отслеживаемые сущности, их состояния и снимки значений; по нему `SaveChanges` строит команды и обеспечивает идентичность.

</details>

**2. Как EF Core узнаёт, что свойство изменилось?**

<details><summary>Ответ</summary>

`DetectChanges` сравнивает текущие значения со снимком исходных (или получает уведомления при прокси / `INotifyPropertyChanged`).

</details>

**3. Когда запускается `DetectChanges`?**

<details><summary>Ответ</summary>

Автоматически при `SaveChanges`, `Entry`, `Entries`, `HasChanges`, `Local` и т. п.; отключается `AutoDetectChangesEnabled = false`.

</details>

**4. (Подвох) Что вернёт повторный запрос той же строки после `robot.Price = 99m`?**

<details><summary>Ответ</summary>

Тот же объект с `Price == 99`; `OriginalValue` — `25` (проверено).

</details>

**5. Чем `AsNoTracking` отличается от `AsNoTrackingWithIdentityResolution`?**

<details><summary>Ответ</summary>

Второй возвращает один экземпляр на каждую сущность в пределах запроса (3 клиента вместо 5), оба не отслеживают результат.

</details>

**6. (Подвох) `SaveChanges` после изменения объекта из `AsNoTracking` — что произойдёт?**

<details><summary>Ответ</summary>

Вернёт `0`: изменение не видно, база не изменится (проверено).

</details>

**7. Как применить DTO к сущности, изменив только отличающиеся поля?**

<details><summary>Ответ</summary>

`context.Entry(entity).CurrentValues.SetValues(dto)`: в `UPDATE` попадают только изменённые столбцы.

</details>

**8. Что делают `GetDatabaseValues` и `Reload`?**

<details><summary>Ответ</summary>

Первый читает актуальную строку, не меняя объект; второй загружает её в объект и сбрасывает правки.

</details>

**9. Как ускорить массовую вставку или изменение при большом числе сущностей?**

<details><summary>Ответ</summary>

Отключить `AutoDetectChangesEnabled`, вызвать `DetectChanges()` один раз, использовать `ExecuteUpdate`/`ExecuteDelete` или пакетные инструменты.

</details>

**10. Для чего события `Tracked` и `StateChanged`?**

<details><summary>Ответ</summary>

Журналирование и отладка: `Tracked` — сущность стала отслеживаемой, `StateChanged` — смена состояния (не при загрузке).

</details>

**11. Что делает `ChangeTracker.Clear()` и чем отличается от `Dispose` контекста?**

<details><summary>Ответ</summary>

Забывает все записи, но контекст остаётся рабочим (проверено: `0` записей, следующий запрос возвращает новый объект). `Dispose` освобождает контекст целиком.

</details>

## Шпаргалка

```text
Entries / State          что отслежено и в каком состоянии
DetectChanges            сравнение со снимком; авто при SaveChanges/Entry
AsNoTracking             чтение без трекера
...WithIdentityResolution общие экземпляры без трекера
SetValues                DTO на сущность, только отличия
Reload / GetDatabaseValues перечитать / посмотреть базу
Clear                    забыть всё
```

## Связанные материалы

- [Обзор](overview.ru.md), [базовая](basics.ru.md), [продвинутая](advanced.ru.md)
- [C# · EF Core, экспертная теория](../../../csharp/modules/15-ef-core/expert.ru.md)

## Источники

- [Change Detection and Notifications](https://learn.microsoft.com/en-us/ef/core/change-tracking/change-detection)
- [Change Tracking in EF Core](https://learn.microsoft.com/en-us/ef/core/change-tracking/)
- [Tracking vs. No-Tracking Queries](https://learn.microsoft.com/en-us/ef/core/querying/tracking)
