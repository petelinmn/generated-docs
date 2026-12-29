---
title: "Performance: expert"
lang: en
track: wpf
kind: module
doc: expert
slug: 17-performance
part: 3
tags: [wpf, performance, memory-leak, virtualization, freezable]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Performance: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Where time goes

```mermaid
flowchart LR
    D["data change"] --> B["binding"] --> L["measure / arrange"] --> R["OnRender"] --> C["composition"] 
```

The further right a change starts, the cheaper the frame: a transform changes composition only, a new size goes the whole way for the element and often its ancestors.

## Reference

| Technique | Effect |
|---|---|
| `VirtualizingPanel.VirtualizationMode="Recycling"` | fewer containers |
| `VirtualizingPanel.ScrollUnit="Pixel"` | smooth scroll, more work |
| `ScrollViewer.IsDeferredScrollingEnabled` | redraw after the thumb is released |
| `Freeze()` / `po:Freeze="True"` | shareable, cheaper resources |
| `Binding.Delay` | fewer source updates while typing |
| `Binding.IsAsync` | slow getters off the UI thread |
| `BitmapCache` | cache a complex static visual |
| `BitmapImage.DecodePixelWidth` | less memory for images |
| `RenderOptions.BitmapScalingMode="LowQuality"` | faster scaling |

## Render tiers

Tier 0 is software rendering (for example over remote desktop without acceleration), 1 partial, 2 full acceleration. On a low tier turn effects and animations off.

## Pitfalls

1. A lambda in `+=` cannot be unsubscribed: keep the delegate.
2. Binding to an object without notifications retains it.
3. `AddValueChanged` retains the object.
4. A collection without `INotifyCollectionChanged` bound to a list is retained too.
5. A `BitmapCache` on frequently changing content slows things down.
6. Debug builds and an attached debugger distort measurements.

## Trade-offs

| Technique | Gain | Cost |
|---|---|---|
| recycling | allocations | row state must live in data |
| deferred scrolling | smoothness | content lags the thumb |
| `BitmapCache` | redraw time | video memory |
| `IsAsync` binding | free UI | values appear later |

## Code review checklist

- Every subscription has an unsubscription.
- Timers are stopped.
- Binding sources implement notifications.
- No slow getters in bindings.
- Lists are virtualized, row templates light.
- A claimed speedup is backed by a measurement.

## Interview questions

**1. Where do WPF leaks come from?**

<details><summary>Answer</summary>

Events, static references, timers, descriptors, bindings without notifications.

</details>

**2. What is a weak event?**

<details><summary>Answer</summary>

A subscription that does not keep the subscriber alive.

</details>

**3. Why `Freeze`?**

<details><summary>Answer</summary>

Cheaper and usable from any thread.

</details>

**4. What is virtualization?**

<details><summary>Answer</summary>

Elements only for visible rows.

</details>

**5. `Hidden` or `Collapsed`?**

<details><summary>Answer</summary>

`Collapsed` takes no space and no layout.

</details>

**6. How do you find a leak?**

<details><summary>Answer</summary>

Repeat the scenario, compare dumps, find the retention path.

</details>

**7. What is the render tier?**

<details><summary>Answer</summary>

The hardware acceleration level.

</details>

**8. Trick: binding to a POCO and memory.**

<details><summary>Answer</summary>

The object is retained because of the `PropertyDescriptor`.

</details>

**9. How do you test for a leak?**

<details><summary>Answer</summary>

A `WeakReference`, a collection, `IsAlive`.

</details>

**10. Trick: does `GC.Collect` help?**

<details><summary>Answer</summary>

No: a reachable object is not collected.

</details>

## Cheat sheet

```text
unsubscribe · WeakEventManager · RemoveValueChanged · INotifyPropertyChanged
Freeze · virtualize · transforms · measure first
```

## Related materials

- [18 · Testing](../18-testing/expert.en.md)

## Sources

- [WeakEventManager](https://learn.microsoft.com/en-us/dotnet/api/system.windows.weakeventmanager)
- [Optimizing layout and design](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/optimizing-performance-layout-and-design)
