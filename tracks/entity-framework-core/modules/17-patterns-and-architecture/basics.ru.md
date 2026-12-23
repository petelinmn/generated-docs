---
title: "Шаблоны и архитектура: базовая теория"
lang: ru
track: entity-framework-core
kind: module
doc: basics
slug: 17-patterns-and-architecture
part: 3
tags: [ef-core, repository, unit-of-work, aggregate, ddd, backing-field]
versions: "EF Core 11.0, .NET 11 (код проверен запуском на EF Core 10.0 и .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Шаблоны и архитектура: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [04 · Сохранение данных](../04-saving-data/basics.ru.md), [10 · Транзакции](../10-transactions/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Когда приложение растёт, возникает вопрос, где должен жить код доступа к данным и кто отвечает за правила предметной области. Нужен ли «репозиторий» поверх `DbContext`? Куда поместить проверку «пустую корзину нельзя оформить»? Как EF Core работает с классами, у которых нет публичных сеттеров? Этот модуль даёт базовые ответы: `DbContext` уже реализует «единицу работы» ([модуль 04](../04-saving-data/basics.ru.md)), репозиторий оправдан на корень агрегата, а правила предметной области живут в самом агрегате. Общие паттерны вне EF Core описаны в треке [Паттерны доступа к данным](../../../software-design/modules/09-data-access-patterns/overview.ru.md).

Модуль отвечает на вопросы:

1. **Что такое единица работы и репозиторий** и что из них уже есть в EF Core.
2. **Когда репозиторий полезен**, а когда он лишний слой.
3. **Что такое агрегат** и как он защищает правила предметной области.
4. **Как EF Core сохраняет и читает класс с закрытым состоянием.**

После модуля можно спроектировать слой доступа к данным без лишних абстракций и сохранить в нём правила предметной области. Следующий шаг — [миграции в рабочей среде](../18-migrations-in-production/basics.ru.md).

## Подготовка

