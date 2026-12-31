---
title: "Change tracking"
lang: en
track: entity-framework-core
kind: module
doc: overview
slug: 08-change-tracking
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, change-tracking, detectchanges, asnotracking, identity-resolution]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Change tracking

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The change tracker (`ChangeTracker`) keeps all loaded and added entities, their states and snapshots of original values. `SaveChanges` decides what to write from it. The tracker gives identity (one row — one object per context) but costs memory and time: it is turned off for reading.

## Key ideas

- **States:** `Detached`, `Unchanged`, `Added`, `Modified`, `Deleted`.
- **Identity:** one row in one context is one object.
- **Snapshot:** `DetectChanges` compares current values with the originals.
- **`AsNoTracking`** — a query without the tracker for reading.
- **Values:** `OriginalValue`, `CurrentValue`, `GetDatabaseValues`, `SetValues`, `Reload`.
- **Events:** `Tracked` and `StateChanged`.
- **A long-lived context grows:** `ChangeTracker.Clear()` or short contexts.

## Minimal example

```csharp
var robot = context.Products.Single(p => p.Name == "Robot");
robot.Price = 27m;
context.ChangeTracker.DetectChanges();
var price = context.Entry(robot).Property(p => p.Price);
// price.OriginalValue == 25, price.CurrentValue == 27, price.IsModified == true
```

## When to use and when not

- ✅ The tracker — for "load, change, save" scenarios.
- ✅ `AsNoTracking` — for reports and read APIs.
- ❌ One context for the whole application: the tracker grows and goes stale.
- ❌ Changing entities got through `AsNoTracking` and expecting them to be saved.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | states, identity, `Find`, `AsNoTracking` |
| [2. Advanced](advanced.en.md) | property values, `SetValues`, `Reload`, events, identity without the tracker |
| [3. Expert](expert.en.md) | how `DetectChanges` works, its cost, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/) | `code/Examples/` and `code/Solutions/` |
| [6. Tests](code/) | `code/Tests/` — `dotnet test` in the `code/` folder |

## Related materials

- Next: [09 · Concurrency](../09-concurrency/overview.en.md)
- Previous module: [Loading related data](../07-loading-related-data/overview.en.md)
- [Track glossary](../../glossary.en.md)
- [04 · The session (SQLAlchemy)](../../../sqlalchemy/modules/04-session/overview.en.md)
