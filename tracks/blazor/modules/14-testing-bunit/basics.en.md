---
title: "Blazor: testing — basics"
lang: en
track: blazor
kind: module
doc: basics
slug: 14-testing-bunit
part: 2
tags: [blazor, testing, bunit, xunit, playwright, test-doubles]
versions: ".NET 11, bUnit 2.15.2, xUnit v3 4.0.4"
status: draft
updated: 2026-12-14
---

# Blazor: testing — basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

> Prerequisites: [components](../02-components-and-razor/basics.en.md), [C#: unit testing](../../../csharp/modules/16-testing-unit/basics.en.md).

## Why it matters

Without tests every change to a component is checked by hand: start the application, reach the page, click, look. bUnit does the same in code, without a server or a browser.

## The test project

You need a test framework (xUnit v3 here) and the `bunit` package. The example of this module is itself a test project: components and tests lie side by side and are run with `dotnet test` from the `code/` folder. In a real application components and tests live in separate projects.

## A component and the first test

**Code:** [`Counter.razor`](code/Examples/Counter.razor), [`Ex01_CounterTests.cs`](code/Examples/Ex01_CounterTests.cs)

```razor
<p id="count">Count: @count</p>
<button @onclick="Increment">+@Step</button>

@code {
    [Parameter] public int Step { get; set; } = 1;
    [Parameter] public EventCallback<int> Changed { get; set; }

    private int count;

    private async Task Increment()
    {
        count += Step;
        await Changed.InvokeAsync(count);
    }
}
```

```csharp
namespace Examples;

public sealed class Ex01_CounterTests : BunitContext
{
    [Fact]
    public void Click_increments_the_value()
    {
        var cut = Render<Counter>();

        cut.Find("button").Click();

        cut.Find("#count").MarkupMatches("<p id=\"count\">Count: 1</p>");
    }

    [Fact]
    public void Parameters_and_callbacks()
    {
        var reported = new List<int>();
        var cut = Render<Counter>(p => p
            .Add(c => c.Step, 5)
            .Add(c => c.Changed, value => reported.Add(value)));

        cut.Find("button").Click();
        cut.Find("button").Click();

        Assert.Equal([5, 10], reported);
    }

    [Fact]
    public void New_parameters_keep_the_state()
    {
        var cut = Render<Counter>();
        cut.Find("button").Click();

        cut.Render(p => p.Add(c => c.Step, 10));
        cut.Find("button").Click();

        Assert.Equal("Count: 11", cut.Find("#count").TextContent);
    }
}
```

What happens here:

1. The test class inherits `BunitContext`: it has DI, fake JavaScript and a renderer.
2. `Render<Counter>` renders the component; the result is usually called `cut` (component under test).
3. `Find` takes a CSS selector.
4. `Click()` calls the `@onclick` handler.
5. `MarkupMatches` compares markup by meaning: whitespace and attribute order do not matter.

## Parameters

Parameters are set in a strongly typed way: `p.Add(c => c.Step, 5)`. For an `EventCallback` pass an ordinary lambda. `cut.Render(…)` passes new parameters to an already rendered component, and its state is kept.

## Beginner mistakes

- Finding an element by text that changes with translation instead of by `id` or `data-testid`.
- Calling component methods directly instead of raising events.
- Putting `Thread.Sleep` while waiting for a result.
- Comparing the whole markup as a string.

## Related materials

- [Advanced](advanced.en.md)
- [C#: unit testing](../../../csharp/modules/16-testing-unit/overview.en.md)

## Sources

- [Test Razor components](https://learn.microsoft.com/aspnet/core/blazor/test?view=aspnetcore-11.0)
- [bUnit: writing tests](https://bunit.dev/docs/getting-started/writing-tests.html)
