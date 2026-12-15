---
title: "ORM и DbContext: продвинутая теория"
lang: ru
track: entity-framework-core
kind: module
doc: advanced
slug: 01-orm-and-dbcontext
part: 1
tags: [ef-core, dbcontext, dependency-injection, connection-pooling, logging]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# ORM и DbContext: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md): модель, `DbContext`, `DbSet`, `SaveChanges`.

## Время жизни контекста

Правило: **один контекст — одна единица работы**. В веб-приложении это один HTTP-запрос. Причины:

- контекст отслеживает все загруженные объекты, поэтому долгоживущий экземпляр копит память и устаревшие данные;
- он **не потокобезопасен**: два параллельных вызова на одном экземпляре приводят к `InvalidOperationException`;
- соединение с базой берётся из пула только на время операции, но состояние контекста живёт, пока жив он сам.

`AddDbContext` регистрирует контекст как **scoped**: один экземпляр на область (scope), в ASP.NET Core — на запрос.

```csharp
var services = new ServiceCollection();
services.AddDbContext<ShopContext>(o => o.UseSqlite(connection));
using ServiceProvider provider = services.BuildServiceProvider();

using IServiceScope scope = provider.CreateScope();
var a1 = scope.ServiceProvider.GetRequiredService<ShopContext>();
var a2 = scope.ServiceProvider.GetRequiredService<ShopContext>();
// a1 and a2 are the same object inside one scope, a different object in another scope.
```

Проверка в [Ex03_Lifetime.cs](code/Examples/Ex03_Lifetime.cs): в одной области экземпляр один и тот же, в разных — разные (`(True, True)`).

## Фабрика контекстов

Когда scoped-контекст не подходит — в singleton-сервисе, фоновой задаче, приложении Blazor Server, где «запрос» длится всю сессию, — регистрируют фабрику:

```csharp
services.AddDbContextFactory<ShopContext>(o => o.UseSqlite(connection));

var factory = provider.GetRequiredService<IDbContextFactory<ShopContext>>();
using ShopContext context = factory.CreateDbContext();
```

Фабрика — singleton, сама создаёт контекст, а освобождает его вызывающий код. Каждый контекст имеет свой `ChangeTracker`: загрузка в одном не видна в другом (в примере второй контекст отслеживает `0` сущностей).

## Пулинг контекстов

`AddDbContextPool` держит набор готовых экземпляров. После `Dispose` контекст возвращается в пул, а EF Core **сбрасывает его состояние** и отдаёт повторно.

```csharp
services.AddDbContextPool<ShopContext>(o => o.UseSqlite(connection));
```

В примере второй scope получил **тот же объект** (`sameObjectReused = true`), но с пустым трекером (`trackedAfterReuse = 0`). Это экономит время на создании контекста и внутренних служб; размер пула по умолчанию — 1024.

Ограничения пулинга:

- контекст не должен хранить собственное изменяемое состояние (поля, которые зависят от запроса): оно не сбрасывается;
- в конструктор пулируемого контекста нельзя внедрять scoped-службы: пул живёт как singleton;
- выигрыш заметен только при очень частом создании контекстов — измеряйте перед включением.

## Видимость SQL и диагностика

| Средство | Для чего |
|---|---|
| `ToQueryString()` | SQL одного запроса без выполнения |
| `LogTo(log.Add, ...)` | все команды и события в нужный приёмник |
| `EnableSensitiveDataLogging()` | значения параметров в логах (только для разработки!) |
| `EnableDetailedErrors()` | подробности ошибок чтения данных |
| `context.Database.GenerateCreateScript()` | скрипт схемы по текущей модели |

`LogTo` с фильтром по `RelationalEventId.CommandExecuted` оставляет только выполненные команды:

```csharp
DbContextOptions<ShopContext> options = new DbContextOptionsBuilder<ShopContext>()
    .UseSqlite(connection)
    .LogTo(log.Add, [RelationalEventId.CommandExecuted])
    .Options;
```

После `Add` + `SaveChanges` + `Count()` в журнале два сообщения (SQL взят из реального запуска):