Нужен проект из [модуля 01](../01-orm-and-dbcontext/basics.ru.md#подготовка) с пакетом `Microsoft.EntityFrameworkCore.Sqlite`. Положите рядом с `Program.cs` файлы `Mem.cs`, `Domain.cs` и `Ex01_AggregateAndRepository.cs` из [code/Examples/](code/Examples/); тесты — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Сквозной пример модуля — корзина покупок (`Cart`) со строками (`CartLine`). Помощник `Mem<TContext>` создаёт базу SQLite в памяти и принимает настройку параметров (тот же, что в [модуле 16](../16-interceptors-and-auditing/basics.ru.md#подготовка)):

```csharp
// Helper: a context over a private in-memory SQLite database that lives as long as the helper.
// Module: entity-framework-core/17-patterns-and-architecture
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Examples;

public sealed class Mem<TContext> : IDisposable where TContext : DbContext
{
    readonly SqliteConnection _connection = new("DataSource=:memory:");
    readonly Func<DbContextOptions<TContext>, TContext> _factory;
    readonly Action<DbContextOptionsBuilder<TContext>>? _configure;

    public Mem(Func<DbContextOptions<TContext>, TContext> factory, Action<DbContextOptionsBuilder<TContext>>? configure = null)
    {
        _factory = factory;
        _configure = configure;
        _connection.Open();
        using TContext context = Create();
        context.Database.EnsureCreated();
    }

    public TContext Create(Action<string>? log = null)
    {
        var builder = new DbContextOptionsBuilder<TContext>().UseSqlite(_connection);
        if (log is not null)
        {
            builder.LogTo(log, [Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.CommandExecuted]);
        }

        _configure?.Invoke(builder);
        return _factory(builder.Options);
    }

    // The columns of a table, in order.
    public string[] Columns(string table)
    {
        using TContext context = Create();
        return context.Database.SqlQueryRaw<string>($"SELECT name AS \"Value\" FROM pragma_table_info('{table}') ORDER BY cid").ToArray();
    }

    public string[] Tables()
    {
        using TContext context = Create();
        return context.Database.SqlQueryRaw<string>("SELECT name AS \"Value\" FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite_%' ORDER BY name").ToArray();
    }

    public void Dispose() => _connection.Dispose();
}
```

В файле `Domain.cs` собрана вся модель модуля; для базового уровня важны `Cart`, `CartLine`, `CartContext`, репозиторий и счётчик фиксаций `CommitCounter`. Остальные классы (`DomainEventInterceptor`, `Spec<T>`) нужны продвинутому уровню.

```csharp
// Shared model: a Cart aggregate with a private collection, invariants and domain events.
// Module: entity-framework-core/17-patterns-and-architecture
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Examples;

public enum CartStatus
{
    Open = 0,
    CheckedOut = 1,
}

public sealed record CartCheckedOut(string Customer, decimal Total);

public interface IEventSource
{
    IReadOnlyList<object> Events { get; }

    void ClearEvents();
}

// The aggregate root: all changes go through its methods, so the invariants hold.
public class Cart : IEventSource
{
    readonly List<CartLine> _lines = [];
    readonly List<object> _events = [];

    Cart()
    {
    }

    public Cart(string customer)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(customer);
        Customer = customer;
    }

    public int Id { get; private set; }

    public string Customer { get; private set; } = "";

    public CartStatus Status { get; private set; }

    // AsReadOnly: a plain `_lines` could be cast back to List<CartLine> and modified from outside.
    public IReadOnlyList<CartLine> Lines => _lines.AsReadOnly();

    public IReadOnlyList<object> Events => _events;

    public decimal Total => _lines.Sum(l => l.Quantity * l.UnitPrice);

    public void AddItem(string sku, int quantity, decimal unitPrice)
    {
        if (Status != CartStatus.Open)
        {
            throw new InvalidOperationException("The cart is already checked out.");
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        CartLine? existing = _lines.SingleOrDefault(l => l.Sku == sku);
        if (existing is null)
        {
            _lines.Add(new CartLine(sku, quantity, unitPrice));
        }
        else
        {
            existing.Increase(quantity);
        }
    }

    public void CheckOut()
    {
        if (_lines.Count == 0)
        {
            throw new InvalidOperationException("An empty cart cannot be checked out.");
        }

        Status = CartStatus.CheckedOut;
        _events.Add(new CartCheckedOut(Customer, Total));
    }

    public void ClearEvents() => _events.Clear();
}

public class CartLine
{
    CartLine()
    {
    }

    internal CartLine(string sku, int quantity, decimal unitPrice)
    {
        Sku = sku;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public int Id { get; private set; }

    public int CartId { get; private set; }

    public string Sku { get; private set; } = "";

    public int Quantity { get; private set; }

    public decimal UnitPrice { get; private set; }

    internal void Increase(int by) => Quantity += by;
}

public class CartContext(DbContextOptions<CartContext> options) : DbContext(options)
{
    // Only the root has a DbSet: lines are reached through the aggregate.
    public DbSet<Cart> Carts => Set<Cart>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cart>(b =>
        {
            b.Ignore(c => c.Events);
            b.Ignore(c => c.Total);
            b.HasMany(c => c.Lines).WithOne().HasForeignKey(l => l.CartId);
            b.Navigation(c => c.Lines).HasField("_lines").UsePropertyAccessMode(PropertyAccessMode.Field);
        });
        modelBuilder.Entity<CartLine>().ToTable("CartLines");
    }
}

// A repository per aggregate root: it speaks the language of the domain, not of IQueryable.
public interface ICartRepository
{
    Cart? Find(int id);

    IReadOnlyList<Cart> OpenCartsOf(string customer);

    void Add(Cart cart);
}

public sealed class CartRepository(CartContext context) : ICartRepository
{
    public Cart? Find(int id) => context.Carts.Include(c => c.Lines).SingleOrDefault(c => c.Id == id);

    public IReadOnlyList<Cart> OpenCartsOf(string customer)
        => context.Carts.Include(c => c.Lines).Where(c => c.Customer == customer && c.Status == CartStatus.Open).ToList();

    public void Add(Cart cart) => context.Carts.Add(cart);
}

// Collects the events of saved aggregates and hands them over only after a successful commit.
public sealed class DomainEventInterceptor(List<object> sink) : SaveChangesInterceptor
{
    public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
        Dispatch(eventData.Context);
        return result;
    }

    public override ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        Dispatch(eventData.Context);
        return ValueTask.FromResult(result);
    }

    void Dispatch(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        foreach (var entry in context.ChangeTracker.Entries<IEventSource>().ToList())
        {
            sink.AddRange(entry.Entity.Events);
            entry.Entity.ClearEvents();
        }
    }
}

// A specification: a named, reusable query condition that can be tested by itself.
public sealed class Spec<T>(Expression<Func<T, bool>> criteria, params Expression<Func<T, object>>[] includes) where T : class
{
    public Expression<Func<T, bool>> Criteria => criteria;

    public IQueryable<T> Apply(IQueryable<T> source)
    {
        IQueryable<T> query = source.Where(criteria);
        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        return query;
    }

    // Rebind the second parameter to the first so the two bodies can be joined into one lambda.
    public Spec<T> And(Spec<T> other)
    {
        ParameterExpression parameter = criteria.Parameters[0];
        Expression right = new ParameterRebinder(other.Criteria.Parameters[0], parameter).Visit(other.Criteria.Body);
        return new Spec<T>(Expression.Lambda<Func<T, bool>>(Expression.AndAlso(criteria.Body, right), parameter));
    }

    sealed class ParameterRebinder(ParameterExpression from, ParameterExpression to) : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node) => node == from ? to : base.VisitParameter(node);
    }
}

// Counts committed transactions: one SaveChanges is one commit, however many aggregates it carries.
public sealed class CommitCounter : DbTransactionInterceptor
{
    public int Commits { get; private set; }

    public override void TransactionCommitted(System.Data.Common.DbTransaction transaction, TransactionEndEventData eventData)
        => Commits++;
}
```

## Единица работы и репозиторий

Аналогия: склад и кладовщик. **Единица работы** (unit of work) — это «накладная», по которой за один раз проводятся все изменения: пока она открыта, изменения копятся, а при закрытии либо проводятся все, либо ни одно. **Репозиторий** (repository) — «кладовщик», который знает, как найти и сложить товар, и скрывает устройство склада от остальных.

```mermaid
flowchart LR
    S["Сервис"] --> R1["CartRepository"]
    S --> R2["Другой репозиторий"]
    R1 --> C["DbContext<br/>(единица работы)"]
    R2 --> C
    C -- "SaveChanges:<br/>одна транзакция" --> DB[("База")]
```

`DbContext` уже реализует единицу работы: изменения копятся в трекере ([модуль 08](../08-change-tracking/basics.ru.md)), а `SaveChanges` отправляет их одной транзакцией ([модуль 10](../10-transactions/basics.ru.md)). `DbSet<T>` уже похож на репозиторий: это вход в запросы к типу плюс `Add` и `Remove`. Поэтому универсальный `IRepository<T>` с методами `GetAll`, `Add`, `Save` почти ничего не добавляет, но прячет `Include`, проекции и массовые операции, то есть самое ценное из EF Core.

Файл `Ex01_AggregateAndRepository.cs`:

```csharp
// Example: an aggregate with invariants, mapped through a backing field; repository + Unit of Work on one DbContext.
// Module: entity-framework-core/17-patterns-and-architecture (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Ex01"
using Microsoft.EntityFrameworkCore;

namespace Examples;

public static class AggregateExamples
{
    public static Mem<CartContext> Db(params Microsoft.EntityFrameworkCore.Diagnostics.IInterceptor[] interceptors)
        => new(o => new CartContext(o), b => b.AddInterceptors(interceptors));

    // The invariants live in the aggregate: repeated AddItem merges lines, bad input is refused.
    public static (int lines, int quantity, decimal total) Merge()
    {
        var cart = new Cart("Ada");
        cart.AddItem("book", 1, 45m);
        cart.AddItem("book", 2, 45m);
        cart.AddItem("pen", 3, 2m);
        return (cart.Lines.Count, cart.Lines.Single(l => l.Sku == "book").Quantity, cart.Total);
    }

    public static string[] Refusals()
    {
        var cart = new Cart("Ada");
        List<string> errors = [];
        try { cart.AddItem("book", 0, 45m); } catch (ArgumentOutOfRangeException) { errors.Add("zero quantity"); }
        try { cart.CheckOut(); } catch (InvalidOperationException e) { errors.Add(e.Message); }
        cart.AddItem("book", 1, 45m);
        cart.CheckOut();
        try { cart.AddItem("pen", 1, 2m); } catch (InvalidOperationException e) { errors.Add(e.Message); }
        return errors.ToArray();
    }

    // EF fills the private collection through the backing field; the public view is read-only.
    public static (int lines, bool isReadOnlyView, CartStatus status) RoundTrip()
    {
        using var db = Db();
        using (CartContext context = db.Create())
        {
            var cart = new Cart("Ada");
            cart.AddItem("book", 2, 45m);
            cart.AddItem("pen", 1, 2m);
            cart.CheckOut();
            context.Carts.Add(cart);
            context.SaveChanges();
        }

        using CartContext reader = db.Create();
        Cart loaded = new CartRepository(reader).Find(1)!;
        return (loaded.Lines.Count, loaded.Lines is not List<CartLine>, loaded.Status);
    }

    // The context is the Unit of Work: two repositories over it are saved by one SaveChanges, in one transaction.
    public static (int commits, int carts) UnitOfWork()
    {
        var counter = new CommitCounter();
        using var db = Db(counter);
        using CartContext context = db.Create();
        var carts = new CartRepository(context);
        var a = new Cart("Ada");
        a.AddItem("book", 1, 45m);
        var b = new Cart("Linus");
        b.AddItem("pen", 2, 2m);
        carts.Add(a);
        carts.Add(b);
        int before = counter.Commits;
        context.SaveChanges();
        int commits = counter.Commits - before;
        return (commits, context.Carts.Count());
    }

    // Domain events reach the handler only after the commit.
    public static (int beforeSave, int afterSave, string payload) Events()
    {
        List<object> published = [];
        using var db = Db(new DomainEventInterceptor(published));
        using CartContext context = db.Create();
        var cart = new Cart("Ada");
        cart.AddItem("book", 2, 45m);
        cart.CheckOut();
        context.Carts.Add(cart);
        int before = published.Count;
        context.SaveChanges();
        var e = (CartCheckedOut)published.Single();
        return (before, published.Count, $"{e.Customer} {e.Total}");
    }

    // A specification is a value: two of them combine into one SQL condition.
    public static (string[] names, string sql) Specifications()
    {
        using var db = Db();
        using CartContext context = db.Create();
        foreach (var (customer, checkedOut) in new[] { ("Ada", false), ("Ada", true), ("Linus", false) })
        {
            var cart = new Cart(customer);
            cart.AddItem("x", 1, 1m);
            if (checkedOut)
            {
                cart.CheckOut();
            }

            context.Carts.Add(cart);
        }

        context.SaveChanges();
        var open = new Spec<Cart>(c => c.Status == CartStatus.Open);
        var ofAda = new Spec<Cart>(c => c.Customer == "Ada");
        IQueryable<Cart> query = open.And(ofAda).Apply(context.Carts);
        return (query.Select(c => c.Customer + c.Id).ToArray(), query.ToQueryString().Split('\n').Last(l => l.Contains("WHERE")).Trim());
    }
}
```

Метод `UnitOfWork` создаёт две корзины, кладёт их через репозиторий в контекст и один раз вызывает `SaveChanges`. Счётчик `CommitCounter` (перехватчик из [модуля 16](../16-interceptors-and-auditing/basics.ru.md) для транзакций) считает фиксации:

```csharp
using Examples;

Console.WriteLine(AggregateExamples.UnitOfWork());
```

```text
(1, 2)
```

Одна фиксация (`1`) на две корзины (`2` в таблице): все изменения контекста ушли одной транзакцией, сколько бы объектов и репозиториев в них ни участвовало.

## Репозиторий на агрегат

Оправданный репозиторий — не «на таблицу», а на корень агрегата. Он говорит на языке предметной области и скрывает детали запроса:

```csharp
public interface ICartRepository
{
    Cart? Find(int id);
    IReadOnlyList<Cart> OpenCartsOf(string customer);
    void Add(Cart cart);
}
```

Что даёт такой интерфейс: запрос с `Include` написан один раз; вызывающий код не знает про EF Core; в тестах репозиторий можно подменить. Фильтр выполняется в базе:

```csharp
using var db = AggregateExamples.Db();
// ... three carts saved: Ada, Ada, Linus ...
using var context = db.Create();
var mine = new CartRepository(context).OpenCartsOf("Ada");
Console.WriteLine($"found {mine.Count}, tracked carts {context.ChangeTracker.Entries<Cart>().Count()}");
```

```text
found 2, tracked carts 2
```

Запрос «корзины Ada» загрузил только две корзины Ada, а не все три. Вариант с `GetAll().Where(...)` (универсальный репозиторий, возвращающий всю таблицу) нашёл бы те же две, но в трекере оказалось бы `3` корзины: фильтр уехал в память ([модуль 13](../13-performance/basics.ru.md)). Репозиторий не «защищает от EF Core», а упаковывает типичные запросы агрегата.

## Агрегат с инвариантами

**Агрегат** (aggregate) — группа связанных объектов, которая меняется как единое целое через один объект, **корень агрегата**. Корень сам хранит правила (**инварианты**): условия, которые должны выполняться всегда. Здесь корень — `Cart`, а строки `CartLine` меняются только через него: `AddItem`, `CheckOut`.

```csharp
var (lines, quantity, total) = AggregateExamples.Merge();
Console.WriteLine($"({lines}, {quantity}, {total})");
Console.WriteLine(string.Join(" | ", AggregateExamples.Refusals()));
```

```text
(2, 3, 141)
zero quantity | An empty cart cannot be checked out. | The cart is already checked out.
```

Разбор:

- `(2, 3, 141)`: повторный `AddItem("book", ...)` объединил строки: в корзине 2 строки (`book` и `pen`), `book` — 3 штуки (1 + 2), сумма `3·45 + 3·2 = 141`.
- Вторая строка — три отказа: нулевое количество; оформление пустой корзины; добавление в уже оформленную корзину. Все правила проверяет сам корень, и обойти их нельзя, потому что у `Cart` нет публичных сеттеров: изменить состояние можно только методами.

Если правила разбросаны по сервисам, их легко нарушить из нового места. Агрегат делает правило частью типа.

## Как EF Core работает с закрытым состоянием

Агрегат с закрытыми сеттерами и приватной коллекцией EF Core сохраняет и читает без дополнительного кода, нужна только настройка соответствия:

- **Закрытые сеттеры** (`private set`) EF Core использует при чтении из базы.
- **Закрытый конструктор без параметров** нужен EF Core для создания объекта; публичный конструктор с параметрами остаётся для кода приложения.
- **Коллекция за полем.** Публичное свойство отдаёт `IReadOnlyList`, а EF Core заполняет закрытое поле `_lines`: `HasField("_lines").UsePropertyAccessMode(PropertyAccessMode.Field)` (см. `OnModelCreating` в `CartContext`). Если отдать `List` напрямую, снаружи можно обойти все проверки, добавив строку мимо `AddItem`.
- **Только корень в `DbSet`.** Строки достаются через агрегат, поэтому в контексте нет `DbSet<CartLine>`; таблица `CartLines` задана через `ToTable`.
- **Вычисляемые и служебные свойства** (`Total`, `Events`) исключены из модели через `Ignore`.

```csharp
Console.WriteLine(AggregateExamples.RoundTrip());
```

```text
(2, True, CheckedOut)
```

Корзина записана в одном контексте и прочитана в другом: вернулись `2` строки и статус `CheckedOut`. Второе значение `True` показывает, что публичный список строк нельзя привести к `List<CartLine>` и изменить снаружи.

## Когда использовать

| Сценарий | Что взять |
|---|---|
| Небольшое приложение, запросы простые | `DbContext` напрямую в сервисах |
| Сложные правила предметной области | агрегаты с инвариантами |
| Один и тот же сложный запрос нужен в нескольких местах | репозиторий на корень агрегата (или метод расширения) |
| Нужна подмена доступа к данным в юнит-тестах бизнес-логики | интерфейс репозитория (запросы проверяйте на базе, [модуль 14](../14-testing/basics.ru.md)) |
| Чтение для экранов, отчёты | проекции и отдельные запросы на чтение (CQRS, [продвинутая теория](advanced.ru.md)) |
| «Репозиторий на каждую таблицу» с `GetAll`/`Save` | не нужен: это `DbSet` под другим именем |

| Критерий | `DbContext` напрямую | Универсальный репозиторий | Репозиторий на агрегат |
|---|---|---|---|
| Объём кода | минимальный | лишний слой | интерфейс на корень |
| Скрывает ли EF Core | нет | частично, теряет возможности | да, на языке предметной области |
| Сложные запросы | в сервисе | неудобно | внутри репозитория |
| Подмена в тестах | через базу | через интерфейс | через интерфейс |
| Когда оправдан | простые случаи | почти никогда | DDD, сложная логика |

Подробнее о паттернах — в треках [Паттерны доступа к данным](../../../software-design/modules/09-data-access-patterns/overview.ru.md) и [Предметно-ориентированное проектирование](../../../software-design/modules/11-domain-driven-design/overview.ru.md).

## Попробуйте сами

<details>
<summary>1. Сколько фиксаций даст <code>UnitOfWork</code>, если вызвать <code>SaveChanges()</code> после каждого <code>carts.Add(...)</code>?</summary>

`2`: каждое сохранение — отдельная транзакция. Именно поэтому `SaveChanges` вызывают один раз в конце операции, а не после каждого `Add`.

</details>

<details>
<summary>2. Что произойдёт, если сделать <code>Lines</code> публичным <code>List&lt;CartLine&gt;</code>?</summary>

Любой код сможет добавить строку напрямую, минуя `AddItem` и проверки (положительное количество, статус корзины). EF Core работать будет, но инварианты перестанут быть гарантией. Поэтому наружу отдают только чтение (`AsReadOnly()`).

</details>

<details>
<summary>3. Зачем <code>Cart</code> закрытый конструктор без параметров, если есть публичный с <code>customer</code>?</summary>

EF Core создаёт объекты при чтении из базы и не может подобрать значения для параметров публичного конструктора. Закрытый конструктор без параметров виден EF Core, но недоступен прикладному коду, поэтому корзину без клиента создать нельзя.

</details>

## Типичные ошибки новичков

- ❌ Универсальный `IRepository<T>` с `GetAll` поверх `DbContext` → ✅ репозиторий на корень агрегата или `DbContext` напрямую.
- ❌ `SaveChanges()` в каждом методе репозитория → ✅ вызывает код, который владеет операцией (единица работы).
- ❌ Публичные сеттеры у сущностей с правилами → ✅ закрытые сеттеры и методы с проверками.
- ❌ Публичная изменяемая коллекция в агрегате → ✅ `IReadOnlyList` + поле.
- ❌ Отдельный `DbSet` для каждой дочерней сущности агрегата → ✅ только корень.
- ❌ Скрывать за репозиторием `IQueryable` → ✅ методы с понятными названиями, возвращающие готовые результаты.

## Итоги

- `DbContext` — это единица работы, `DbSet<T>` — репозиторий; лишние обёртки часто только прячут возможности EF Core.
- Репозиторий оправдан на корень агрегата и говорит на языке предметной области.
- Агрегат хранит инварианты: изменения только через методы корня, без публичных сеттеров и изменяемых коллекций.
- EF Core работает с закрытыми сеттерами, закрытым конструктором и полем коллекции после настройки `HasField`.
- Одно сохранение — одна транзакция; границу операции задаёт код, который вызывает `SaveChanges`.

**Дальше:** схема базы меняется вместе с моделью. Как безопасно выкатывать такие изменения в рабочую среду — в [миграциях в рабочей среде](../18-migrations-in-production/basics.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- Следующий уровень: [продвинутая теория](advanced.ru.md) — спецификации, события предметной области, CQRS, Dapper рядом с EF Core
- До этого: [16 · Перехватчики и аудит](../16-interceptors-and-auditing/basics.ru.md)
- Следующий модуль: [18 · Миграции в рабочей среде](../18-migrations-in-production/basics.ru.md)
- [C# · EF Core, базовая теория](../../../csharp/modules/15-ef-core/basics.ru.md)
- [Паттерны доступа к данным](../../../software-design/modules/09-data-access-patterns/overview.ru.md)
- [Предметно-ориентированное проектирование](../../../software-design/modules/11-domain-driven-design/overview.ru.md)

## Источники

- [Implementing the infrastructure persistence layer with Entity Framework Core](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-implementation-entity-framework-core)
- [Backing fields](https://learn.microsoft.com/en-us/ef/core/modeling/backing-field)
