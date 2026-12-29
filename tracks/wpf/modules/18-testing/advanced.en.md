---
title: "Testing: advanced"
lang: en
track: wpf
kind: module
doc: advanced
slug: 18-testing
part: 3
tags: [wpf, unit-testing, xunit, sta, ui-automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Testing: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## What else is checked without a window

- **Layout:** call `Measure` and `Arrange`, then look at `ActualWidth`.
- **A template:** `ApplyTemplate()` and `Template.FindName`.
- **Drawing:** `RenderTargetBitmap` and pixels ([16 · Graphics](../16-graphics-and-animation/advanced.en.md)).
- **A leak:** a `WeakReference` and a garbage collection ([17 · Performance](../17-performance/basics.en.md)).
- **Commands:** `CanExecute` and `CanExecuteChanged`.

## Asynchronous code

A view model test with `await` is an ordinary `async Task`. If a view model uses `Dispatcher` directly, the test needs a dispatcher; to avoid that, hide the dependency behind an interface. The `Sta.Run` helper above does not suit `async` bodies: an `await` inside resumes only while a dispatcher loop runs (`Dispatcher.Run`).

## UI Automation

Tests of the real application go through UI Automation — the same interface screen readers use. Elements are found by `AutomationProperties.AutomationId` (`x:Name` by default). Libraries: FlaUI, Appium; the built-in `System.Windows.Automation` exists too.

```csharp
var button = window.FindFirst(TreeScope.Descendants,
    new PropertyCondition(AutomationElement.AutomationIdProperty, "Save"));
((InvokePattern)button.GetCurrentPattern(InvokePattern.Pattern)).Invoke();
```

> ⚠️ Проверить: the FlaUI and Appium options are listed from their documentation and were not run here.

Such tests are slow and need an interactive desktop, so keep them few and separate.

## Best practices

- Services (dialogs, time, network) behind interfaces.
- Set the culture explicitly in tests.
- Add the binding error listener to all view tests.

## Common mistakes

- ❌ One STA thread shared by all tests with shared elements.
- ❌ Fixed sleeps in a UI test.
- ❌ Comparing localized strings.

## Comparison with other tracks

The web has the same split: logic in unit tests, components with [bUnit in Blazor](../../../blazor/overview.en.md) or Testing Library in [React](../../../react/overview.en.md), scenarios in a browser.

## Related materials

- [12 · Validation](../12-validation/advanced.en.md)

## Sources

- [UI Automation overview](https://learn.microsoft.com/en-us/dotnet/framework/ui-automation/ui-automation-overview)
- [AutomationProperties.AutomationId](https://learn.microsoft.com/en-us/dotnet/api/system.windows.automation.automationproperties.automationid)
