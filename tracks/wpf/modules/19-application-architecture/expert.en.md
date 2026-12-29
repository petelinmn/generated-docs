---
title: "Application architecture: expert"
lang: en
track: wpf
kind: module
doc: expert
slug: 19-application-architecture
part: 3
tags: [wpf, mvvm, dependency-injection, generic-host, messaging]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Application architecture: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Layers

```mermaid
flowchart TD
    V["Views (WPF project)"] --> VM["ViewModels"] --> S["Services, domain"]
    I["Infrastructure: DB, HTTP, dialogs"] --> S
    V -. composition root .-> I
```

Dependencies point inward: the domain knows nothing about WPF. The composition root is `App`: the only place knowing all concrete types.

## Toolkit reference

| Type or attribute | Gives |
|---|---|
| `ObservableObject` | `SetProperty`, `OnPropertyChanged` |
| `ObservableValidator` | `INotifyDataErrorInfo` with data annotations |
| `ObservableRecipient` | messenger activation |
| `[ObservableProperty]` | generated property |
| `[NotifyPropertyChangedFor]` | notify a dependent property |
| `[NotifyCanExecuteChangedFor]` | re-query a command |
| `[RelayCommand]` | `RelayCommand` or `AsyncRelayCommand` |
| `WeakReferenceMessenger`, `StrongReferenceMessenger` | messaging |

By default an `AsyncRelayCommand` does not start again while running, exposes `IsRunning`, and with a `CancellationToken` parameter supports cancellation (`IncludeCancelCommand`).

> ⚠️ Проверить: these `AsyncRelayCommand` behaviors are taken from the Toolkit documentation and were not run in this example.

## Pitfalls

1. `StartupUri` and resolving the window from the container are incompatible.
2. A singleton view model keeps state between openings.
3. A disposable transient resolved from the root provider is retained until exit.
4. Without `IsActive = true` a recipient is not registered.
5. A messenger does not keep messages for latecomers.
6. An exception in `async void OnStartup` kills the application without a window.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| view model first | testable navigation | implicit templates to maintain |
| view first | simple | views own the flow |
| messenger | loose coupling | hidden control flow |
| Generic Host | standard logging, config | startup cost, more packages |

## Code review checklist

- No WPF references in view models.
- Constructor dependencies, no service locator.
- Lifetimes are chosen deliberately.
- Startup and background errors are logged.
- Messages do not replace direct links.
- Resources are released on exit.

## Interview questions

**1. What is a composition root?**

<details><summary>Answer</summary>

The single place assembling the object graph.

</details>

**2. Why is a service locator bad?**

<details><summary>Answer</summary>

Dependencies are hidden, tests harder.

</details>

**3. How do you add DI to WPF?**

<details><summary>Answer</summary>

Remove `StartupUri`, build a host in `Startup`, resolve the window.

</details>

**4. What does `[ObservableProperty]` generate?**

<details><summary>Answer</summary>

A property with notifications.

</details>

**5. `RelayCommand` vs `AsyncRelayCommand`?**

<details><summary>Answer</summary>

The latter awaits a task and tracks execution.

</details>

**6. What is a messenger for?**

<details><summary>Answer</summary>

Communication between view models without references.

</details>

**7. View first or view model first?**

<details><summary>Answer</summary>

What is created first; the latter is easier to test.

</details>

**8. What global error handlers exist?**

<details><summary>Answer</summary>

Dispatcher, task scheduler and application domain.

</details>

**9. Trick: why was a service not disposed?**

<details><summary>Answer</summary>

A transient from the root provider lives until it is disposed.

</details>

**10. Trick: a message was sent and the recipient is silent.**

<details><summary>Answer</summary>

Not activated, created later or already collected.

</details>

## Cheat sheet

```text
no StartupUri → Host → GetRequiredService<MainWindow>().Show()
[ObservableProperty] [RelayCommand] WeakReferenceMessenger
```

## Related materials

- [18 · Testing](../18-testing/advanced.en.md)

## Sources

- [AsyncRelayCommand](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/asyncrelaycommand)
- [ObservableProperty](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/generators/observableproperty)
