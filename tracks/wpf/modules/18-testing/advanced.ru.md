---
title: "Тестирование: продвинутая теория"
lang: ru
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

# Тестирование: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Что ещё проверяют без окна

- **Компоновку:** вызвать `Measure` и `Arrange`, затем смотреть `ActualWidth`.
- **Шаблон:** `ApplyTemplate()` и `Template.FindName`.
- **Картинку:** `RenderTargetBitmap` и пиксели ([16 · Графика](../16-graphics-and-animation/advanced.ru.md)).
- **Утечку:** `WeakReference` и сборка мусора ([17 · Производительность](../17-performance/basics.ru.md)).
- **Команды:** `CanExecute` и `CanExecuteChanged`.

## Асинхронный код

Тест view model с `await` пишется как обычный `async Task`. Если view model использует `Dispatcher` напрямую, тесту нужен диспетчер; чтобы этого избежать, зависимость прячут за интерфейсом. `Sta.Run` из примера не годится для `async`-тел: `await` внутри вернётся только тогда, когда крутится цикл диспетчера (`Dispatcher.Run`).

## UI Automation

Тесты настоящего приложения ходят через UI Automation — тот же интерфейс, что и у экранных дикторов. Элементы находят по `AutomationProperties.AutomationId` (по умолчанию берётся `x:Name`). Библиотеки: FlaUI, Appium; есть и встроенный `System.Windows.Automation`.

```csharp
var button = window.FindFirst(TreeScope.Descendants,
    new PropertyCondition(AutomationElement.AutomationIdProperty, "Save"));
((InvokePattern)button.GetCurrentPattern(InvokePattern.Pattern)).Invoke();
```

> ⚠️ Проверить: варианты FlaUI и Appium названы по их документации и здесь не запускались.

Такие тесты медленные и требуют интерактивного рабочего стола, поэтому их держат немного и отдельно.

## Лучшие практики

- Сервисы (диалоги, время, сеть) — за интерфейсами.
- Культуру в тестах задавать явно.
- Слушатель ошибок привязки добавить во все тесты видов.

## Частые ошибки

- ❌ Один STA-поток на все тесты с общими элементами.
- ❌ Ожидание фиксированной паузой в UI-тесте.
- ❌ Сравнение локализованных строк.

## Сравнение с другими треками

Тот же расклад в вебе: логика — модульными тестами, компоненты — [bUnit в Blazor](../../../blazor/overview.ru.md) или Testing Library в [React](../../../react/overview.ru.md), сценарии — браузером.

## Связанные материалы

- [12 · Проверка ввода](../12-validation/advanced.ru.md)

## Источники

- [UI Automation overview](https://learn.microsoft.com/en-us/dotnet/framework/ui-automation/ui-automation-overview)
- [AutomationProperties.AutomationId](https://learn.microsoft.com/en-us/dotnet/api/system.windows.automation.automationproperties.automationid)
