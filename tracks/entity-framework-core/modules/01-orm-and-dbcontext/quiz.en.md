---
title: "Quiz: ORM and DbContext"
lang: en
track: entity-framework-core
kind: module
doc: quiz
slug: 01-orm-and-dbcontext
part: 1
tags: [ef-core, orm, dbcontext]
status: draft
updated: 2026-12-15
---

# Quiz: ORM and DbContext

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. The mark shows which level a question comes from: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does `Add` do without `SaveChanges`?

```csharp
context.Customers.Add(new Customer { Name = "Ada" });
```

- A) sends an `INSERT` to the database immediately
- B) marks the object as new in the memory of the context, the database does not change
- C) does nothing until the object gets an `Id`
- D) throws an exception

<details><summary>Answer</summary>

**B.** `Add` changes only the tracking state. The `INSERT` is sent at `SaveChanges()`. A is wrong: EF Core accumulates changes and sends them as a batch. C is wrong: the database generates the key itself. D is wrong: an exception is possible only at `SaveChanges`.
→ [Basics](basics.en.md#creating-the-database-and-writing-data)

</details>

## 2. 🟢 Where does the table name come from?

```csharp
public class Ctx(DbContextOptions<Ctx> o) : DbContext(o)
{
    public DbSet<Item> Clients => Set<Item>();
}
```

- A) `Item`
- B) `Items`
- C) `Clients`
- D) `Ctx`

<details><summary>Answer</summary>

**C.** For a type with a `DbSet` the convention takes the table name from the property. Without a `DbSet` it would be the class name (`Item`). Checked by running: the error in it reads `no such table: Clients`.
→ [Basics](basics.en.md#beginner-mistakes)

</details>

## 3. 🟢 What does `ToQueryString()` do?

- A) runs the query and returns the number of rows
- B) returns the SQL of the query without running it
- C) saves the query in a cache
- D) turns logging on

<details><summary>Answer</summary>

**B.** The method is called on an `IQueryable` and returns the SQL text (and parameters) without touching the database. For a journal of executed commands you need `LogTo`.
→ [Basics](basics.en.md#which-sql-goes-to-the-database)

</details>

## 4. 🟢 Select all correct statements about `DbContext`

- [ ] A) it is created per unit of work and released
- [ ] B) it is thread-safe
- [ ] C) it tracks loaded entities
- [ ] D) `SaveChanges` writes the changes in one transaction

<details><summary>Answer</summary>

**A, C, D.** B is wrong: a context is not thread-safe, parallel calls on one instance cause `InvalidOperationException`.
→ [Basics](basics.en.md#a-context-is-short-lived)

</details>

## 5. 🟡 What is the context lifetime in `AddDbContext`?

- A) singleton
- B) transient
- C) scoped
- D) it is set only in `OnConfiguring`

<details><summary>Answer</summary>

**C.** One instance per scope (per HTTP request). For singleton services use `AddDbContextFactory`.
→ [Advanced](advanced.en.md#context-lifetime)

</details>

## 6. 🟡 What does the code print?

```csharp
services.AddDbContextPool<ShopContext>(o => o.UseSqlite(connection));
// ...
ShopContext first;
using (IServiceScope scope = provider.CreateScope())
{
    first = scope.ServiceProvider.GetRequiredService<ShopContext>();
    first.Database.EnsureCreated();
    first.Customers.Add(new Customer { Name = "Ada" });
    first.SaveChanges();
    _ = first.Customers.ToList();
}

using IServiceScope next = provider.CreateScope();
var second = next.ServiceProvider.GetRequiredService<ShopContext>();
Console.WriteLine((ReferenceEquals(first, second), second.ChangeTracker.Entries().Count()));
```

<details><summary>Answer</summary>

```text
(True, 0)
```

The pool returned the same object but reset the state: the tracker is empty.
→ [Advanced](advanced.en.md#context-pooling)

</details>

## 7. 🟡 When is `IDbContextFactory<T>` needed?

- A) in an ordinary ASP.NET Core controller
- B) in a singleton service or a background task
- C) for migrations
- D) only in tests

<details><summary>Answer</summary>

**B.** A scoped context cannot be obtained there. The factory creates a new context for each unit of work. A is wrong: in a controller plain `AddDbContext` is enough.
→ [Advanced](advanced.en.md#context-factory)

</details>

## 8. 🟡 Select all correct statements about pooling

- [ ] A) the default pool size is 1024
- [ ] B) the tracker is reset when returning to the pool
- [ ] C) the fields of your context class are reset too
- [ ] D) scoped services can be injected into the constructor

<details><summary>Answer</summary>

**A, B.** C is wrong: the EF Core state is reset, but your fields stay. D is wrong: the pool lives as a singleton.
→ [Advanced](advanced.en.md#context-pooling)

</details>

## 9. 🔴 Find the bug

```csharp
var options = new DbContextOptionsBuilder<Ctx>().UseSqlite("DataSource=:memory:").Options;
using var context = new Ctx(options);
context.Database.EnsureCreated();
context.Clients.Add(new Item { Name = "a" });
context.SaveChanges();
```

<details><summary>Answer</summary>

`DbUpdateException` with the inner error `SQLite Error 1: 'no such table: Clients'`. `EnsureCreated` opened a connection, created the table and closed it; in `:memory:` the database vanished with the connection. The fix: open one `SqliteConnection` and pass it to `UseSqlite(connection)`.
→ [Expert](expert.en.md#gotcha-1-the-memory-database-in-a-connection-string-disappears)

</details>

## 10. 🔴 Open question

Why is `OnModelCreating` called once even if many contexts are created, and what is dangerous about it?

<details><summary>Key points of a good answer</summary>

- The model (`IModel`) is cached per context type and options configuration: building it is expensive.
- Three instances in a row called `OnModelCreating` once (checked by running).
- It is dangerous to put code that depends on instance state into the method: it runs once, and other instances get the same model.
- If the model must depend on a value (a tenant schema), you need your own `IModelCacheKeyFactory`.

→ [Expert](expert.en.md#under-the-hood)

</details>
