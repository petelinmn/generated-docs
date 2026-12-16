---
title: "Moving to CoreCLR: expert theory"
lang: en
track: unity
kind: module
doc: expert
slug: 18-coreclr-migration
part: 3
tags: [unity, coreclr, migration, domain-reload, static-state]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Moving to CoreCLR: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## AssemblyLoadContext

CoreCLR has no AppDomain in the former sense: user code is reloaded through collectible contexts. Static events, threads, timers, caches and `GCHandle` can hold them.

## The garbage collector

A different collector changes the pause profile and which optimizations pay off: measure again instead of carrying over old conclusions.

## Dependencies

Check third-party plugins: they need support of the new environment.

## A migration plan

A separate branch, a backup, tests, builds for all platforms.

## Reference

| What to check | How |
|---|---|
| static fields and events | an analyzer, attributes |
| reflection over Mono internals | Project Auditor |
| plugins | versions and authors' notes |
| threads and timers | stopping on leaving Play |
| save serialization | tests on old data |

## Gotchas

### Gotcha 1. Relying on a "clean" start

Values from the previous run live on.

### Gotcha 2. A subscription in a static constructor

It will not run again: the constructor is called once.

### Gotcha 3. A background thread not stopped

It holds the old code and prevents unloading.

## Code review checklist

- [ ] Statics are reset
- [ ] Events are unsubscribed
- [ ] Background tasks are cancelled
- [ ] Plugins are compatible
- [ ] Tests pass without a domain reload
- [ ] There is a rollback plan

## Interview questions

**1. What is CoreCLR?**

<details><summary>Answer</summary>

The runtime of modern .NET.

</details>

**2. What changes for statics?**

<details><summary>Answer</summary>

They are not reset by themselves.

</details>

**3. Trick: will a static constructor run again?**

<details><summary>Answer</summary>

No, while the type is loaded.

</details>

**4. What is `AssemblyLoadContext`?**

<details><summary>Answer</summary>

Isolated loading of assemblies with possible unloading.

</details>

**5. What prevents unloading?**

<details><summary>Answer</summary>

Any live reference.

</details>

**6. Why `[AutoStaticsCleanup]`?**

<details><summary>Answer</summary>

Automatic reset of statics.

</details>

**7. Will the GC change?**

<details><summary>Answer</summary>

Yes, it is the .NET collector.

</details>

**8. How to prepare?**

<details><summary>Answer</summary>

Switch off the domain reload right now.

</details>

**9. When is Unity 7 expected?**

<details><summary>Answer</summary>

By the announcement, early 2027.

</details>

**10. What to check in plugins?**

<details><summary>Answer</summary>

Support of the new environment.

</details>

## Cheat sheet

```text
no domain reload: reset statics, unsubscribe, cancel threads
[AutoStaticsCleanup] / [NoAutoStaticsCleanup]
ALC unloads only when nothing references it
measure GC again
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Unity 6.7 LTS is now available](https://unity.com/blog/unity-6.7-lts-is-now-available)
- [Unity: Enter Play mode without domain reload](https://docs.unity3d.com/6000.5/Documentation/Manual/domain-reloading.html)
- [.NET: AssemblyLoadContext unloadability](https://learn.microsoft.com/en-us/dotnet/standard/assembly/unloadability)
