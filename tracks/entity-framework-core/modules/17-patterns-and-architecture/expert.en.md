---
title: "Patterns and architecture: expert"
lang: en
track: entity-framework-core
kind: module
doc: expert
slug: 17-patterns-and-architecture
part: 3
tags: [ef-core, repository, unit-of-work, ddd, aggregate, cqrs, dapper, specification, domain-events, code-review]
versions: "EF Core 11.0, Dapper 2.1, .NET 11"
status: draft
updated: 2026-12-15
---

# Patterns and architecture: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Code: [Ex03_CodeReview.cs](code/Examples/Ex03_CodeReview.cs).

## Under the hood

**How EF Core finds the field behind a property.** If there is no setter or it is private, and a field name fits the convention, EF Core reads and writes the field directly. Verified on five name variants for a property `Foo`: `foo`, `_foo`, `_Foo`, `m_foo`, `m_Foo` fit; a field `Foo2` is not found. If both `_foo` and `m_foo` fit, the model is not built: `Property 'G.Foo' matches both '_foo' and 'm_foo' by convention. Explicitly specify the backing field ... with 'HasField'`. An explicit `HasField` removes the ambiguity.

**The access mode.** `UsePropertyAccessMode(PropertyAccessMode.Field)` makes EF Core bypass the property and work with the field: logic in the setter is not run when loading from the database.

**The aggregate boundary and the transaction boundary.** The transaction belongs to `SaveChanges`, not to the aggregate: one call with two carts gives one commit (verified). The DDD rule "one transaction — one aggregate" is an agreement; EF Core does not enforce it. Keep links between aggregates by identifier, not by object reference.

**What happens to events on failure.** The interceptor works in `SavedChanges`: by then the transaction is already committed. If an event handler fails, the data stays written. For guaranteed delivery outside, write the event to a table in the same transaction (the outbox pattern) and send it from a separate process.

## Reference

| Pattern | What it gives | Cost |
|---|---|---|
| A direct `DbContext` in a service | less code, all EF Core features available | the service knows about EF Core |
| A repository per aggregate | the domain language, one `Include` per query, replaceable in tests | an extra layer |
| A generic `IRepository<T>` | uniformity | duplicates `DbSet`, hides projections and `ExecuteUpdate` |
| A specification | reusable conditions | harder to read a trace |
| An `AsNoTracking` projection | fast reads without the tracker | not an aggregate: cannot change through it |
| Dapper | full control over SQL | manual type matching |
| Domain events through an interceptor | the aggregate does not depend on infrastructure | events are lost without an outbox if the handler fails |

## Gotchas

### Gotcha 1. A generic repository returns `List`

`GetAll().Where(...)` loads the whole table and tracks every row. Verified: the filter "Ada's carts" in memory — `3` tracked entities, the filter in the database — `1`.

### Gotcha 2. `IReadOnlyList` can be cast back

A property `Lines => _lines` typed as `IReadOnlyList<CartLine>` actually hands out the `List`: the check `Lines is List<CartLine>` gives `True`, and the caller can cast and change the list. `_lines.AsReadOnly()` returns a wrapper (`is List` — `False`).

### Gotcha 3. The wrong type in Dapper

A record constructor with `int` instead of `long` fails during materialization (SQLite returns `Int64`). Check column types or select through `CAST`.

### Gotcha 4. Raw SQL outside the EF Core transaction

A Dapper command on the same connection but without `transaction:` does not take part in the EF Core transaction. With a shared transaction the rollback removes both writes (`(2, 1)`).

### Gotcha 5. Specifications and `Expression.Invoke`

Gluing conditions through `Invoke` does not guarantee translation to SQL. The reliable way is to replace the parameter of the second expression (an `ExpressionVisitor`).

### Gotcha 6. Events before the commit

Publishing an event before `SaveChanges` reports something that may not have happened: the receiver sees a checkout of the cart that was rolled back.

## Code review walkthroughs

Three walkthroughs: bad code, the reviewer's remarks and the fixed version. All numbers come from running ([Ex03_CodeReview.cs](code/Examples/Ex03_CodeReview.cs)).

### Walkthrough 1. A generic repository

Bad:

```csharp
public sealed class GenericRepository<T>(DbContext context) where T : class
{
    public List<T> GetAll() => context.Set<T>().ToList();
    public void Save() => context.SaveChanges();
}
// caller: repo.GetAll().Where(c => c.Customer == "Ada")
```

Reviewer's remarks:

- `GetAll` reads the whole table and puts every row into the tracker, filtering runs in memory;
- the layer repeats `DbSet` and does not allow `Include`, a projection or `AsNoTracking`;
- `Save` in the repository breaks the unit of work: whoever owns the operation should save.

Fixed:

```csharp
public IReadOnlyList<Cart> OpenCartsOf(string customer)
    => context.Carts.Include(c => c.Lines).Where(c => c.Customer == customer && c.Status == CartStatus.Open).ToList();
```

Result: tracked carts `3` → `1`.

### Walkthrough 2. An anemic model

Bad:

```csharp
public class AnemicCart { public string Status { get; set; } = "Open"; public List<AnemicLine> Lines { get; set; } = []; }
// caller: cart.Lines.Add(new AnemicLine { Quantity = -5 }); cart.Status = "CheckedOut";
```

Remarks: the rules ("the quantity is positive", "an empty cart cannot be checked out", "a checked-out cart does not change") are fixed nowhere, every caller has to remember them; the status is a string; the list is open for writing.

