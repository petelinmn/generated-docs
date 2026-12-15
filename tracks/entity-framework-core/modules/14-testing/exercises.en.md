---
title: "Exercises: testing"
lang: en
track: entity-framework-core
kind: module
doc: exercises
slug: 14-testing
part: 3
tags: [ef-core, testing, sqlite-in-memory, inmemory-provider, testcontainers, test-isolation, timeprovider]
status: draft
updated: 2026-12-15
---

# Exercises: testing

🌐 [Русский](exercises.ru.md) · **English**

Solutions are in [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), tests in `code/Tests`; run `dotnet test` in the `code/` folder.

## 1. A constraint on two providers

Write a function: does saving a duplicate `Email` fail on the chosen provider (InMemory or SQLite).

<details><summary>Hint</summary>

Catch `DbUpdateException`.

</details>

<details><summary>Solution</summary>

```csharp
try { context.SaveChanges(); return false; }
catch (DbUpdateException) { return true; }
```

InMemory: `false`, SQLite: `true`.

</details>

## 2. A repeated registration

Check that `Register` with the same address returns `false` and one row stays in the database.

<details><summary>Hint</summary>

One context, two calls, then `Count()`.

</details>

<details><summary>Solution</summary>

```csharp
var s = new BlogService(context, TimeProvider.System);
(s.Register("a@x"), s.Register("a@x"), context.Users.Count());
```

Result: `(true, false, 1)`.

</details>

## 3. A fixed time

Check that the publication date equals the time of `FixedClock`.

<details><summary>Hint</summary>

Pass `new FixedClock(now)` to `BlogService`.

</details>

<details><summary>Solution</summary>

```csharp
var service = new BlogService(context, new FixedClock(now));
service.Register("a@x");
service.Publish("a@x", "t").CreatedAt;
```

Result: equal to `now`.

</details>

## 4. An N+1 guard test

Count the commands for the slow and the fast version of counting posts for three users.

<details><summary>Hint</summary>

`db.Create(_ => n++)` and a counter.

</details>

<details><summary>Solution</summary>

```csharp
int n = 0;
using var c = db.Create(_ => n++);
new BlogService(c, TimeProvider.System).PostCountsSlow();
```

Result: `(4, 1)`.

</details>