```text
Executed DbCommand (0ms) [Parameters=[@p0='?', @p1='?' (Size = 3)], CommandType='Text', CommandTimeout='30'] INSERT INTO "Customers" ("Email", "Name") VALUES (@p0, @p1) RETURNING "Id";
Executed DbCommand (0ms) [Parameters=[], CommandType='Text', CommandTimeout='30'] SELECT COUNT(*) FROM "Customers" AS "c"
```

Значения параметров скрыты (`'?'`), пока не включено `EnableSensitiveDataLogging`. В production пользуйтесь `Microsoft.Extensions.Logging` и категорией `Microsoft.EntityFrameworkCore.Database.Command`. Код: [Ex02_Options.cs](code/Examples/Ex02_Options.cs).

## Настройка: `OnConfiguring` или `DbContextOptions`

| Способ | Плюсы | Минусы |
|---|---|---|
| `DbContextOptions` через конструктор и DI | тесты подменяют провайдер, строка подключения в конфигурации | нужен конструктор с параметром |
| `OnConfiguring` внутри контекста | работает «из коробки», удобно для примеров | жёстко связывает контекст с базой и мешает тестам |

В приложениях выбирайте первый вариант. Если в `OnConfiguring` всё же есть логика, проверяйте `optionsBuilder.IsConfigured`, чтобы не затереть настройки из DI.

## ORM, микро-ORM и ADO.NET

| Подход | Контроль над SQL | Скорость разработки | Накладные расходы |
|---|---|---|---|
| ADO.NET (`DbCommand`) | полный | низкая | минимальные |
| Микро-ORM ([Dapper](../../../csharp/libraries/dapper/overview.ru.md)) | полный, SQL пишете сами | средняя | малые |
| EF Core | через LINQ, SQL при необходимости | высокая | отслеживание, перевод запросов |

Это не взаимоисключающие варианты: частая практика — EF Core для записи и обычных запросов, Dapper или `FromSql` для тяжёлых отчётов.

## Лучшие практики

- Создавайте контекст на единицу работы, освобождайте через `using`/DI.
- Регистрируйте через `AddDbContext`; фабрику — для singleton и фоновых задач.
- Включайте логирование SQL в разработке и смотрите на него регулярно.
- Не передавайте контекст между потоками и не выполняйте на нём параллельные запросы.
- Не включайте пулинг «на всякий случай»: сначала измерьте.

## Частые ошибки

- ❌ Внедрить scoped `DbContext` в singleton → ✅ использовать `IDbContextFactory<T>` и создавать контекст внутри метода; при включённой проверке областей (по умолчанию в окружении Development) DI сам бросит исключение.
- ❌ Выполнять `Task.WhenAll` на одном контексте → ✅ по контексту на параллельную задачу из фабрики.
- ❌ Оставить `EnableSensitiveDataLogging` в production → ✅ значения параметров попадают в логи; включайте только локально.
- ❌ Хранить в пулируемом контексте состояние запроса → ✅ состояние не сбрасывается и «протечёт» к следующему запросу.

## Сравнение с другими треками

- Python: сессия SQLAlchemy играет ту же роль «единицы работы», см. [Python · Работа с БД](../../../python/modules/20-databases/overview.ru.md).
- Go: стандартный `database/sql` ближе к ADO.NET, см. [Go · Базы данных](../../../golang/modules/13-databases/overview.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md), [базовая теория](basics.ru.md), [экспертная теория](expert.ru.md)
- [C# · DI, конфигурация, логирование](../../../csharp/modules/13-di-config-logging/overview.ru.md)
- [ASP.NET Core · Конфигурация и DI](../../../aspnet-core/modules/07-configuration-and-di/overview.ru.md)
- [C# · Многопоточность](../../../csharp/modules/18-concurrency/overview.ru.md)

## Источники

- [DbContext Lifetime, Configuration, and Initialization](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/)
- [Advanced Performance Topics: DbContext pooling](https://learn.microsoft.com/en-us/ef/core/performance/advanced-performance-topics)
- [Simple Logging](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/simple-logging)
