---
title: "bUnit: a library for component tests"
lang: en
track: blazor
kind: library
doc: overview
slug: bunit
part: 2
levels: [1, 2, 3, 4, 5]
tags: [blazor, bunit, testing, test-doubles, semantic-comparison]
versions: ".NET 11, bUnit 2.15.2, xUnit v3 4.0.4"
status: draft
updated: 2026-12-14
---

# bUnit: a library for component tests

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

bUnit renders Blazor components in the test process and gives tools for search, events, markup comparison and replacing the environment. The introduction to testing is in [module 14](../../modules/14-testing-bunit/overview.en.md); here is the library itself in more detail.

## Key ideas

- Works with any test framework.
- `BunitContext` is an isolated "mini host" with DI, a renderer and fake JavaScript.
- Markup is compared by meaning; differences can be ignored selectively.
- A test can be written in Razor syntax.
- The environment is replaceable: authorization, navigation, persisted state, render mode.

## Minimal example

```csharp
public sealed class GreetingTests : BunitContext
{
    [Fact]
    public void Greets() => Render<Greeting>(p => p.Add(c => c.Name, "Ann"))
        .MarkupMatches("<p>Hello, Ann</p>");
}
```

`Greeting` here is your component with a `Name` parameter.

## When to use it, and when not

- ✅ Behaviour and markup of components.
- ✅ A quick check of branches that are hard to reproduce in a browser.
- ❌ Styles, layout, real JavaScript.
- ❌ Logic that is easier to check with an ordinary class test.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | installation, cascades, templates, Razor tests |
| [2. Advanced](advanced.en.md) | HTTP, persisted state |
| [3. Expert](expert.en.md) | reference, gotchas |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | 10 questions and 3 tasks |
| [5. Runnable examples](code/Examples/) | tests (`dotnet test`) and [solutions](code/Solutions/) |
| 6. Tests | `/learn blazor bunit level 6` |

## Related materials

- [14 · Testing](../../modules/14-testing-bunit/overview.en.md)
- [C#: unit testing](../../../csharp/modules/16-testing-unit/overview.en.md)
