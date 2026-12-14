---
title: "Blazor: error handling and logging — basics"
lang: en
track: blazor
kind: module
doc: basics
slug: 13-error-handling-and-logging
part: 2
tags: [blazor, error-boundary, error-handling, logging, circuit, observability]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: error handling and logging — basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

> Prerequisites: [component lifecycle](../05-lifecycle/basics.en.md), [dependency injection](../09-dependency-injection-and-state/basics.en.md).

## Why it matters

Without handling, one error in an export button stops the whole page. A bar with an error message and a "Reload" link appears at the bottom, other buttons no longer react, and unsaved state is lost.

## Expected errors: try and catch

If an error can be foreseen and explained to the user, it is handled on the spot:

```razor
@inject ILogger<S02_TryButton> Logger

<button @onclick="RunAsync">run</button>
<p id="message">@message</p>

@code {
    [Parameter, EditorRequired] public Func<Task> Action { get; set; } = default!;

    private string message = "";

    private async Task RunAsync()
    {
        message = "";
        try
        {
            await Action();
            message = "done";
        }
        catch (HttpRequestException ex)
        {
            Logger.LogWarning(ex, "The service is unavailable");
            message = "The service is unavailable, try later";
        }
    }
}
```

File: [`S02_TryButton.razor`](code/Solutions/S02_TryButton.razor).

Only `HttpRequestException` is caught here. A programming error (for example `NullReferenceException`) is not disguised as "the service is unavailable".

## Unexpected errors: ErrorBoundary

`ErrorBoundary` is a built-in component. While all is well it shows `ChildContent`; after an exception in a descendant it shows `ErrorContent`. Here is a component that fails on a button:

**Code:** [`Ex01_Broken.razor`](code/Examples/Ex01_Broken.razor)

```razor
<button class="throw" @onclick="Throw">break (@Name)</button>

@code {
    [Parameter] public string Name { get; set; } = "widget";

    private void Throw() => throw new InvalidOperationException($"{Name} failed");
}
```

And a boundary around it:

**Code:** [`Ex01_Boundary.razor`](code/Examples/Ex01_Boundary.razor)

```razor
<p>The rest of the page</p>

<ErrorBoundary @ref="boundary">
    <ChildContent>
        <Ex01_Broken />
    </ChildContent>
    <ErrorContent Context="exception">
        <p class="error">@exception.Message</p>
        <button id="retry" @onclick="() => boundary!.Recover()">retry</button>
    </ErrorContent>
</ErrorBoundary>

@code {
    private ErrorBoundary? boundary;
}
```

After the click `widget failed` appears instead of the button, while the paragraph "The rest of the page" stays. `Recover()` clears the error and shows `ChildContent` again. The exception message is printed only for clarity: a real application should show a general text.

## Logging

`ILogger<T>` is injected the same way as elsewhere in ASP.NET Core:

```razor
@inject ILogger<Checkout> Logger

@code {
    private void Fail(Exception ex) => Logger.LogError(ex, "Payment failed for order {OrderId}", 42);
}
```

- Pass the exception as the first argument instead of gluing it into the text: the stack trace is kept.
- Pass values as template parameters (`{OrderId}`), not by string interpolation.
- With Interactive Server and static SSR the records go to the server log, with WebAssembly to the browser console.

## The `blazor-error-ui` bar

The `<div id="blazor-error-ui">` element of the project template is hidden by styles and shown when an unhandled error happens. It is not error handling but a notice that the error was not handled. You can change its text and look.

## Beginner mistakes

- Expecting the page to keep working after an unhandled exception.
- Writing `catch { }` without logging.
- Showing `ex.ToString()` to the user.
- Removing `blazor-error-ui` or its styles from the layout: the bar becomes always visible or never appears.

## Related materials

- [Advanced](advanced.en.md)
- [Exceptions in C#](../../../csharp/modules/08-exceptions/overview.en.md)

## Sources

- [Handle errors](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/handle-errors?view=aspnetcore-11.0)
- [Logging](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/logging?view=aspnetcore-11.0)
