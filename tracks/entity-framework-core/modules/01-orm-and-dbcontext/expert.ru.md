---
title: "ORM и DbContext: экспертная теория"
lang: ru
track: entity-framework-core
kind: module
doc: expert
slug: 01-orm-and-dbcontext
part: 1
tags: [ef-core, dbcontext, internals, model-cache, connection-pooling, interview]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# ORM и DbContext: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

### Что находится внутри `DbContext`

```mermaid
flowchart TD
    C["DbContext"] --> O["DbContextOptions<br/>(провайдер, строка, расширения)"]
    C --> S["Внутренний IServiceProvider<br/>(службы EF Core)"]
    S --> M["Model<br/>(кэшируется на тип контекста)"]
    S --> T["ChangeTracker / StateManager"]
    S --> Q["Конвейер запросов"]
    S --> D["Database facade<br/>(соединение, транзакции)"]
```

- **Параметры** (`DbContextOptions`) — набор «расширений», по одному на провайдер и функцию (`UseSqlite` добавляет своё расширение).
- **Внутренний провайдер служб.** У EF Core есть собственный контейнер зависимостей, отдельный от вашего. Службы — `StateManager`, компилятор запросов, генератор SQL — берутся из него. Этот контейнер кэшируется по конфигурации параметров.
- **Модель (`IModel`)** строится один раз для типа контекста и параметров: метод `OnModelCreating` вызывается единожды, а не для каждого экземпляра. Проверка: три контекста подряд вызвали `OnModelCreating` один раз.
- **`Database`** — фасад над соединением и транзакциями; **`ChangeTracker`** — над отслеживанием изменений.

### Открытие соединения

Соединение открывается лениво: при первой команде и закрывается сразу после неё, если вы не открыли его сами. В примерах мы открываем `SqliteConnection` заранее и передаём в `UseSqlite`: пока оно открыто, база `:memory:` жива. Для настоящих СУБД соединение берётся из пула ADO.NET-провайдера.

### Как работает пулинг

`AddDbContextPool` создаёт `DbContextPool<T>`: при `Dispose` экземпляр сбрасывается (`ResetState`), а не освобождается, и возвращается в пул, если он не переполнен. Сброс очищает трекер и внутренние флаги, но **не** ваши поля. Пул ограничен `poolSize` (по умолчанию 1024); сверх него экземпляры создаются как обычно и выбрасываются.

## Справочник

### Основные члены `DbContext`

| Член | Назначение |
|---|---|
| `Set<T>()` | получить `DbSet<T>` по типу |
| `Add`, `Update`, `Remove`, `Attach` (и `AddRange`…) | пометить объекты, тип определяется сам |
| `SaveChanges()` / `SaveChangesAsync()` | записать изменения в одной транзакции |
| `Entry(obj)` | доступ к состоянию и свойствам сущности |
| `ChangeTracker` | список отслеживаемых сущностей, настройки отслеживания |
| `Database` | соединение, транзакции, `EnsureCreated`, `Migrate`, `ExecuteSql` |
| `Model` | описание модели (метаданные) |
| `ContextId` | идентификатор экземпляра и его «аренды» (lease) в пуле |
| `Dispose()` / `DisposeAsync()` | освободить контекст |

### Средства настройки `DbContextOptionsBuilder`

| Метод | Назначение |
|---|---|
| `UseSqlite` / `UseNpgsql` / `UseSqlServer` | провайдер и строка подключения |
| `LogTo` | простое логирование |
| `UseLoggerFactory` | подключить `ILoggerFactory` |
| `EnableSensitiveDataLogging` | значения параметров в логах |
| `EnableDetailedErrors` | подробные ошибки чтения |
| `UseQueryTrackingBehavior` | отслеживание по умолчанию (`TrackAll`, `NoTracking`, …) |
| `AddInterceptors` | перехватчики команд, соединений, `SaveChanges` |
| `ConfigureWarnings` | политика предупреждений |
| `UseModel` | готовая скомпилированная модель |

### Регистрация в DI

| Метод | Время жизни | Когда |
|---|---|---|
| `AddDbContext<T>` | scoped | обычное приложение |
| `AddDbContextPool<T>` | scoped, с пулом | высокая частота запросов |
| `AddDbContextFactory<T>` | фабрика singleton, контекст создаёт вызывающий | фоновые службы, Blazor Server |
| `AddPooledDbContextFactory<T>` | фабрика с пулом | сочетание двух предыдущих |

## Подвохи

