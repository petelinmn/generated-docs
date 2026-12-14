---
title: "Exercises: data binding and events"
lang: en
track: blazor
kind: module
doc: exercises
slug: 03-data-binding-and-events
part: 1
tags: [blazor, data-binding, event-handling, event-callback, async-await]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Exercises: data binding and events

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers, they are also in [code/solutions/](code/Solutions/) with tests in [code/tests/](code/Tests/).

## 1. 🟢 A temperature converter

**Task:** two number fields, Celsius and Fahrenheit; changing one recalculates the other.

**Expected result:** `100` °C gives `212` °F, `-40` °F gives `-40` °C.

<details><summary>Hint</summary>

`@bind:get` and `@bind:set` on each field.

</details>

<details><summary>Solution</summary>

```razor
<input id="c" type="number" @bind:get="celsius" @bind:set="FromCelsius" />
<input id="f" type="number" @bind:get="fahrenheit" @bind:set="FromFahrenheit" />

@code {
    private double celsius;
    private double fahrenheit = 32;

    private void FromCelsius(double value) =>
        (celsius, fahrenheit) = (value, Math.Round(value * 9 / 5 + 32, 1));

    private void FromFahrenheit(double value) =>
        (fahrenheit, celsius) = (value, Math.Round((value - 32) * 5 / 9, 1));
}
```

File: [`S01_Temperature.razor`](code/Solutions/S01_Temperature.razor).

</details>

## 2. 🟡 A search box

**Task:** report the query to the parent on every input, only if it has at least `MinLength` characters after trimming.

**Expected result:** typing `ab`, then `" abc "` — the parent gets only `abc`.

<details><summary>Hint</summary>

`@bind:event="oninput"`, `@bind:after`, `EventCallback<string>`.

</details>

<details><summary>Solution</summary>

```razor
<input @bind="query" @bind:event="oninput" @bind:after="Report" />

@code {
    [Parameter] public int MinLength { get; set; } = 3;
    [Parameter] public EventCallback<string> OnSearch { get; set; }

    private string query = "";

    private Task Report()
    {
        var trimmed = query.Trim();
        return trimmed.Length >= MinLength ? OnSearch.InvokeAsync(trimmed) : Task.CompletedTask;
    }
}
```

File: [`S02_SearchBox.razor`](code/Solutions/S02_SearchBox.razor).

</details>

## 3. 🟡 Product quantity

**Task:** a number field that works with `@bind-Value` and clamps the value to `Min`..`Max`.

**Expected result:** typing `500` with `Max=10` passes `10` to the parent.

<details><summary>Hint</summary>

`@bind:get="Value"`, and in `set` — `Math.Clamp` and `ValueChanged`.

</details>

<details><summary>Solution</summary>

```razor
<input type="number" @bind:get="Value" @bind:set="Set" />

@code {
    [Parameter] public int Value { get; set; }
    [Parameter] public EventCallback<int> ValueChanged { get; set; }
    [Parameter] public int Min { get; set; }
    [Parameter] public int Max { get; set; } = 99;

    private Task Set(int next) => ValueChanged.InvokeAsync(Math.Clamp(next, Min, Max));
}
```

File: [`S03_Quantity.razor`](code/Solutions/S03_Quantity.razor).

</details>

## 4. 🔴 A button without double presses

**Task:** the button runs a `Func<Task>`; while the action runs it is disabled and a second call is impossible even if a click still arrives. After an error the button is available again.

**Expected result:** two clicks in a row — one call.

<details><summary>Hint</summary>

A flag, an early return and `try/finally`.

</details>

<details><summary>Solution</summary>

```razor
<button disabled="@busy" @onclick="Run">@(busy ? "Working..." : Text)</button>

@code {
    [Parameter] public string Text { get; set; } = "Go";
    [Parameter, EditorRequired] public Func<Task> Action { get; set; } = default!;

    private bool busy;

    private async Task Run()
    {
        // The DOM is updated after a delay, so a second click can arrive before the button is disabled.
        if (busy)
        {
            return;
        }

        busy = true;
        try
        {
            await Action();
        }
        finally
        {
            busy = false;
        }
    }
}
```

File: [`S04_BusyButton.razor`](code/Solutions/S04_BusyButton.razor).

</details>
