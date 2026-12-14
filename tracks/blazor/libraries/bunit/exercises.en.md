---
title: "Exercises: bUnit"
lang: en
track: blazor
kind: library
doc: exercises
slug: bunit
part: 2
tags: [blazor, bunit, testing, test-doubles, semantic-comparison]
versions: ".NET 11, bUnit 2.15.2, xUnit v3 4.0.4"
status: draft
updated: 2026-12-14
---

# Exercises: bUnit

🌐 [Русский](exercises.ru.md) · **English**

> The solution code is in [code/solutions/](code/Solutions/).

## 1. 🟢 Shared setup

**Task:** a base test class with a fixed clock and an allowed analytics call.

**Expected result:** subclasses get a ready environment.

<details><summary>Hint</summary>

Registrations in the constructor.

</details>

<details><summary>Solution</summary>

```csharp
using Microsoft.Extensions.DependencyInjection;

namespace Solutions;

public interface IClock
{
    DateTime Now { get; }
}

public sealed class FixedClock(DateTime now) : IClock
{
    public DateTime Now => now;
}

// Test classes inherit this instead of repeating the registrations.
public abstract class ShopContext : BunitContext
{
    protected ShopContext()
    {
        Services.AddSingleton<IClock>(new FixedClock(new DateTime(2026, 1, 2, 3, 4, 0)));
        JSInterop.SetupVoid("analytics.track", _ => true);
    }
}
```

File: [`S01_ShopContext.cs`](code/Solutions/S01_ShopContext.cs).

</details>

## 2. 🟡 Time and analytics

**Task:** check a header with a clock: the text and a single JavaScript call.

```razor
@inject IClock Clock
@inject IJSRuntime JS

<h1>@Clock.Now.ToString("yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture)</h1>

@code {
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await JS.InvokeVoidAsync("analytics.track", "header");
        }
    }
}
```

File: [`Header.razor`](code/Solutions/Header.razor).

**Expected result:** after a repeated render there is still one call.

<details><summary>Hint</summary>

`JSInterop.Invocations`.

</details>

<details><summary>Solution</summary>

```csharp
namespace Solutions;

public sealed class S02_HeaderTests : ShopContext
{
    [Fact]
    public void Shows_the_fixed_time()
    {
        var cut = Render<Header>();

        cut.MarkupMatches("<h1>2026-01-02 03:04</h1>");
    }

    [Fact]
    public void Tracks_the_view_once()
    {
        var cut = Render<Header>();
        cut.Render();

        var call = Assert.Single(JSInterop.Invocations, i => i.Identifier == "analytics.track");
        Assert.Equal("header", call.Arguments[0]);
    }
}
```

File: [`S02_HeaderTests.cs`](code/Solutions/S02_HeaderTests.cs).

</details>

## 3. 🟡 A random identifier

**Task:** compare the markup of a component with a generated `id`.

```razor
<span id="@id" class="badge">new</span>

@code {
    private readonly string id = $"b-{Guid.NewGuid():N}";
}
```

File: [`Badge.razor`](code/Solutions/Badge.razor).

**Expected result:** the test passes with any `id` value.

<details><summary>Hint</summary>

`id:ignore`.

</details>

<details><summary>Solution</summary>

```csharp
namespace Solutions;

public sealed class S03_DiffTests : BunitContext
{
    [Fact]
    public void A_generated_id_does_not_break_the_comparison()
    {
        var cut = Render<Badge>();

        cut.MarkupMatches("""<span id:ignore class="badge">new</span>""");
    }
}
```

File: [`S03_DiffTests.cs`](code/Solutions/S03_DiffTests.cs).

</details>
