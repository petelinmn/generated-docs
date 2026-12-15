---
title: "Перехватчики и аудит: экспертная теория"
lang: ru
track: entity-framework-core
kind: module
doc: expert
slug: 16-interceptors-and-auditing
part: 3
tags: [ef-core, interceptors, auditing, soft-delete, multitenancy, query-filters, save-changes, events]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Перехватчики и аудит: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Код: [Ex01_Interceptors.cs](code/Examples/Ex01_Interceptors.cs), [Ex02_CommandsAndEvents.cs](code/Examples/Ex02_CommandsAndEvents.cs).

## Устройство изнутри

**Какие бывают перехватчики.** В пространстве имён `Microsoft.EntityFrameworkCore.Diagnostics` (проверено по сборке EF Core 11.0) есть интерфейсы и базовые классы:

| Интерфейс | Базовый класс | Что перехватывает |
|---|---|---|
| `ISaveChangesInterceptor` | `SaveChangesInterceptor` | `SavingChanges`, `SavedChanges`, `SaveChangesFailed`, `SaveChangesCanceled`, `ThrowingConcurrencyException` (каждый с асинхронной парой) |
| `IDbCommandInterceptor` | `DbCommandInterceptor` | выполнение команд: читатель, `ExecuteNonQuery`, скаляр, создание и сбой команды |
| `IDbConnectionInterceptor` | `DbConnectionInterceptor` | открытие и закрытие соединения |
| `IDbTransactionInterceptor` | `DbTransactionInterceptor` | начало, фиксация и откат транзакции, точки сохранения |
| `IMaterializationInterceptor` | — | создание объекта и инициализация свойств при чтении |
| `IQueryExpressionInterceptor` | — | дерево выражения запроса до компиляции |
| `IIdentityResolutionInterceptor` | `UpdatingIdentityResolutionInterceptor`, `IgnoringIdentityResolutionInterceptor` | конфликт при присоединении объекта с уже отслеживаемым ключом |
| `IInstantiationBindingInterceptor` | — | выбор конструктора сущности |

**Регистрация.** `AddInterceptors(...)` в параметрах контекста. Один экземпляр обслуживает все контексты этих параметров: проверено счётчиком — два контекста, два вызова `SavingChanges` на одном экземпляре (`2`). Поэтому состояние в перехватчике должно быть потокобезопасным (`Interlocked`, неизменяемые поля) или отсутствовать. Для зависимостей из DI перехватчик регистрируют как сервис и добавляют через `AddInterceptors(sp.GetRequiredService<...>())` в перегрузке `AddDbContext((sp, options) => ...)`.

**Результат перехватчика.** Параметр `InterceptionResult<T>` позволяет подавить операцию: `InterceptionResult<int>.SuppressWithResult(0)` отменяет сохранение без исключения. Проверено: вызов вернул `0`, в таблице `0` строк.

**Два входа — две реализации.** Синхронный `SaveChanges` вызывает `SavingChanges`, асинхронный `SaveChangesAsync` — `SavingChangesAsync`. Если переопределён только синхронный метод, асинхронный путь перехватчик не затрагивает: проверено, `CreatedAt` заполнен после `SaveChanges` (`True`) и пуст после `SaveChangesAsync` (`False`).

**Команды.** Запрос идёт через `ReaderExecuting`, а массовые `ExecuteUpdate`/`ExecuteDelete` — через `NonQueryExecuting`. Перехватчик, переопределивший только `ReaderExecuting`, пропустит `ExecuteUpdate`: проверено — после добавления `NonQueryExecuting` команда с `UPDATE` помечена (`1`). При этом `SaveChangesInterceptor` для `ExecuteUpdate` не срабатывает: метка `UpdatedAt` осталась прежней (проверено: `False`).

## Справочник

