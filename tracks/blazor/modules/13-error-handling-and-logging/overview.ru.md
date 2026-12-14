---
title: "Blazor: ошибки и логирование"
lang: ru
track: blazor
kind: module
doc: overview
slug: 13-error-handling-and-logging
part: 2
levels: [1, 2, 3, 4, 5]
tags: [blazor, error-boundary, error-handling, logging, circuit, observability]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: ошибки и логирование

🌐 **Русский** · [English](overview.en.md)

## Коротко

В Blazor Server необработанное исключение в компоненте завершает circuit: страница перестаёт отвечать, пока её не перезагрузят. Поэтому ожидаемые ошибки обрабатывают в коде, неожиданные ограничивают границей ошибок (`ErrorBoundary`), а всё записывают в лог на сервере.

## Ключевые идеи

- `try`/`catch` — для ошибок, с которыми есть что делать: сервис недоступен, данные отклонены.
- `ErrorBoundary` заменяет только сломавшуюся часть страницы.
- Граница ловит ошибки потомков, но не компонента, в разметке которого она объявлена.
- Пользователь видит общее сообщение, подробности остаются в логе сервера.
- Ошибки фоновой работы передают компоненту через `DispatchExceptionAsync`.

## Минимальный пример

```razor
<ErrorBoundary>
    <ChildContent><SalesChart /></ChildContent>
    <ErrorContent>
        <p>The chart is unavailable</p>
    </ErrorContent>
</ErrorBoundary>
```

`SalesChart` здесь — любой ваш компонент.

## Когда применять, а когда нет

- ✅ Граница вокруг независимой части: виджета, графика, стороннего компонента.
- ✅ Граница в layout вокруг `@Body` как последняя линия для страницы.
- ❌ Граница вместо проверки входных данных.
- ❌ `catch (Exception)`, который молча проглатывает ошибку.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `try`/`catch`, `ErrorBoundary`, `ILogger` |
| [2. Продвинутая теория](advanced.ru.md) | область границы, фоновые ошибки, режимы рендеринга |
| [3. Экспертная теория](expert.ru.md) | circuit, метрики, подвохи |
| [4. Квиз](quiz.ru.md) и [упражнения](exercises.ru.md) | 10 вопросов и 3 задачи |
| [5. Запускаемые примеры](code/Examples/) | компоненты и [решения](code/Solutions/) |
| 6. Тесты | `/learn blazor 13 level 6` |

## Связанные материалы

- Пререквизиты: [05 · Жизненный цикл](../05-lifecycle/overview.ru.md), [08 · Режимы рендеринга](../08-render-modes/overview.ru.md)
- Дальше: [14 · Тестирование](../14-testing-bunit/overview.ru.md)
- [Исключения в C#](../../../csharp/modules/08-exceptions/overview.ru.md)
