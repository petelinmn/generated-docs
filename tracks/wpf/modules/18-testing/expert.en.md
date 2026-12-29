---
title: "Testing: expert"
lang: en
track: wpf
kind: module
doc: expert
slug: 18-testing
part: 3
tags: [wpf, unit-testing, xunit, sta, ui-automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Testing: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## The pyramid

| Level | Speed | Catches | Fragility |
|---|---|---|---|
| view model | ms | logic | low |
| element (STA) | tens of ms | bindings, templates | medium |
| UI Automation | seconds | wiring, startup, focus | high |

## Reference

| Need | Tool |
|---|---|
| STA thread | `Thread.SetApartmentState(ApartmentState.STA)` |
| drain the queue | `Dispatcher.Invoke(() => {}, DispatcherPriority.ApplicationIdle)` |
| run an async body | `Dispatcher.Run` + `InvokeShutdown` on completion |
| force layout | `Measure`, `Arrange`, `UpdateLayout` |
| binding errors | `PresentationTraceSources.DataBindingSource` |
| click without a mouse | `ButtonAutomationPeer` → `IInvokeProvider` |
| app resources | create `Application` once per process |

Only one `Application` can be created per process: tests depending on `App.xaml` must share it or load the needed dictionaries themselves.

## Pitfalls

1. `x:Name` produces `internal` fields: invisible to a test project without `InternalsVisibleTo`.
2. Without draining the dispatcher some updates never happen.
3. `ContentRendered` and `Loaded` do not fire for an element outside a window.
4. Parallel tests and a shared `Application` conflict.
5. `IInvokeProvider.Invoke` is asynchronous: the click runs from the queue.
6. A test thread's dispatcher left running accumulates resources: call `InvokeShutdown`.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| own STA helper | no dependencies, transparent | needs work for async |
| third-party attributes (`Xunit.StaFact`) | short | one more dependency |
| UI tests | cover everything | slow and flaky |

## Code review checklist

- Logic is covered by view model tests.
- View models do not depend on `MessageBox`, `Dispatcher`, windows.
- View tests run in STA and check binding errors.
- No `Thread.Sleep`.
- UI tests are few and marked separately.
- Tests do not depend on the machine culture.

## Interview questions

**1. How does MVVM help testing?**

<details><summary>Answer</summary>

Logic does not depend on elements.

</details>

**2. Why is STA needed?**

<details><summary>Answer</summary>

WPF elements require a single-threaded apartment.

</details>

**3. How do you test `INotifyPropertyChanged`?**

<details><summary>Answer</summary>

Subscribe and collect property names.

</details>

**4. How do you catch binding errors?**

<details><summary>Answer</summary>

A `DataBindingSource` listener.

</details>

**5. How do you click a button in a test?**

<details><summary>Answer</summary>

The command directly or an automation peer.

</details>

**6. What is UI Automation?**

<details><summary>Answer</summary>

The accessibility interface for screen readers and tests.

</details>

**7. Trick: the view test passes but the screen is empty.**

<details><summary>Answer</summary>

The test does not check layout and application styles.

</details>

**8. How do you test dialogs?**

<details><summary>Answer</summary>

Substitute the dialog service.

</details>

**9. What hinders parallel runs?**

<details><summary>Answer</summary>

A shared `Application` and static state.

</details>

**10. Trick: where is `Loaded`?**

<details><summary>Answer</summary>

It does not fire without a window; put the element into one.

</details>

## Cheat sheet

```text
VM: plain xUnit · View: Sta.Run + DoEvents + FindName + trace listener · E2E: UI Automation
```

## Related materials

- [19 · Application architecture](../19-application-architecture/expert.en.md)

## Sources

- [Threading model](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/threading-model)
- [UI Automation of a WPF custom control](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/controls/ui-automation-of-a-wpf-custom-control)
