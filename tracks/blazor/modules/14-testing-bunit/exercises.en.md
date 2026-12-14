---
title: "Exercises: testing Blazor"
lang: en
track: blazor
kind: module
doc: exercises
slug: 14-testing-bunit
part: 2
tags: [blazor, testing, bunit, xunit, playwright, test-doubles]
versions: ".NET 11, bUnit 2.15.2, xUnit v3 4.0.4"
status: draft
updated: 2026-12-14
---

# Exercises: testing Blazor

🌐 [Русский](exercises.ru.md) · **English**

> The solution code is in [code/solutions/](code/Solutions/).

## 1. 🟢 A todo list

**Task:** write tests for a component with a field and an "add" button.

```razor
<input @bind="text" />
<button @onclick="Add" disabled="@string.IsNullOrWhiteSpace(text)">add</button>
<ul>
    @foreach (var item in items)
    {
        <li>@item</li>
    }
</ul>

@code {
    private readonly List<string> items = [];
    private string text = "";

    private void Add()
    {
        items.Add(text.Trim());
        text = "";
    }
}
```

File: [`TodoList.razor`](code/Solutions/TodoList.razor).

**Expected result:** the test checks adding the trimmed text, clearing the field and the disabled button for a blank string.

<details><summary>Hint</summary>

`Change` sets the `@bind` value; check for `disabled` with `HasAttribute`.

</details>

<details><summary>Solution</summary>

```csharp
namespace Solutions;

public sealed class S01_TodoTests : BunitContext
{
    [Fact]
    public void Adds_a_trimmed_item_and_clears_the_input()
    {
        var cut = Render<TodoList>();

        cut.Find("input").Change("  milk  ");
        cut.Find("button").Click();

        Assert.Equal("milk", cut.Find("li").TextContent);
        Assert.Equal("", cut.Find("input").GetAttribute("value"));
    }

    [Fact]
    public void The_button_is_disabled_for_blank_text()
    {
        var cut = Render<TodoList>();

        cut.Find("input").Change("   ");

        Assert.True(cut.Find("button").HasAttribute("disabled"));
    }
}
```

File: [`S01_TodoTests.cs`](code/Solutions/S01_TodoTests.cs).

</details>

## 2. 🟡 A debounce without waiting

**Task:** check a search field that reports the value 300 ms after the last input.

```razor
@implements IDisposable
@inject TimeProvider Time

<input @oninput="OnInput" />

@code {
    [Parameter] public EventCallback<string> Search { get; set; }

    private CancellationTokenSource? pending;

    private async Task OnInput(ChangeEventArgs e)
    {
        pending?.Cancel();
        pending = new CancellationTokenSource();
        var token = pending.Token;
        try
        {
            await Task.Delay(TimeSpan.FromMilliseconds(300), Time, token);
        }
        catch (OperationCanceledException)
        {
            return;
        }
        await Search.InvokeAsync(e.Value?.ToString() ?? "");
    }

    public void Dispose() => pending?.Cancel();
}
```

File: [`SearchBox.razor`](code/Solutions/SearchBox.razor).

**Expected result:** after two inputs in a row only the second value is reported, and the test does not wait for real time.

<details><summary>Hint</summary>

The `Microsoft.Extensions.TimeProvider.Testing` package provides `FakeTimeProvider` with an `Advance` method.

</details>

<details><summary>Solution</summary>

```csharp
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;

namespace Solutions;

public sealed class S02_SearchTests : BunitContext
{
    [Fact]
    public void Only_the_last_input_is_reported_after_a_pause()
    {
        var time = new FakeTimeProvider();
        Services.AddSingleton<TimeProvider>(time);
        var searched = new List<string>();
        var cut = Render<SearchBox>(p => p.Add(c => c.Search, value => searched.Add(value)));

        cut.Find("input").Input("te");
        time.Advance(TimeSpan.FromMilliseconds(200));
        cut.Find("input").Input("tea");
        time.Advance(TimeSpan.FromMilliseconds(299));
        Assert.Empty(searched);

        time.Advance(TimeSpan.FromMilliseconds(1));

        cut.WaitForAssertion(() => Assert.Equal(["tea"], searched));
    }
}
```

File: [`S02_SearchTests.cs`](code/Solutions/S02_SearchTests.cs).

</details>

## 3. 🟢 The order of items

**Task:** add two entries and check that they appear in the order of adding.

**Expected result:** the list `milk`, `bread`.

<details><summary>Hint</summary>

Call `FindAll` after all changes.

</details>

<details><summary>Solution</summary>

```csharp
namespace Solutions;

public sealed class S03_TodoOrderTests : BunitContext
{
    [Fact]
    public void Items_appear_in_the_order_of_adding()
    {
        var cut = Render<TodoList>();

        foreach (var text in new[] { "milk", "bread" })
        {
            cut.Find("input").Change(text);
            cut.Find("button").Click();
        }

        // FindAll is a snapshot, so it is called after all changes.
        var items = cut.FindAll("li").Select(li => li.TextContent);
        Assert.Equal(["milk", "bread"], items);
    }
}
```

File: [`S03_TodoOrderTests.cs`](code/Solutions/S03_TodoOrderTests.cs).

</details>
