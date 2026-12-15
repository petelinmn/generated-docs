---
title: "ORM и DbContext"
lang: ru
track: entity-framework-core
kind: module
doc: overview
slug: 01-orm-and-dbcontext
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, orm, dbcontext, dbset, dependency-injection, connection-pooling]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# ORM и DbContext

🌐 **Русский** · [English](overview.en.md)

## Коротко

ORM (object-relational mapper, объектно-реляционное отображение) связывает объекты программы и строки таблиц: вы работаете с классами C#, а библиотека сама строит SQL и собирает объекты из результата. В Entity Framework Core (EF Core) центр всего — класс `DbContext`: он хранит настройки подключения, знает модель данных, выполняет запросы, следит за изменениями объектов и записывает их в базу. Этот модуль — вход в трек: первый рабочий контекст, как посмотреть SQL, как правильно управлять временем жизни контекста.

## Ключевые идеи

- **ORM убирает рутину, но не SQL:** он переводит запросы LINQ в SQL и обратно собирает объекты, поэтому нужно понимать, какой SQL уходит в базу.
- **`DbContext` — сеанс работы с базой и единица работы (unit of work):** запросы, отслеживание изменений и `SaveChanges` живут в нём.
- **`DbSet<T>` — вход в запросы к одному типу сущности** и одновременно таблица в модели; имя таблицы по умолчанию берётся из имени свойства `DbSet`, а не класса.
- **Провайдер (provider) подключает конкретную СУБД:** `UseSqlite`, `UseNpgsql`, `UseSqlServer`; остальной код от СУБД почти не зависит.
- **Контекст недолговечен и не потокобезопасен:** один экземпляр на запрос или единицу работы, а в DI он по умолчанию scoped.
- **Модель строится один раз на тип контекста** и кэшируется: `OnModelCreating` вызывается не для каждого экземпляра.
- **SQL можно увидеть:** `ToQueryString()` для запроса, `LogTo` для всех команд, `GenerateCreateScript()` для схемы.

## Минимальный пример

```csharp
// An in-memory SQLite database lives only as long as its connection stays open.
using SqliteConnection connection = FirstContext.OpenInMemory();

using (ShopContext context = FirstContext.Create(connection))
{
    context.Database.EnsureCreated();
    context.Customers.Add(new Customer { Name = "Ada", Email = "ada@example.com" });
    context.Customers.Add(new Customer { Name = "Linus" });
    context.SaveChanges();
}

using ShopContext reader = FirstContext.Create(connection);
List<string> names = reader.Customers.OrderBy(c => c.Name).Select(c => c.Name).ToList();
```

Результат: `["Ada", "Linus"]`. Два вызова `Add` и один `SaveChanges` отправили в базу `INSERT` для каждого клиента, а второй контекст прочитал данные уже из базы, а не из памяти первого.

## Когда применять и когда нет

- ✅ Приложения с богатой доменной моделью: CRUD, граф объектов, транзакции.
- ✅ Когда схема меняется вместе с кодом (миграции) и нужна проверка типов при компиляции.
- ❌ Массовая загрузка миллионов строк, сложная аналитика: лучше нативные средства СУБД или [Dapper](../../../csharp/libraries/dapper/overview.ru.md).
- ❌ Когда нужна полная власть над SQL и планами: ORM только мешает.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | зачем нужен ORM; первый `DbContext`; `DbSet`; `EnsureCreated`; как посмотреть SQL |
| [2. Продвинутая теория](advanced.ru.md) | время жизни контекста в DI; `AddDbContext`, фабрика, пулинг; логирование; ORM и микро-ORM |
| [3. Экспертная теория](expert.ru.md) | что внутри `DbContext`; внутренний провайдер служб и кэш модели; пулинг; справочник; подвохи; вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/) | `code/Examples/` и `code/Solutions/` — SQLite в памяти |
| [6. Тесты](code/) | `code/Tests/` — `dotnet test` в папке `code/` |

## Связанные материалы

- Дальше: [02 · Основы моделирования](../02-modeling-basics/overview.ru.md)
- Пререквизиты: [C#](../../../csharp/overview.ru.md), [LINQ](../../../csharp/modules/07-linq/overview.ru.md), [SQL](../../../sql/overview.ru.md)
- Краткий обзор EF Core в одном модуле: [C# · EF Core](../../../csharp/modules/15-ef-core/overview.ru.md)
- Внедрение зависимостей: [C# · DI, конфигурация, логирование](../../../csharp/modules/13-di-config-logging/overview.ru.md), [ASP.NET Core · Конфигурация и DI](../../../aspnet-core/modules/07-configuration-and-di/overview.ru.md)
- Альтернатива без ORM: [Dapper](../../../csharp/libraries/dapper/overview.ru.md)
- Базы данных: [PostgreSQL](../../../postgresql/overview.ru.md), [Microsoft SQL Server](../../../mssql/overview.ru.md)
- То же в других треках: [Python · Работа с БД](../../../python/modules/20-databases/overview.ru.md) (SQLAlchemy), [Go · Базы данных](../../../golang/modules/13-databases/overview.ru.md)
