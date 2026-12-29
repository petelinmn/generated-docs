---
title: "Performance and resources: expert"
lang: en
track: winforms
kind: module
doc: expert
slug: 16-performance-and-resources
part: 3
tags: [winforms, performance, memory-leak, idisposable, gdi-objects]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Performance and resources: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## How to look

If memory grows, take dumps before and after a scenario and compare: `dotnet-gcdump`, the Visual Studio memory profiler. For each extra form follow the path from a root (`gcroot` in `dotnet-dump`). If USER or GDI objects grow, controls and resources are not disposed.

```mermaid
flowchart TD
    A["slow or growing"] --> B{"what grows?"}
    B -->|managed memory| C["gcdump, gcroot: who holds it"]
    B -->|USER or GDI| D["Dispose of controls and resources"]
    B -->|nothing| E["CPU profiler: UI thread"]
```

## Reference

| What keeps a form | Example |
|---|---|
| a static event | `SystemEvents.UserPreferenceChanged` |
| a running timer | a `System.Threading.Timer` closing over the form |
| an unfinished task | the continuation after `await` references the form |
| a cache or singleton | a list of open cards |
| a modeless form not closed | `Hide()` instead of `Close()` |

## Pitfalls

1. A disposed form may stay in memory because of a subscription.
2. `Controls.Remove` and `Clear` do not destroy windows.
3. Disposing controls inside a `foreach` over `Controls` skips some.
4. A modal form is not disposed after `ShowDialog`.
5. A `ToolTip`, `ContextMenuStrip` or `Timer` created without a container is not disposed by itself.
6. Growing to 10,000 objects ends in an "Error creating window handle" exception.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| reuse a form (`Hide`) | opens fast | keeps memory and stale state |
| create anew | clean state | costlier opening |

## Code review checklist

- Subscriptions to long-lived objects are removed.
- Removed controls are disposed.
- Modal forms are in `using`.
- Bulk changes are under `SuspendLayout`/`BeginUpdate`.
- No long work in the constructor or `Load`.

## Interview questions

**1. How does a memory leak arise in .NET?**

<details><summary>Answer</summary>

A reference from a live object to an unneeded one.

</details>

**2. Does `Dispose` save from an event leak?**

<details><summary>Answer</summary>

No.

</details>

**3. What are USER objects?**

<details><summary>Answer</summary>

Windows, menus, cursors and other window system objects.

</details>

**4. Why `SuspendLayout`?**

<details><summary>Answer</summary>

To avoid recalculating layout after each addition.

</details>

**5. Trick: does `Controls.Clear()` dispose controls?**

<details><summary>Answer</summary>

No.

</details>

**6. How do you find what holds a form?**

<details><summary>Answer</summary>

A memory dump and the path from a root.

</details>

**7. Why is `SystemEvents` dangerous?**

<details><summary>Answer</summary>

Its events are static; a subscriber lives until it unsubscribes.

</details>

**8. Trick: you disposed controls in a `foreach` and half remained. Why?**

<details><summary>Answer</summary>

`Dispose` removes the control from the collection during the walk.

</details>

**9. Is `GC.Collect` needed?**

<details><summary>Answer</summary>

No, it cannot free what is referenced.

</details>

**10. Where do you start optimizing?**

<details><summary>Answer</summary>

With a profiler measurement.

</details>

## Cheat sheet

```text
event of a long-lived object: += in ctor, -= in FormClosed
remove a control: control.Dispose()
bulk: SuspendLayout/ResumeLayout, BeginUpdate/EndUpdate
```

## Related materials

- [05 · Forms and dialogs](../05-forms-and-dialogs/expert.en.md)

## Sources

- [dotnet-gcdump](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/dotnet-gcdump)
- [Debug a memory leak](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/debug-memory-leak)
