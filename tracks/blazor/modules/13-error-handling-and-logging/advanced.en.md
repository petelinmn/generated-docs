---
title: "Blazor: error handling and logging — advanced"
lang: en
track: blazor
kind: module
doc: advanced
slug: 13-error-handling-and-logging
part: 2
tags: [blazor, error-boundary, error-handling, logging, circuit, observability]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: error handling and logging — advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## The scope of a boundary

A boundary catches exceptions of the components that are inside it. The code of the component whose markup declares it is not inside:

**Code:** [`Ex02_Scope.razor`](code/Examples/Ex02_Scope.razor)

```razor
<ErrorBoundary>
    <ChildContent>
        <button id="own" @onclick="Fail">handler of the parent</button>
    </ChildContent>
    <ErrorContent>
        <p class="error">caught</p>
    </ErrorContent>
</ErrorBoundary>

@code {
    // The handler belongs to Ex02_Scope, which is outside the boundary.
    private void Fail() => throw new InvalidOperationException("parent failed");
}
```

The button is drawn inside the boundary, but the `Fail` handler belongs to `Ex02_Scope`. The exception bypasses `ErrorContent` and terminates the circuit.

## A boundary of your own with logging

You can inherit from `ErrorBoundary` and override `OnErrorAsync`:

**Code:** [`Ex03_LoggingBoundary.cs`](code/Examples/Ex03_LoggingBoundary.cs)

```csharp
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Logging;

namespace Examples;

public sealed partial class Ex03_LoggingBoundary : ErrorBoundary
{
    [Inject] private ILogger<Ex03_LoggingBoundary> Logger { get; set; } = default!;

    [Parameter] public string Area { get; set; } = "page";

    protected override Task OnErrorAsync(Exception exception)
    {
        LogFailure(Logger, exception, Area);
        return Task.CompletedTask;
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "UI failure in {Area}")]
    private static partial void LogFailure(ILogger logger, Exception exception, string area);
}
```

The `LoggerMessage` attribute generates the logging method at compile time: no template parsing or boxing of values on every call.

## Clearing the error on navigation

A boundary in the layout stays the same instance when you move between pages, so the shown error does not go away. It is cleared in `OnParametersSet`:

```razor
<ErrorBoundary @ref="boundary">
    @Body
</ErrorBoundary>

@code {
    private ErrorBoundary? boundary;

    protected override void OnParametersSet() => boundary?.Recover();
}
```

Do not call `Recover()` from markup: if the cause of the error is still there, you get an endless loop.

## Background work

Blazor does not see a task that nobody awaits (`_ = RunAsync()`): its exception reaches neither a boundary nor the normal handling. The `DispatchExceptionAsync` method passes it to the component:

**Code:** [`Ex04_Background.razor`](code/Examples/Ex04_Background.razor), [`Ex04_Host.razor`](code/Examples/Ex04_Host.razor)

```razor
<button id="start" @onclick="Start">start</button>

@code {
    [Parameter, EditorRequired] public Func<Task> Work { get; set; } = default!;

    private void Start() => _ = RunAsync();

    private async Task RunAsync()
    {
        try
        {
            await Work();
        }
        catch (Exception ex)
        {
            // As if it happened in a lifecycle method: boundaries and logging see it.
            await DispatchExceptionAsync(ex);
        }
    }
}
```

```razor
<ErrorBoundary>
    <ChildContent>
        <Ex04_Background Work="Work" />
    </ChildContent>
    <ErrorContent Context="exception">
        <p class="error">@exception.Message</p>
    </ErrorContent>
</ErrorBoundary>

@code {
    [Parameter, EditorRequired] public Func<Task> Work { get; set; } = default!;
}
```

Do the same in timer callbacks and in events of ordinary .NET objects.

## Render modes

| Where the boundary is | What it catches |
|---|---|
| on a static SSR page or layout | errors of static rendering |
| inside an interactive component | errors of interactive descendants, including event handlers |

A boundary on a static page around an interactive island does not catch an error of its button: after prerendering that boundary is not in the circuit. `MainLayout` cannot be made interactive with `@rendermode`: its `Body` parameter cannot be serialized. For global interactivity the mode is set on `Routes` and `HeadOutlet`.

Errors of static SSR are handled by the usual ASP.NET Core pipeline, `UseExceptionHandler`.

## JavaScript and the dispatcher

- A failure of a JavaScript call from .NET arrives as `JSException`; catch it with `try`/`catch`.
- An exception from a `[JSInvokable]` method does not terminate the circuit: JavaScript gets a rejected Promise.
- Calling `StateHasChanged` from a foreign thread gives `InvalidOperationException`; use `InvokeAsync`.

## Best practices

- Put boundaries around independent parts, not around every element.
- Give the user an error code by which the record can be found in the log (see [exercise 3](exercises.en.md)).
- Do not treat cancellation (`OperationCanceledException` after `Dispose`) as an error.
- Do not enable detailed errors (`DetailedErrors`) on a server reachable from the internet.

## Common mistakes

- A boundary in the same component as the handler.
- `async void` instead of `async Task`: the exception bypasses Blazor.
- A forgotten `DispatchExceptionAsync` in a timer.
- An error inside `ErrorContent`: there is nothing left to show instead.

## Related materials

- [Expert](expert.en.md)
- [Lifecycle: background updates](../05-lifecycle/advanced.en.md)

## Sources

- [Handle errors](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/handle-errors?view=aspnetcore-11.0)
- [Synchronization context](https://learn.microsoft.com/aspnet/core/blazor/components/synchronization-context?view=aspnetcore-11.0)
