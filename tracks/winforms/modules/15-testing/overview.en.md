---
title: "Testing"
lang: en
track: winforms
kind: module
doc: overview
slug: 15-testing
part: 3
levels: [1, 2, 3, 4]
tags: [winforms, testing, xunit, sta, ui-automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Testing

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Most logic is checked without windows, through a presenter or view model. Controls are checked on an STA thread by creating a form right in the test. End-to-end scenarios are driven with UI Automation.

## Key ideas

- The less logic in a form, the easier the tests.
- Controls need an STA thread.
- Some behavior appears only on a shown form.
- Async tests need a message loop.
- UI-driven tests are slow and fragile — keep few.

## Minimal example

```csharp
var view = new FakeView { Customer = "" };
var presenter = new OrderPresenter(view);
view.Save();
Assert.Equal("Enter a name", view.Error);
```

## When to use and when not

- ✅ Rules and state-to-view wiring.
- ❌ Tests of pixel placement.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | testing presenters and controls on STA |
| [2. Advanced](advanced.en.md) | async tests with a message loop, accessibility |
| [3. Expert](expert.en.md) | test levels, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn winforms 15-testing level 5` |
| 6. Tests | not generated yet — `/learn winforms 15-testing level 6` |

## Related materials

- Prerequisites: [14 · Application architecture](../14-application-architecture/overview.en.md)
- Next: [16 · Performance and resources](../16-performance-and-resources/overview.en.md)
