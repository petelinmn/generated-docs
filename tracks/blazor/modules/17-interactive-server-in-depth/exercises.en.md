---
title: "Exercises: Interactive Server"
lang: en
track: blazor
kind: module
doc: exercises
slug: 17-interactive-server-in-depth
part: 3
tags: [blazor, interactive-server, circuit, signalr, scaling, persistent-state]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Exercises: Interactive Server

🌐 [Русский](exercises.ru.md) · **English**

> The solution code is in [code/solutions/](code/Solutions/).

## 1. 🟢 Statistics that refresh themselves

**Task:** show the number of open and connected circuits and refresh it every second.

**Expected result:** a second tab increases both numbers.

<details><summary>Hint</summary>

A `PeriodicTimer` started after the first render, and `Dispose`.

</details>

<details><summary>Solution</summary>

```razor
@implements IAsyncDisposable
@inject Examples.CircuitStats Stats

<p id="stats">open: @Stats.Open, connected: @Stats.Connected</p>

@code {
    private readonly PeriodicTimer timer = new(TimeSpan.FromSeconds(1));
    private Task? loop;

    protected override void OnAfterRender(bool firstRender)
    {
        if (firstRender)
        {
            loop = RefreshAsync();
        }
    }

    private async Task RefreshAsync()
    {
        while (await timer.WaitForNextTickAsync())
        {
            StateHasChanged();
        }
    }

    public async ValueTask DisposeAsync()
    {
        timer.Dispose();
        if (loop is not null)
        {
            await loop;
        }
    }
}
```

File: [`S01_Stats.razor`](code/Solutions/S01_Stats.razor).

</details>

## 2. 🟡 Last activity

**Task:** remember when the user last did something.

**Expected result:** the time changes after every click.

<details><summary>Hint</summary>

`CreateInboundActivityHandler` and a scoped registration of one instance under two types.

</details>

<details><summary>Solution</summary>

```csharp
using Microsoft.AspNetCore.Components.Server.Circuits;

namespace Solutions;

// Register as scoped, both as itself and as CircuitHandler: one instance per circuit.
public sealed class S02_LastActivity(TimeProvider time) : CircuitHandler
{
    public DateTimeOffset LastSeen { get; private set; } = time.GetUtcNow();

    public override Func<CircuitInboundActivityContext, Task> CreateInboundActivityHandler(
        Func<CircuitInboundActivityContext, Task> next) => context =>
    {
        LastSeen = time.GetUtcNow();
        return next(context);
    };
}
```

File: [`S02_LastActivity.cs`](code/Solutions/S02_LastActivity.cs).

</details>

## 3. 🟡 What survived the pause

**Task:** in your own component make one `[PersistentState]` property and one ordinary field, then call `Blazor.pauseCircuit()` and `Blazor.resumeCircuit()` in the console.

**Expected result:** the property keeps its value, the field is reset.

<details><summary>Hint</summary>

The property must be `public` with both accessors.

</details>

<details><summary>Solution</summary>

A ready variant is the `Ex01_Cart.razor` example: after the pause `persisted` is kept and `plain field` is 0.

</details>
