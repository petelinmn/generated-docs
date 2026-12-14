---
title: "bUnit — basics"
lang: en
track: blazor
kind: library
doc: basics
slug: bunit
part: 2
tags: [blazor, bunit, testing, test-doubles, semantic-comparison]
versions: ".NET 11, bUnit 2.15.2, xUnit v3 4.0.4"
status: draft
updated: 2026-12-14
---

# bUnit — basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

> Prerequisites: [testing Blazor](../../modules/14-testing-bunit/basics.en.md).

## Why it matters

A component is not just a method: it has parameters, cascades, templates and a lifecycle. bUnit gives all of that in a test without a browser.

## Installation

```bash
dotnet add package bunit
```

The test project needs `Microsoft.NET.Sdk.Razor` if tests are written in `.razor` files.

## Cascades and templates

**Code:** [`PriceList.razor`](code/Examples/PriceList.razor), [`Ex01_TemplateTests.cs`](code/Examples/Ex01_TemplateTests.cs)

```razor
<ul class="@Theme">
    @foreach (var item in Items)
    {
        <li>@Row(item)</li>
    }
</ul>

@code {
    [CascadingParameter] public string Theme { get; set; } = "light";
    [Parameter, EditorRequired] public IReadOnlyList<decimal> Items { get; set; } = [];
    [Parameter, EditorRequired] public RenderFragment<decimal> Row { get; set; } = default!;
}
```

```csharp
namespace Examples;

public sealed class Ex01_TemplateTests : BunitContext
{
    [Fact]
    public void Renders_the_template_with_the_cascaded_theme()
    {
        var cut = Render<PriceList>(p => p
            .AddCascadingValue("dark")
            .Add(c => c.Items, [1m, 2m])
            .Add(c => c.Row, price => $"<b>{price} EUR</b>"));

        cut.MarkupMatches("""
            <ul class="dark">
              <li><b>1 EUR</b></li>
              <li><b>2 EUR</b></li>
            </ul>
            """);
    }
}
```

`AddCascadingValue` replaces a `CascadingValue` higher in the tree, and for `RenderFragment<T>` you can pass a function that returns markup.

## A test in Razor syntax

**Code:** [`Ex02_RazorTests.razor`](code/Examples/Ex02_RazorTests.razor)

```razor
@inherits BunitContext

@code {
    [Fact]
    public void Markup_is_written_as_in_the_application()
    {
        var cut = Render(@<CascadingValue Value="@("dark")">
                              <PriceList Items="new[] { 5m }">
                                  <Row Context="price"><i>@price</i></Row>
                              </PriceList>
                          </CascadingValue>);

        cut.MarkupMatches(@<ul class="dark"><li><i>5</i></li></ul>);
    }
}
```

The markup here is the same as in the application: nested components, cascades and the expected result read without strings and builders.

## Beginner mistakes

- Comparing markup with `Assert.Equal` of strings instead of `MarkupMatches`.
- Forgetting a required parameter and getting an unclear rendering error.
- Writing `.razor` tests in a project with `Microsoft.NET.Sdk`.

## Related materials

- [Advanced](advanced.en.md)

## Sources

- [Writing tests](https://bunit.dev/docs/getting-started/writing-tests.html)
- [Passing parameters](https://bunit.dev/docs/providing-input/passing-parameters-to-components.html)
