---
title: "ORM и DbContext: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 01-orm-and-dbcontext
part: 1
tags: [ef-core, orm, dbcontext, dbset, sqlite]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# ORM и DbContext: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [C#](../../../csharp/overview.ru.md), [LINQ](../../../csharp/modules/07-linq/overview.ru.md), основы [SQL](../../../sql/overview.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Реляционная база хранит строки в таблицах, программа на C# — объекты со ссылками друг на друга. Переводить между ними вручную (писать `SELECT`, читать `DbDataReader`, раскладывать значения по свойствам, склеивать `INSERT`) долго и ошибочно. Это называют **несоответствием объектной и реляционной моделей** (object-relational impedance mismatch). ORM берёт перевод на себя.

Что даёт EF Core:

- **типизированные запросы:** LINQ проверяется компилятором, опечатка в имени столбца не доживёт до запуска;
- **единая модель:** классы описывают схему, а миграции ([модуль 06](../../overview.ru.md#часть-1-основы)) приводят базу в соответствие с ней;
- **отслеживание изменений:** вы меняете объекты, `SaveChanges` сам решает, какие `INSERT`, `UPDATE` и `DELETE` нужны;
- **переносимость:** код почти не меняется при переходе с SQLite на PostgreSQL или SQL Server.

Цена — нужно понимать, что именно генерируется. ORM не отменяет знания SQL: подробнее в [SQL](../../../sql/overview.ru.md).

## Первый DbContext

Нужны три вещи: класс сущности, класс контекста и настройки подключения.

```csharp
public class Customer
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public string? Email { get; set; }
}

public class ShopContext(DbContextOptions<ShopContext> options) : DbContext(options)
{
    // Each DbSet<T> is an entry point for queries and a table in the model.
    public DbSet<Customer> Customers => Set<Customer>();
}
```

- **Сущность (entity)** — обычный класс. Свойство `Id` EF считает первичным ключом по соглашению; `required` и `string?` определяют, будет ли столбец `NOT NULL`.
- **`DbContext`** — наследник, у которого есть `DbSet<T>` для каждой сущности.
- **`DbContextOptions<ShopContext>`** содержит провайдер и строку подключения. Его передают в конструктор, поэтому контекст не знает, с какой базой работает.

Настройки собирает `DbContextOptionsBuilder`, а провайдер подключается методом `UseSqlite` (пакет `Microsoft.EntityFrameworkCore.Sqlite`):

```csharp
public static ShopContext Create(SqliteConnection connection)
{
    DbContextOptions<ShopContext> options = new DbContextOptionsBuilder<ShopContext>()
        .UseSqlite(connection)
        .Options;
    return new ShopContext(options);
}
```

Код: [Ex01_FirstContext.cs](code/Examples/Ex01_FirstContext.cs).

## Создание базы и запись данных

`EnsureCreated()` создаёт схему, если базы ещё нет, — удобно для примеров и тестов. В реальных приложениях схему ведут миграциями, они появятся позже в треке.

```csharp
using (ShopContext context = Create(connection))
{
    context.Database.EnsureCreated();
    context.Customers.Add(new Customer { Name = "Ada", Email = "ada@example.com" });
    context.Customers.Add(new Customer { Name = "Linus" });
    context.SaveChanges();
}
```

- `Add` только помечает объект как «новый» в памяти контекста. В базу ничего не уходит.
- `SaveChanges()` отправляет накопленные изменения в одной транзакции и возвращает число затронутых строк.

Прочитаем данные новым контекстом, чтобы убедиться, что они в базе, а не в памяти:

```csharp
using ShopContext reader = Create(connection);
List<string> names = reader.Customers.OrderBy(c => c.Name).Select(c => c.Name).ToList();
```

Результат: `["Ada", "Linus"]`.

## Какой SQL уходит в базу

Метод `ToQueryString()` показывает SQL запроса, не выполняя его:

```csharp
string sql = context.Customers.Where(c => c.Name == name).ToQueryString();
```

Для `name = "Ada"` получается:

```text
.param set @name 'Ada'

SELECT "c"."Id", "c"."Email", "c"."Name"
FROM "Customers" AS "c"
WHERE "c"."Name" = @name
```

Значение стало **параметром** `@name`, а не частью текста: это защита от SQL-инъекций. Имя таблицы `Customers` совпадает с именем свойства `DbSet`.

А `GenerateCreateScript()` показывает схему, которую создаст `EnsureCreated`:

```text
CREATE TABLE "Customers" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_Customers" PRIMARY KEY AUTOINCREMENT,
    "Name" TEXT NOT NULL,
    "Email" TEXT NULL
);
```

Видно, как соглашения сработали: `Id` стал автоинкрементным ключом, `required` дал `NOT NULL`, а `string?` — `NULL`. Код: [Ex02_Options.cs](code/Examples/Ex02_Options.cs).

## Контекст живёт недолго

`DbContext` — лёгкий объект, его создают на одну единицу работы (запрос веб-приложения, операция) и сразу освобождают через `using`. Не храните контекст в поле долгоживущего объекта и не делайте один контекст на всё приложение: отслеживаемые объекты накапливаются, данные устаревают, а сам класс **не потокобезопасен**. Подробности — в [продвинутой теории](advanced.ru.md).

## Ошибки новичка

- ❌ Забыть `SaveChanges()` → ✅ `Add` и изменения свойств остаются в памяти, пока не вызван `SaveChanges`.
- ❌ Использовать `DataSource=:memory:` в строке подключения для SQLite → ✅ каждое соединение получает свою пустую базу; открывайте одно `SqliteConnection` и передавайте его в `UseSqlite`, как в примере. Иначе: `SQLite Error 1: 'no such table: Clients'`.
- ❌ Ожидать, что таблица называется как класс → ✅ имя берётся из свойства `DbSet`: `DbSet<Item> Clients` даст таблицу `Clients`.
- ❌ Один статический контекст на всё приложение → ✅ контекст на единицу работы.
- ❌ Применять `EnsureCreated` вместе с миграциями → ✅ выбрать одно из двух.

## Связанные материалы

- Обзор модуля: [ORM и DbContext](overview.ru.md)
- [C# · EF Core](../../../csharp/modules/15-ef-core/basics.ru.md) — то же в одном модуле
- [C# · LINQ](../../../csharp/modules/07-linq/overview.ru.md) — язык запросов
- [SQL: основы](../../../sql/overview.ru.md)

## Источники

- [Getting Started with EF Core](https://learn.microsoft.com/en-us/ef/core/get-started/overview/first-app)
- [DbContext Lifetime, Configuration, and Initialization](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/)
- [Logging, Events, and Diagnostics](https://learn.microsoft.com/en-us/ef/core/logging-events-diagnostics/)
