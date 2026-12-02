---
title: "Data access patterns: advanced"
lang: en
track: software-design
kind: module
doc: advanced
slug: 09-data-access-patterns
part: 2
tags: [repository,unit-of-work,data-mapper,active-record,service-layer,dto,specification,n-plus-one]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Data access patterns: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basic theory](basics.en.md).

## Repository and ORM

Modern ORMs (Entity Framework Core, SQLAlchemy) already contain Unit of Work and part of Repository: in EF Core `DbContext` tracks changes and saves them with `SaveChanges`, and `DbSet<T>` behaves like a collection; in SQLAlchemy `Session` plays a similar role. So the question is not "is a repository needed" but "what does it add".

| A repository over an ORM gives | Cost |
|---|---|
| testing without a database (a stub) | one more layer to maintain |
| hiding the data access technology | abstraction leaks (`IQueryable`) |
| a single place for complex queries | it can turn into a dump of methods |

A practical rule: for simple CRUD a repository over an ORM is often excessive; for complex aggregates and where tests without a database are needed it is justified. More in the [domain-driven design module](../../overview.en.md) (planned).

## Data Mapper against Active Record

| | Data Mapper | Active Record |
|---|---|---|
| Where storage logic lives | in a separate mapper | in the object itself (`save()`) |
| The domain knows the DB | no | yes |
| Complexity | higher | lower |
| Suits | a complex domain | simple CRUD |

Active Record is a reasonable choice while objects almost repeat the tables. When the domain model gets complex rules and structures that do not match the tables, Data Mapper wins.

## The N+1 problem

A list of N books was loaded, and then for every book the author was loaded by a separate query: 1 + N queries instead of two. For large N this becomes the main slowdown:
```csharp
public record Author(int Id, string Name);
public record Book(int Id, string Title, int AuthorId);

public class FakeDb                                          // counts how many "queries" are sent
{
    public int Queries { get; private set; }
    private readonly List<Book> _books = [new(1, "A", 1), new(2, "B", 2), new(3, "C", 1)];
    private readonly Dictionary<int, Author> _authors = new() { [1] = new(1, "Ann"), [2] = new(2, "Bob") };

    public List<Book> Books() { Queries++; return _books; }
    public Author AuthorById(int id) { Queries++; return _authors[id]; }
    public Dictionary<int, Author> AuthorsByIds(IEnumerable<int> ids) { Queries++; return ids.ToDictionary(i => i, i => _authors[i]); }
}

public static class Demo
{
    public static void Run()
    {
        var naive = new FakeDb();
        foreach (var b in naive.Books()) _ = naive.AuthorById(b.AuthorId).Name;      // 1 query + one per book
        Console.WriteLine($"naive:  {naive.Queries} queries");

        var batched = new FakeDb();
        var books = batched.Books();
        var authors = batched.AuthorsByIds(books.Select(b => b.AuthorId).Distinct());   // 1 + 1
        foreach (var b in books) _ = authors[b.AuthorId].Name;
        Console.WriteLine($"batch:  {batched.Queries} queries");
    }
}
```

```python
class FakeDb:                                    # counts how many "queries" are sent
    def __init__(self) -> None:
        self.queries = 0
        self._books = [(1, "A", 1), (2, "B", 2), (3, "C", 1)]
        self._authors = {1: "Ann", 2: "Bob"}

    def books(self):
        self.queries += 1
        return self._books

    def author_by_id(self, id):
        self.queries += 1
        return self._authors[id]

    def authors_by_ids(self, ids):
        self.queries += 1
        return {i: self._authors[i] for i in ids}


naive = FakeDb()
for _, _, author_id in naive.books():            # 1 query + one per book
    naive.author_by_id(author_id)
print(f"naive:  {naive.queries} queries")

batched = FakeDb()
books = batched.books()
authors = batched.authors_by_ids({a for _, _, a in books})   # 1 + 1
for _, _, author_id in books:
    authors[author_id]
print(f"batch:  {batched.queries} queries")
```

```text
naive:  4 queries
batch:  2 queries
```

Three books gave 4 queries against 2. The cure: load the related data in advance (in an ORM — eager loading, `Include` in EF Core, `selectinload` in SQLAlchemy) or fetch all the needed records with one query by a set of keys.

## Lazy queries and a closed connection

