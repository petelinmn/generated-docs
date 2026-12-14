---
title: "Blazor: error handling and logging — expert"
lang: en
track: blazor
kind: module
doc: expert
slug: 13-error-handling-and-logging
part: 2
tags: [blazor, error-boundary, error-handling, logging, circuit, observability]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: error handling and logging — expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Under the hood

The Blazor renderer knows the component tree. When an exception happens in the lifecycle, in rendering or in an event handler, it walks up the parents looking for a component that can accept errors (`IErrorBoundary`). If there is one, it switches to `ErrorContent`. If not, the error is unhandled: with Interactive Server the circuit is terminated.

What you see in the browser and in the server log when such an application runs:

| Where the exception is | Browser console | Category in the server log | Circuit |
|---|---|---|---|
| inside `ErrorBoundary` | nothing | `Microsoft.AspNetCore.Components.Web.ErrorBoundary` (warn) | alive |
| outside a boundary | "There was an unhandled exception on the current circuit…" | `...Server.Circuits.RemoteRenderer` (warn) and `...Server.Circuits.CircuitHost` (fail) | terminated |

Without `DetailedErrors` the browser gets only the general text, even in the Development environment if the setting is not turned on. With the configuration key `DetailedErrors=true` the type, message and stack trace appear in the console.

## Observing circuits

`CircuitHandler` receives the events of opening, losing the connection and closing:

**Code:** [`Ex05_CircuitLogger.cs`](code/Examples/Ex05_CircuitLogger.cs)

```csharp
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.Extensions.Logging;

namespace Examples;

public sealed class Ex05_CircuitLogger(ILogger<Ex05_CircuitLogger> logger) : CircuitHandler
{
    public override Task OnCircuitOpenedAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        logger.LogInformation("Circuit {CircuitId} opened", circuit.Id);
        return Task.CompletedTask;
    }

    public override Task OnConnectionDownAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        logger.LogWarning("Circuit {CircuitId} lost its connection", circuit.Id);
        return Task.CompletedTask;
    }

    public override Task OnCircuitClosedAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        logger.LogInformation("Circuit {CircuitId} closed", circuit.Id);
        return Task.CompletedTask;
    }
}
```

Registration:

```csharp
builder.Services.AddScoped<CircuitHandler, Ex05_CircuitLogger>();
```

## Metrics and tracing

Blazor publishes meters (`Meter`) and activity sources (`ActivitySource`) that OpenTelemetry can collect. The names taken from a running .NET 11 application:

| Source | Instruments and activities |
|---|---|
| `Microsoft.AspNetCore.Components` | `aspnetcore.components.navigate`, `aspnetcore.components.handle_event.duration`; activities `Navigate`, `HandleEvent` |
| `Microsoft.AspNetCore.Components.Lifecycle` | `update_parameters.duration`, `render_diff.duration`, `render_diff.size` (prefixed with `aspnetcore.components.`) |
| `Microsoft.AspNetCore.Components.Server.Circuits` | `circuit.active`, `circuit.connected`, `circuit.duration` (same prefix); activity `StartCircuit` |

## Reference table

| Tool | Purpose |
|---|---|
| `ErrorBoundary`: `ChildContent`, `ErrorContent`, `MaximumErrorCount`, `Recover()` | error boundary |
| `ErrorBoundaryBase.OnErrorAsync` | your own reaction to a caught exception |
| `ComponentBase.DispatchExceptionAsync` | pass on an error of background work |
| `CircuitOptions.DetailedErrors` | circuit error details in the browser |
| `RazorComponentsServiceOptions.DetailedErrors` | static SSR error details (`false` by default) |
| `UseExceptionHandler`, `UseStatusCodePagesWithReExecute` | errors of HTTP requests |
| `CircuitHandler` | circuit events |
| `ILogger<T>`, `LoggerMessage` | log records |
| `builder.Logging.SetMinimumLevel` (WebAssembly) | log level in the browser |

`MaximumErrorCount` is how many errors in a row a boundary handles before treating the situation as fatal; the default is 100.

## Gotchas

### Gotcha: an error before the component exists

An exception in a constructor or in the setter of an `[Inject]` property prevents the component from being created. Without a boundary above, it is fatal for the circuit.

### Gotcha: prerendering

During prerendering there is no circuit yet: the exception breaks the HTTP request, and the user sees an error page or status 500, not `blazor-error-ui`.

### Gotcha: a boundary does not reset itself

After an error it keeps showing `ErrorContent` even if the parent passed new data. An explicit `Recover()` is needed.

### Gotcha: exception messages reveal internals

`@exception.Message` can contain table names, paths and addresses. The default `ErrorContent` does not show it, and yours should not either.

## Trade-offs and alternatives

- **Many small boundaries or one big one.** Small ones keep more of the UI but add markup and states that need checking.
- **A boundary or an operation result.** An expected refusal is easier to return as a value than to throw and catch in the UI.
- **A file or central collection.** Blazor needs nothing special: any `ILogger` provider and OpenTelemetry exporter will do.

## Interview questions

**1. What happens after an unhandled exception with Interactive Server?**

<details><summary>Answer</summary>

The circuit is terminated; the page has to be reloaded, and in-memory state is lost.

</details>

**2. Why did a boundary not catch the error of a button drawn inside it?**

<details><summary>Answer</summary>

The handler belongs to the component that declared the boundary, not to its descendant.

</details>

**3. How do you handle an error of a task without `await`?**

<details><summary>Answer</summary>

Catch it inside the task and pass it to `DispatchExceptionAsync`.

</details>

**4. How do you add logging to a boundary?**

<details><summary>Answer</summary>

Inherit from `ErrorBoundary` and override `OnErrorAsync`.

</details>

**5. When should `Recover()` be called?**

<details><summary>Answer</summary>

On a user action or when new parameters remove the cause; not from markup.

</details>

**6. Where are WebAssembly logs written?**

<details><summary>Answer</summary>

To the browser console; they do not reach the server unless you send them.

</details>

**7. Why is `DetailedErrors` dangerous in production?**

<details><summary>Answer</summary>

The browser receives the exception type, message and stack trace.

</details>

**8. Does a boundary on a static page catch errors of an interactive island?**

<details><summary>Answer</summary>

Not errors of its handlers: that boundary does not exist in the circuit.

</details>

**9. How do you find out how many circuits are open now?**

<details><summary>Answer</summary>

By the `aspnetcore.components.circuit.active` metric or with your own `CircuitHandler`.

</details>

**10. Does an exception from `[JSInvokable]` terminate the circuit?**

<details><summary>Answer</summary>

No: the calling JavaScript gets a rejected Promise.

</details>

## Related materials

- Next: 14 · Testing, in the [roadmap](../../overview.en.md)
- [Interactive Server: render mode details](../08-render-modes/expert.en.md)

## Sources

- [Handle errors](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/handle-errors?view=aspnetcore-11.0)
- [ASP.NET Core metrics](https://learn.microsoft.com/aspnet/core/log-mon/metrics/built-in?view=aspnetcore-11.0)