Fixed: private setters, a private field, the methods `AddItem` and `CheckOut` (see [Domain.cs](code/Examples/Domain.cs)). Result: the anemic version accepts `Quantity = -5` and the status `CheckedOut` (`True`), the aggregate refuses a negative quantity (`True`).

### Walkthrough 3. A list screen through aggregates

Bad:

```csharp
var rows = context.Carts.Include(c => c.Lines).ToList()
    .Select(c => (c.Id, c.Customer, c.Lines.Count)).ToList();
```

Remarks: the screen needs three values, but all columns of carts and lines are loaded (`8` columns instead of `3`), and all objects end up in the tracker (`9` entities for three carts); as data grows the cost grows linearly with the rows.

Fixed: `Select(c => new CartSummary(c.Id, c.Customer, c.Lines.Count))` with `AsNoTracking`. Result: `3` columns, `0` entities in the tracker.

## Code review checklist

- [ ] A repository is built per aggregate root and returns domain types, not `IQueryable`.
- [ ] There is no generic `IRepository<T>` over `DbSet<T>` without a reason.
- [ ] The aggregate invariants are protected: private setters, a private collection (`AsReadOnly`), changes through methods.
- [ ] The caller owns the transaction (`SaveChanges` in one place), not every repository.
- [ ] Lists and reports use a projection with `AsNoTracking` or Dapper, not loaded aggregates.
- [ ] Events are published after the commit; critical ones use an outbox.
- [ ] Raw SQL (Dapper) uses the EF Core transaction when it writes together with it.

## Trade-offs and alternatives

| Approach | Pro | Con |
|---|---|---|
| A repository per aggregate | a clean domain | a layer to maintain |
| A direct `DbContext` | simple and powerful | services depend on EF Core |
| Full CQRS with separate models | independent optimization | two models and synchronization |
| Simple CQRS (projections) | little code | one database and one schema |
| In-process domain events | simple | lost if the handler fails |
| Outbox | reliable delivery | an extra table and process |

## Interview questions

**1. Is a repository needed on top of EF Core?**

<details><summary>Answer</summary>

`DbContext` is a Unit of Work, `DbSet` is a repository. A generic `IRepository<T>` adds almost nothing; a repository per aggregate with domain methods and a hidden `Include` is justified.

</details>

**2. (Trick) Why is `GetAll().Where(...)` in a repository bad?**

<details><summary>Answer</summary>

The method returns `List`: the whole table is loaded and tracked, the filter runs in memory (`3` versus `1` entity).

</details>

**3. How many transactions does a `SaveChanges` with two aggregates use?**

<details><summary>Answer</summary>

One: `SaveChanges` commits all changes in a single transaction (verified: one commit).

</details>

**4. What are an aggregate and an aggregate root?**

<details><summary>Answer</summary>

A group of objects that changes as a whole; the root is the only entry point and holds the invariants. Only the root goes into a `DbSet`.

</details>

**5. How do you map a private collection?**

<details><summary>Answer</summary>

`Navigation(c => c.Lines).HasField("_lines")` and `UsePropertyAccessMode(Field)`; the public property returns `AsReadOnly()`.

</details>

**6. (Trick) Does `IReadOnlyList` protect a collection from modification?**

<details><summary>Answer</summary>

No, if a `List` stands behind it: it can be cast back. `AsReadOnly()` returns a wrapper.

</details>

**7. Which field names does EF Core find by convention?**

<details><summary>Answer</summary>

For a property `Foo`: `foo`, `_foo`, `_Foo`, `m_foo`, `m_Foo`. If two fit at once — an exception, `HasField` is needed.

</details>

**8. What is a specification and why?**

<details><summary>Answer</summary>

A named query condition as an object: reusable, combinable (`And`) and testable on its own. It is stored as an `Expression` to be translated to SQL.

</details>

**9. When should domain events be published?**

<details><summary>Answer</summary>

After a successful commit (`SavedChanges`): before it the receiver would learn about something that may roll back (`0` events before `SaveChanges`, `1` after). For guaranteed delivery — an outbox.

</details>

**10. How do you organize reads for a list screen?**

<details><summary>Answer</summary>

A `Select` projection with `AsNoTracking` into a DTO, or Dapper: fewer columns (`3` instead of `8`), `0` entities in the tracker.

</details>

**11. (Trick) Is a Dapper write rolled back together with an EF Core write?**

<details><summary>Answer</summary>

Only if the EF Core transaction is passed (`tx.GetDbTransaction()`): then the rollback removes both (`(2, 1)`).

</details>

**12. How does simple CQRS differ from full CQRS?**

<details><summary>Answer</summary>

One database and one schema, but different paths: writes through the aggregate, reads through projections. Full CQRS introduces separate models and stores for reads.

</details>

## Cheat sheet

```text
DbContext = Unit of Work, DbSet = Repository
A repository per aggregate root, not per table
HasField("_lines") + AsReadOnly()   a private collection
SavedChanges                         domain events after the commit
AsNoTracking + Select                reads for a screen
Dapper + GetDbTransaction()          raw SQL in the EF Core transaction
```

## Related materials

- [Advanced level](advanced.en.md), [Interceptors and auditing](../16-interceptors-and-auditing/expert.en.md), [Transactions](../10-transactions/expert.en.md).
- [Data access patterns](../../../software-design/modules/09-data-access-patterns/overview.en.md), [Domain-driven design](../../../software-design/modules/11-domain-driven-design/overview.en.md).

## Sources

- [Backing fields](https://learn.microsoft.com/en-us/ef/core/modeling/backing-field)
- [Implementing the infrastructure persistence layer with Entity Framework Core](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-implementation-entity-framework-core)
- [Domain events: design and implementation](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/domain-events-design-implementation)