| Что | Как |
|---|---|
| Зарегистрировать | `optionsBuilder.AddInterceptors(a, b)` |
| Порядок | как зарегистрированы: первый вызывается первым |
| Отменить операцию | `InterceptionResult<int>.SuppressWithResult(0)` (для сохранения) |
| Изменить команду | присвоить `command.CommandText` в `ReaderExecuting`/`NonQueryExecuting` |
| Сущности в сохранении | `eventData.Context.ChangeTracker.Entries<T>()` (вызывает `DetectChanges`) |
| Метка запроса | `query.TagWith("текст")` |
| События | `SavingChanges`, `SavedChanges`, `SaveChangesFailed`, `ChangeTracker.Tracked`, `StateChanged` |
| Игнорировать фильтр | `IgnoreQueryFilters()` или `IgnoreQueryFilters(["Имя"])` |

## Подвохи

### Подвох 1. Порядок перехватчиков

Аудит, зарегистрированный раньше мягкого удаления, увидит `Deleted`; зарегистрированный позже — `Modified` (проверено: запись `Modified 1 DeletedAt: null -> ..., IsDeleted: False -> True`). Определяйте порядок осознанно и фиксируйте тестом.

### Подвох 2. Только синхронный метод

Перехватчик с одним `SavingChanges` молча не работает для `SaveChangesAsync` (`(True, False)`). Всегда переопределяйте обе версии.

### Подвох 3. `ExecuteUpdate` и `ExecuteDelete` мимо перехватчика сохранения

Массовые операции не создают `ChangeTracker`-записей: ни метки времени, ни мягкое удаление, ни аудит не сработают. Заполняйте `UpdatedAt` в самом выражении (`SetProperty`) и не используйте `ExecuteDelete` для сущностей с мягким удалением.

### Подвох 4. Фильтр без значения арендатора

Сущность с `TenantId`, не совпадающим с арендатором контекста, не видна даже сразу после добавления: запрос по ней вернёт пусто (так сломался первый вариант примера, где у заметки был `TenantId = ""`). Подставляйте арендатора до сохранения.

### Подвох 5. Ключ добавленной сущности

В `SavingChanges` ключ, выдаваемый базой, ещё не известен. Для аудита вставок записывайте то, что уже есть, или используйте `SavedChanges` с отдельной записью.

### Подвох 6. События не вмешиваются

`SavingChanges` как событие нельзя использовать, чтобы отменить сохранение или подменить результат; для этого нужен перехватчик.

## Чек-лист code review

- [ ] Переопределены и синхронный, и асинхронный методы перехватчика.
- [ ] Порядок регистрации перехватчиков задан и покрыт тестом.
- [ ] В перехватчике нет изменяемого состояния без синхронизации: экземпляр общий для контекстов.
- [ ] Время берётся из `TimeProvider`, а не из `DateTime.UtcNow`.
- [ ] Для сущностей с аудитом, мягким удалением или арендатором не используются `ExecuteUpdate`/`ExecuteDelete` без явной замены правил.
- [ ] Глобальные фильтры (арендатор, мягкое удаление) покрыты тестами, а каждый `IgnoreQueryFilters` обоснован.
- [ ] Перехватчик не содержит бизнес-логики и не обращается к базе по собственной инициативе.

## Компромиссы и альтернативы

| Подход | Плюс | Минус |
|---|---|---|
| Перехватчик `SaveChanges` | правило в одном месте | неявный; не видит `ExecuteUpdate` |
| Переопределение `SaveChanges` в контексте | проще читать | только один контекст, нет повторного использования |
| События | не нужен подкласс | не могут вмешаться |
| Триггеры в базе | работают для любого клиента | логика вне кода; сложнее тестировать |
| Темпоральные таблицы (SQL Server) | история без кода | зависит от СУБД |
| Явный слой приложения | прозрачно | можно обойти |

## Вопросы с собеседований

**1. Чем перехватчик отличается от события контекста?**

<details><summary>Ответ</summary>

Перехватчик может изменить операцию или отменить её (`SuppressWithResult`), событие только наблюдает. Событию не нужен подкласс и регистрация в параметрах.

</details>