### Подвох 1. База `:memory:` в строке подключения исчезает

```csharp
var options = new DbContextOptionsBuilder<Ctx>().UseSqlite("DataSource=:memory:").Options;
using var context = new Ctx(options);
context.Database.EnsureCreated();
context.Clients.Add(new Item { Name = "a" });
context.SaveChanges(); // DbUpdateException
```

Результат (из запуска): `DbUpdateException`, внутреннее исключение — `SQLite Error 1: 'no such table: Clients'`. `EnsureCreated` открыл соединение, создал таблицу и закрыл его: вместе с соединением исчезла база. `SaveChanges` открыл уже новое, пустое. Решение — одно общее открытое `SqliteConnection`.

### Подвох 2. Имя таблицы берётся из `DbSet`, а не из класса

```csharp
public class Ctx(DbContextOptions<Ctx> o) : DbContext(o)
{
    public DbSet<Item> Clients => Set<Item>();
}
// context.Model.FindEntityType(typeof(Item))!.GetTableName() == "Clients"
```

Если для типа есть `DbSet`, соглашение берёт имя таблицы из свойства. Без `DbSet` — из имени класса.

### Подвох 3. Scoped-контекст в singleton

```csharp
services.AddDbContext<Ctx>(o => o.UseSqlite("DataSource=:memory:"));
services.AddSingleton<Holder>();           // Holder(Ctx c)
// provider built with ValidateScopes = true:
```

Результат: `InvalidOperationException: Cannot consume scoped service 'Microsoft.EntityFrameworkCore.DbContextOptions`1[Ctx]' from singleton 'Holder'.` Проверка областей по умолчанию включается в окружении Development; без неё контекст «залипнет» в singleton и будет жить вечно — с накопленным трекером и без потокобезопасности.

### Подвох 4. Пул не сбрасывает ваши поля

Если в классе контекста есть поле, зависящее от запроса (например, `TenantId`), оно переживёт возврат в пул. В примере [Ex03_Lifetime.cs](code/Examples/Ex03_Lifetime.cs) после повторного использования трекер пуст (`0`), но объект тот же — любое собственное состояние осталось бы.

### Подвох 5. `OnModelCreating` вызывается не на каждый экземпляр

