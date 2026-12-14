---
title: "Blazor: testing"
lang: en
track: blazor
kind: module
doc: overview
slug: 14-testing-bunit
part: 2
levels: [1, 2, 3, 4, 5]
tags: [blazor, testing, bunit, xunit, playwright, test-doubles]
versions: ".NET 11, bUnit 2.15.2, xUnit v3 4.0.4"
status: draft
updated: 2026-12-14
---

# Blazor: testing

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Blazor components are tested in two ways. bUnit renders a component in memory and lets you press buttons and read markup in milliseconds. An end-to-end test starts the whole application and drives a real browser.

## Key ideas

- A bUnit test: render, find an element, raise an event, check the result.
- Dependencies are replaced by fakes through `Services`.
- An asynchronous result is awaited with `WaitForAssertion`, not with pauses.
- JavaScript, authorization and heavy child components are replaced by test doubles.
- bUnit does not run a browser: CSS and JavaScript are checked by end-to-end tests.

## Minimal example

```csharp
public sealed class CounterTests : BunitContext
{
    [Fact]
    public void Click_increments_the_value()
    {
        var cut = Render<Counter>();

        cut.Find("button").Click();

        cut.Find("#count").MarkupMatches("<p id=\"count\">Count: 1</p>");
    }
}
```

## When to use it, and when not

- ✅ bUnit for states, events and markup branches.
- ✅ A few end-to-end tests for the main scenarios.
- ❌ Comparing the whole markup where one text matters.
- ❌ Testing through a component the business logic that can be moved into a class.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the first bUnit test |
| [2. Advanced](advanced.en.md) | services, asynchrony, doubles |
| [3. Expert](expert.en.md) | bUnit gotchas, end-to-end tests |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | 10 questions and 3 tasks |
| [5. Runnable examples](code/Examples/) | tests, run with `dotnet test`, and [solutions](code/Solutions/) |
| 6. Tests | `/learn blazor 14 level 6` |

## Related materials

- Prerequisites: [09 · DI and state](../09-dependency-injection-and-state/overview.en.md), [11 · JavaScript interop](../11-js-interop/overview.en.md)
- Next: [15 · Rendering performance](../15-rendering-performance/overview.en.md)
- [C#: unit testing](../../../csharp/modules/16-testing-unit/overview.en.md), [C#: integration testing](../../../csharp/modules/17-testing-integration/overview.en.md)
- [bUnit](../../libraries/bunit/overview.en.md)
