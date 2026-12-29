---
title: "Application architecture: advanced"
lang: en
track: wpf
kind: module
doc: advanced
slug: 19-application-architecture
part: 3
tags: [wpf, mvvm, dependency-injection, generic-host, messaging]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Application architecture: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Messaging

`WeakReferenceMessenger` holds subscribers weakly, so a forgotten unsubscription does not leak. `ObservableRecipient` registers the implemented `IRecipient<T>` when `IsActive = true`. There are messages with replies too (`RequestMessage<T>`). Sending is synchronous: recipients run on the sender's thread.

## Navigation

A shell holds the "current view model", an implicit [`DataTemplate`](../10-templates/basics.en.md) picks the view, and a service performs transitions.

```csharp
public partial class ShellViewModel(IServiceProvider services) : ObservableObject
{
    [ObservableProperty]
    public partial ObservableObject? Current { get; set; }

    public void Open<T>() where T : ObservableObject => Current = services.GetRequiredService<T>();
}
```

Here the provider is a factory inside one infrastructure class — not a service locator across the code.

## Lifetimes

Windows and dialog view models are `Transient` (a closed window cannot be shown again), the main window and services `Singleton`. There is no automatic scope like a web request: for an "editing session" with a `DbContext` create a scope explicitly or use a factory.

## Errors and logging

Global handlers: `DispatcherUnhandledException`, `TaskScheduler.UnobservedTaskException`, `AppDomain.CurrentDomain.UnhandledException`. They exist to record an error, not to carry on silently. Toolkit commands await the task, and an exception from them reaches the dispatcher handler.

## Best practices

- View models and services in a separate project without WPF references.
- Read configuration through `IOptions`.
- Show the window at once, load data afterwards.

## Common mistakes

- ❌ `async void OnStartup` without `try/catch`: a startup failure leaves no message.
- ❌ One `DbContext` for the whole application.
- ❌ A view model holding a window reference.

## Comparison with other tracks

The container is the same as in [ASP.NET Core](../../../aspnet-core/overview.en.md), but there a scope is created per request; a messenger plays the role of an event bus from [microservices](../../../microservices/overview.en.md) inside one process.

## Related materials

- [14 · Dialogs and MVVM](../14-windows-navigation-dialogs/advanced.en.md)

## Sources

- [Messenger](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/messenger)
- [Dependency injection in .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection)