**2. (Подвох) Почему перехватчик не сработал при `SaveChangesAsync`?**

<details><summary>Ответ</summary>

Переопределён только `SavingChanges`; асинхронный путь вызывает `SavingChangesAsync`. Проверено: `(True, False)`.

</details>

**3. В каком порядке выполняются перехватчики?**

<details><summary>Ответ</summary>

В порядке регистрации. Мягкое удаление до аудита даёт запись `Modified`, иначе — `Deleted`.

</details>

**4. Как отменить сохранение без исключения?**

<details><summary>Ответ</summary>

`InterceptionResult<int>.SuppressWithResult(0)` в `SavingChanges`: вернётся `0`, строка не записана.

</details>

**5. (Подвох) Сработает ли перехватчик сохранения при `ExecuteUpdate`?**

<details><summary>Ответ</summary>

Нет: массовые операции идут мимо `SaveChanges`, `UpdatedAt` не меняется. Командный перехватчик через `NonQueryExecuting` команду увидит.

</details>

**6. Как сделать аудит атомарным с изменением данных?**

<details><summary>Ответ</summary>

Добавить записи аудита в контекст внутри `SavingChanges`: они сохранятся той же транзакцией `SaveChanges`.

</details>

**7. Почему у вставки в аудите нет ключа?**

<details><summary>Ответ</summary>

Ключ выдаётся базой при записи; в `SavingChanges` его ещё нет. Записывайте значения свойств или создавайте запись после сохранения.

</details>

**8. Как реализовать мягкое удаление?**

<details><summary>Ответ</summary>

Перехватчик превращает `Deleted` в `Modified` с флагом `IsDeleted`, глобальный фильтр скрывает такие строки, `IgnoreQueryFilters(["SoftDelete"])` показывает их.

</details>

**9. Как фильтр узнаёт текущего арендатора?**

<details><summary>Ответ</summary>

Выражение фильтра читает свойство контекста; значение передаётся параметром запроса и перечитывается при каждом выполнении. После смены `TenantId` тот же контекст видит строки другого арендатора.

</details>

**10. Почему в перехватчике надо брать время из `TimeProvider`?**

<details><summary>Ответ</summary>

Тест подменяет часы и проверяет точные значения (`2026-01-01 10:00` и `2026-01-02 10:00`).

</details>

**11. (Подвох) Один экземпляр перехватчика — один контекст?**

<details><summary>Ответ</summary>

Нет: экземпляр общий для всех контекстов с этими параметрами (счётчик увидел `2` сохранения от двух контекстов). Состояние должно быть потокобезопасным.

</details>

**12. Чем `ReaderExecuting` отличается от `NonQueryExecuting`?**

<details><summary>Ответ</summary>

Запросы идут через читатель, команды без результирующего набора (`ExecuteUpdate`, `ExecuteDelete`) — через `ExecuteNonQuery`. Метка в одном методе не затронет другой.

</details>

## Шпаргалка

```text
AddInterceptors(a, b)          порядок = порядок выполнения
SaveChangesInterceptor         SavingChanges + SavingChangesAsync (оба!)
DbCommandInterceptor           ReaderExecuting / NonQueryExecuting
SuppressWithResult(0)          отменить сохранение без исключения
ExecuteUpdate/ExecuteDelete    мимо перехватчика сохранения
HasQueryFilter("Имя", ...)     мягкое удаление, арендатор
IgnoreQueryFilters(["Имя"])    отключить один фильтр
TagWith("...")                 метка запроса в SQL
```

## Связанные материалы

- [Продвинутый уровень](advanced.ru.md), [Внутреннее устройство](../15-internals/expert.ru.md), [Конкурентность](../09-concurrency/expert.ru.md).

## Источники

- [Interceptors](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/interceptors)
- [ExecuteUpdate and ExecuteDelete](https://learn.microsoft.com/en-us/ef/core/saving/execute-insert-update-delete)
- [Global query filters](https://learn.microsoft.com/en-us/ef/core/querying/filters)