If a repository returns a **lazy** sequence, the query runs on enumeration — possibly after the connection or scope has been closed:
```csharp
public class Connection : IDisposable
{
    public bool Open { get; private set; } = true;
    public void Dispose() => Open = false;
}

public class Repository
{
    // BUG: returns a lazy sequence that reads from the connection only when enumerated
    public IEnumerable<string> Names(Connection c)
    {
        foreach (var n in new[] { "ann", "bob" })
        {
            if (!c.Open) throw new InvalidOperationException("connection is closed");
            yield return n;
        }
    }
}

public static class Demo
{
    public static void Run()
    {
        var repo = new Repository();
        IEnumerable<string> names;
        using (var c = new Connection())
            names = repo.Names(c);                           // looks fine: the "query" has not run yet

        try { Console.WriteLine(string.Join(",", names)); }  // enumerated after the connection was closed
        catch (InvalidOperationException e) { Console.WriteLine($"error: {e.Message}"); }

        using (var c = new Connection())
            names = repo.Names(c).ToList();                  // the fix: materialize inside the connection scope
        Console.WriteLine(string.Join(",", names));
    }
}
```

```python
class Connection:
    def __init__(self) -> None:
        self.open = True

    def __enter__(self): return self

    def __exit__(self, *exc) -> None:
        self.open = False


def names(c: Connection):                        # BUG: a generator reads from the connection only when iterated
    for n in ("ann", "bob"):
        if not c.open:
            raise RuntimeError("connection is closed")
        yield n


with Connection() as c:
    result = names(c)                            # looks fine: the "query" has not run yet

try:
    print(",".join(result))                      # iterated after the connection was closed
except RuntimeError as e:
    print(f"error: {e}")

with Connection() as c:
    result = list(names(c))                      # the fix: materialize inside the connection scope
print(",".join(result))
```

```text
error: connection is closed
ann,bob
```

The code looks right but the enumeration happens outside the connection. The rule: a repository returns **materialized** collections (`List`, `list`), not lazy ones. The same trap exists with `IQueryable` in .NET: the query is completed and executed by the caller, often at an unsuitable time.

## DTO and boundaries

- **A DTO is data only**, without behaviour; its format is adapted to the consumer (an API, a view).
- **Mapping** between an entity and a DTO is routine code; it is written explicitly or generated, but not left to an "auto-magic" that hides field leaks.
- **Do not mix a DTO and the domain model:** changes to the API contract must not change the domain, and vice versa.

## Specification and queries

An in-memory Specification is handy for domain rules ("can the customer get a discount"). For database queries it must be turned into a storage condition: in .NET into an expression tree (`Expression<Func<T,bool>>`) that the ORM translates into SQL; in Python into an ORM condition. A specification written with plain functions would run in memory after all rows were fetched — expensive.

## How to choose

| Situation | What to take |
|---|---|
| Simple CRUD, a small application | the ORM directly, without your own repository |
| A complex domain, tests without a database are needed | Repository + Data Mapper |
| Several operations must be atomic | Unit of Work (often already in the ORM) |
| A public API | DTOs at the boundary |
| Many combinable selection conditions | Specification |
| Scenarios with transactions | Service Layer |

## Best practices

- A repository returns domain objects and materialized collections.
- One transaction is one service-layer scenario.
- Do not expose entities in the API.
- Watch the number of queries in tests (a query counter, as in the N+1 example).
- Declare a repository for an aggregate, not for every table.

## Common mistakes

- ❌ A repository per table → ✅ a repository per aggregate.
- ❌ Returning `IQueryable` from a repository → ✅ a concrete result or a specification.
- ❌ Queries in a loop → ✅ batch loading.
- ❌ A DTO with logic → ✅ data only.

## Related materials

- Before: [basic theory](basics.en.md), [07 · Dependency injection](../07-dependency-injection/advanced.en.md), [08 · Code smells and refactoring](../08-code-smells-and-refactoring/advanced.en.md)
- Next: [expert theory](expert.en.md)
- In C#: [Application architecture](../../../csharp/modules/21-architecture/advanced.en.md)
- In databases: [PostgreSQL](../../../postgresql/overview.en.md)

## Sources

- [DbContext Class — EF Core](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.dbcontext)
- [Infrastructure persistence layer with EF Core — Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-implementation-entity-framework-core)
- [Eager Loading of Related Data — EF Core](https://learn.microsoft.com/en-us/ef/core/querying/related-data/eager)
- [Session Basics — SQLAlchemy](https://docs.sqlalchemy.org/en/20/orm/session_basics.html)
- [Active Record (Fowler)](https://martinfowler.com/eaaCatalog/activeRecord.html)