Не кладите в него код с побочными эффектами или зависимостью от состояния экземпляра: для одной конфигурации параметров он выполнится один раз. Если модель должна зависеть от значения (например, схема по арендатору), нужен `IModelCacheKeyFactory` — тема [модуля 16](../../overview.ru.md#часть-3-темы-для-опытных).

## Чек-лист code review

- [ ] `DbContext` создаётся на единицу работы и освобождается (`using` или DI), а не хранится в статическом поле.
- [ ] Строка подключения и провайдер берутся из конфигурации, а не зашиты в код.
- [ ] Нет синхронных вызовов в асинхронном коде (`ToList()` вместо `ToListAsync()` внутри `async`).
- [ ] Запросы не материализуются раньше времени (`ToList()` перед `Where`).
- [ ] Журнал SQL и подробные ошибки включены только там, где это допустимо (чувствительные данные).

## Компромиссы и альтернативы

| Решение | Выбирайте, когда | Альтернатива |
|---|---|---|
| EF Core | богатая модель, транзакции, миграции | Dapper, ADO.NET |
| `AddDbContext` | типичный веб-запрос | фабрика для долгоживущих служб |
| Пулинг | очень много коротких запросов | обычный `AddDbContext` |
| `OnConfiguring` | примеры и утилиты | `DbContextOptions` через DI |

## Вопросы с собеседований

**1. Что такое `DbContext` и в чём его ответственность?**

<details><summary>Ответ</summary>

Сеанс работы с базой и единица работы: хранит параметры, знает модель, выполняет запросы, отслеживает загруженные сущности (`ChangeTracker`) и записывает изменения одной транзакцией через `SaveChanges`.

</details>

**2. Какое время жизни у `DbContext` в ASP.NET Core по умолчанию и почему?**

<details><summary>Ответ</summary>

Scoped — один на запрос. Контекст не потокобезопасен и накапливает отслеживаемые объекты, поэтому его создают на единицу работы и освобождают.

</details>

**3. Можно ли использовать один `DbContext` из нескольких потоков?**

<details><summary>Ответ</summary>

Нет. Параллельные операции на одном экземпляре вызывают `InvalidOperationException` (детектор параллельного использования). Для параллельной работы берут отдельный контекст из `IDbContextFactory<T>` на каждую задачу.

</details>

**4. Чем `AddDbContextPool` отличается от `AddDbContext`?**

<details><summary>Ответ</summary>

Пул переиспользует экземпляры: после `Dispose` EF Core сбрасывает состояние (трекер) и возвращает объект в пул (до 1024 по умолчанию). Это снижает затраты на создание, но собственное состояние контекста не сбрасывается — оно «протечёт».

</details>

**5. Сколько раз вызывается `OnModelCreating`, если создать три экземпляра контекста?**

<details><summary>Ответ</summary>

Один: модель кэшируется на тип контекста и конфигурацию параметров (проверено запуском: три контекста — один вызов).

</details>

**6. (Подвох) Почему `UseSqlite("DataSource=:memory:")` ломает пример с `EnsureCreated` и `SaveChanges`?**

<details><summary>Ответ</summary>

Каждое открытое соединение к `:memory:` — отдельная пустая база. `EnsureCreated` открывает и закрывает соединение, после чего таблица пропадает. Нужно открыть `SqliteConnection` вручную и передать его в `UseSqlite`.

</details>

**7. Откуда берётся имя таблицы для сущности?**

<details><summary>Ответ</summary>

Из имени свойства `DbSet<T>` в контексте, а если `DbSet` нет — из имени класса. Переопределяется `ToTable("...")` или атрибутом `[Table]`.

</details>

**8. Когда нужна `IDbContextFactory<T>`?**

<details><summary>Ответ</summary>

Когда scoped-контекст не годится: singleton-сервисы, фоновые задачи, параллельная работа, Blazor Server. Фабрика — singleton, а контекст создаётся и освобождается вызывающим кодом.

</details>

**9. Чем `ToQueryString()` отличается от логирования через `LogTo`?**

<details><summary>Ответ</summary>

`ToQueryString()` возвращает SQL одного запроса **без выполнения**. `LogTo` пишет все выполненные команды и события во время работы. Для отладки конкретного запроса — первое, для наблюдения за приложением — второе.

</details>

**10. Почему `EnableSensitiveDataLogging` нельзя включать в production?**

<details><summary>Ответ</summary>

Он добавляет в логи значения параметров и данных — персональные данные и секреты могут попасть в журналы.

</details>

**11. (Подвох) Что произойдёт, если внедрить scoped `DbContext` в singleton-сервис?**

<details><summary>Ответ</summary>

С включённой проверкой областей (`ValidateScopes`, по умолчанию в Development) — `InvalidOperationException: Cannot consume scoped service ... from singleton`. Без проверки контекст «залипнет» на всё время жизни приложения: накопленный трекер, устаревшие данные, гонки между потоками.

</details>

**12. Чем `EnsureCreated` отличается от миграций?**

<details><summary>Ответ</summary>

`EnsureCreated` создаёт схему с нуля, если базы нет, и не ведёт историю; его нельзя совмещать с миграциями. Миграции версионируют схему и применяются инкрементально (модуль 06).

</details>

## Шпаргалка

```text
DbContext          единица работы; scoped; не потокобезопасен
DbSet<T>           вход в запросы; имя таблицы по умолчанию = имя свойства
AddDbContext       scoped, один на запрос
AddDbContextPool   пул экземпляров (1024), сбрасывает трекер, не ваши поля
AddDbContextFactory / IDbContextFactory<T>   для singleton, фоновых задач, параллелизма
ToQueryString()    SQL без выполнения
LogTo(...)         журнал команд
:memory: + строка  база исчезает при закрытии соединения → общий SqliteConnection
```

## Связанные материалы

- [Обзор модуля](overview.ru.md), [базовая](basics.ru.md), [продвинутая](advanced.ru.md)
- [C# · EF Core, экспертный уровень](../../../csharp/modules/15-ef-core/expert.ru.md)
- [C# · Многопоточность](../../../csharp/modules/18-concurrency/overview.ru.md)
- [ASP.NET Core · Конфигурация и DI](../../../aspnet-core/modules/07-configuration-and-di/overview.ru.md)

## Источники

- [DbContext Lifetime, Configuration, and Initialization](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/)
- [Advanced Performance Topics](https://learn.microsoft.com/en-us/ef/core/performance/advanced-performance-topics)
- [Model caching and `IModelCacheKeyFactory`](https://learn.microsoft.com/en-us/ef/core/modeling/dynamic-model)
- [Disposal of context in the DI container](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/#dbcontext-in-dependency-injection-for-aspnet-core)
