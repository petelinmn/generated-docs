---
title: "MVVM and commands: expert"
lang: en
track: wpf
kind: module
doc: expert
slug: 06-mvvm-and-commands
part: 1
tags: [wpf, mvvm, icommand, view-model, command]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# MVVM and commands: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## What belongs in a view model

| Question | Where it is decided |
|---|---|
| which data to show and what is enabled | view model |
| domain rules | model and services |
| focus, scrolling, animation | view (code-behind, behaviours) |
| dialogs, navigation, time | services behind interfaces |

Code-behind is not forbidden: application logic in it is. Moving a mouse handler into a view model for "purity" drags UI types into it.

## Connecting view and view model

| Way | How |
|---|---|
| view-first | the window gets the model in its constructor or creates it in markup |
| view model-first | a model is shown and a `DataTemplate` by `DataType` picks the view ([module 10](../10-templates/advanced.en.md)) |
| locator | a static lookup of the model; hides dependencies |

## Command reference

| Type | Purpose |
|---|---|
| `ICommand` | `Execute`, `CanExecute`, `CanExecuteChanged` |
| `RoutedCommand`, `RoutedUICommand` | commands routed through the tree; the second has `Text` |
| `CommandBinding` | the handler of a routed command |
| `KeyBinding`, `MouseBinding` | `InputBindings` |
| `ApplicationCommands`, `NavigationCommands`, `MediaCommands`, `ComponentCommands`, `EditingCommands` | built-in |
| `CommandTarget` | the element the route starts from |

## Pitfalls

1. A toolbar or menu button lives in a separate focus scope, so the command goes to the element that had focus; an ordinary button sometimes needs a `CommandTarget`.
2. Without `CanExecuteChanged` availability does not update.
3. The `RequerySuggested` subscription is weak: a delegate nobody holds may be collected. Standard controls keep their delegate themselves.
4. `CanExecute` receives `null` while `CommandParameter` is not yet bound.
5. An `async void Execute` without `try` passes the exception to `DispatcherUnhandledException`.
6. `InputBindings` work only while focus is inside the element that owns them.

## Trade-offs

| Choice | For | Against |
|---|---|---|
| your own `RelayCommand` | clear, no dependencies | async and cancellation by hand |
| CommunityToolkit.Mvvm | source generators | dependency |
| `RequerySuggested` | less code | extra checks |

## Code review checklist

- No element or window types in the view model.
- Dialogs, time and files are behind interfaces.
- `CanExecute` conditions announce changes.
- Commands are created once.
- Asynchronous commands are protected against re-entry and handle errors.
- Domain rules do not live in the view model.

## Interview questions

**1. What is MVVM?**

<details><summary>Answer</summary>

Model, View, ViewModel.

</details>

**2. What does `ICommand` consist of?**

<details><summary>Answer</summary>

`Execute`, `CanExecute`, `CanExecuteChanged`.

</details>

**3. Why is a command better than a `Click` handler?**

<details><summary>Answer</summary>

It unites an action with availability, can be bound and tested without a window.

</details>

**4. Trick: does WPF ship `RelayCommand`?**

<details><summary>Answer</summary>

No: there is the interface and routed commands.

</details>

**5. How does `RoutedCommand` differ from your own `ICommand`?**

<details><summary>Answer</summary>

The logic is not in the command but in a `CommandBinding` along the tree route.

</details>

**6. How do you update command availability?**

<details><summary>Answer</summary>

Raise `CanExecuteChanged` or call `CommandManager.InvalidateRequerySuggested`.

</details>

**7. Is code-behind acceptable in MVVM?**

<details><summary>Answer</summary>

Yes, for UI behaviour.

</details>

**8. How do you show a dialog from a view model?**

<details><summary>Answer</summary>

Through a service interface.

</details>

**9. How do you pass the selected item to a command?**

<details><summary>Answer</summary>

`CommandParameter`, or a property bound to `SelectedItem`.

</details>

**10. Trick: can `Execute` return a `Task`?**

<details><summary>Answer</summary>

No, the interface signature is `void`.

</details>

## Cheat sheet

```text
View -> ViewModel: {Binding}, Command, CommandParameter
ViewModel -> View: PropertyChanged, CollectionChanged, CanExecuteChanged
ViewModel never references controls
```

## Related materials

- [18 · Testing](../18-testing/expert.en.md)
- [19 · Application architecture](../19-application-architecture/expert.en.md)

## Sources

- [Commanding overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/commanding-overview)
- [Focus overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/focus-overview)
