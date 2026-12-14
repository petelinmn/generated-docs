---
title: "11 · Cache of user profiles"
lang: en
track: csharp
kind: code-review
doc: task
slug: 11-profile-cache
part: 3
tags: [code-review]
versions: ".NET 11"
status: verified
updated: 2026-12-14
---


# 11 · Cache of user profiles 🔴

🌐 [Русский](11-profile-cache.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

The PR adds a cache of profiles in front of the database.

- `ProfileCache` is a **singleton** called by parallel requests.
- Simultaneous requests for one `id` lead to **one** load from the database.
- An entry lives no longer than 5 minutes: other applications change profiles too.
- A load error is not cached.
- Cancellation by one caller does not affect the others.
- After `RenameAsync` completes, reads return the new name.
- `GetForBadgeAsync` returns the name in capitals for printing a badge; the profile data itself does not change.

## Code

`ProfileCache.cs`:

```csharp
using System.Collections.Concurrent;

namespace Shop.Profiles;

public sealed class Profile
{
    public required int Id { get; init; }

    public required string Name { get; set; }
}

public interface IProfileStore
{
    Task<Profile> LoadAsync(int id, CancellationToken ct);

    Task SaveNameAsync(int id, string name, CancellationToken ct);
}

public sealed class ProfileCache(IProfileStore store)
{
    private readonly ConcurrentDictionary<int, Task<Profile>> _cache = new();

    public Task<Profile> GetAsync(int id, CancellationToken ct = default) =>
        _cache.GetOrAdd(id, key => store.LoadAsync(key, ct));

    public async Task<Profile> GetForBadgeAsync(int id, CancellationToken ct = default)
    {
        var profile = await GetAsync(id, ct);
        profile.Name = profile.Name.ToUpperInvariant();
        return profile;
    }

    public async Task RenameAsync(int id, string name, CancellationToken ct = default)
    {
        _cache.TryRemove(id, out _);
        await store.SaveNameAsync(id, name, ct);
    }
}
```

## How to work through it

Write your comments as you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Open the walkthrough only after that.

## Walkthrough

<details><summary>How many problems are here</summary>

**6 problems:** 2 blockers and 4 important ones. There are also two places that look suspicious but are correct.

</details>

<details><summary>Problem 1</summary>

**Line 21 · important · entries never expire**

The dictionary keeps everything forever: changes from other applications are not visible until a restart, and memory grows with the number of users.

Fix: an entry lifetime and a size limit. In real code, `HybridCache` or `IMemoryCache`.

**PR comment:** "There is no lifetime, and the requirement is 5 minutes. I suggest `HybridCache`."

</details>

<details><summary>Problem 2</summary>

**Line 24 · important · the `GetOrAdd` factory runs several times**

`ConcurrentDictionary` holds no lock while calling the factory. Two threads arriving together both start a load, and one task stays in the dictionary.

Fix: store a `Lazy<Task<Profile>>`: several spare objects may be created, but only the one that got into the dictionary is started.

**PR comment:** "`GetOrAdd` does not guarantee a single factory call. `Lazy` is needed."

</details>

<details><summary>Problem 3</summary>

**Line 24 · blocker · an error is cached forever**

A task is put into the dictionary, and if it fails, every later call gets the same error. A one-second database failure makes the profile unavailable until a restart.

Fix: on failure remove exactly that entry (`TryRemove(KeyValuePair)`).

**PR comment:** "Blocker: a faulted task stays in the cache. After a failure the profile never loads."

</details>

<details><summary>Problem 4</summary>

**Line 24 · blocker · the first caller's token controls the shared load**

The task is shared, but it loads with the token of whoever came first. Their cancellation cancels the load for everyone waiting, and the cancelled task stays in the cache.

Fix: load with `CancellationToken.None` and let every caller wait through `WaitAsync(ct)`.

**PR comment:** "Blocker: cancelling one request breaks the others. A token must cancel only the waiting."

</details>

<details><summary>Problem 5</summary>

**Line 29 · important · a cached object is modified**

`GetForBadgeAsync` overwrites `Name` of the very instance that everyone gets. After a badge is printed the whole site shows the name in capitals.

Fix: make `Profile` immutable and return a copy (`profile with { Name = … }`).

**PR comment:** "We modify a shared object from the cache. Better a `record` with `init` and a copy through `with`."

</details>

<details><summary>Problem 6</summary>

**Lines 35–36 · important · the cache is invalidated before the write**

A read arriving between the removal and the save puts the old name into the cache, and it stays there after the rename.

Fix: save first, then remove the entry — in a `finally`, because a failed write may have changed something too.

**PR comment:** "Invalidate after the write, otherwise the old name gets back into the cache."

</details>

<details><summary>Traps: what is fine here</summary>

- **Line 23.** `GetAsync` returns a task without `async`/`await`. This is acceptable here: there is no `using` or `try` that would require awaiting the result.
- **Line 35.** The result of `TryRemove(id, out _)` is not checked. That is fine: there may have been no entry.

</details>

<details><summary>Remarks that do not count</summary>

Even in the fixed version a read that started before the write and finished after the invalidation does not get back into the cache, but it returns the old name to its caller. With several application instances each has its own local cache: a distributed cache or invalidation messages are needed.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/Fixed/ProfileCache.cs](code/Fixed/ProfileCache.cs), [code/Tests/ProfileTests.cs](code/Tests/ProfileTests.cs).

```bash
cd tracks/csharp/code-review/code
dotnet test --filter "FullyQualifiedName~ProfileTests"
```

</details>

<details><summary>Related materials</summary>

- [18 · Concurrency](../modules/18-concurrency/overview.en.md)
- [18a · Synchronization primitives](../modules/18a-synchronization-primitives/overview.en.md)
- [Caching](../recipes/caching/overview.en.md)

</details>

<details><summary>Sources</summary>

- [ConcurrentDictionary.GetOrAdd](https://learn.microsoft.com/en-us/dotnet/api/system.collections.concurrent.concurrentdictionary-2.getoradd)
- [`Lazy<T>`](https://learn.microsoft.com/en-us/dotnet/api/system.lazy-1)
- [HybridCache](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/hybrid)

</details>
