---
title: "Blazor: ошибки и логирование — базовая теория"
lang: ru
track: blazor
kind: module
doc: basics
slug: 13-error-handling-and-logging
part: 2
tags: [blazor, error-boundary, error-handling, logging, circuit, observability]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: ошибки и логирование — базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

> Пререквизиты: [жизненный цикл компонента](../05-lifecycle/basics.ru.md), [внедрение зависимостей](../09-dependency-injection-and-state/basics.ru.md).

## Зачем это нужно

Без обработки одна ошибка в кнопке экспорта останавливает всю страницу. Внизу появляется полоса с надписью об ошибке и ссылкой «Reload», остальные кнопки больше не реагируют, а несохранённое состояние теряется.

## Ожидаемые ошибки: try и catch

Если ошибку можно предвидеть и объяснить пользователю, её обрабатывают на месте:

```razor
@inject ILogger<S02_TryButton> Logger

<button @onclick="RunAsync">run</button>
<p id="message">@message</p>

@code {
    [Parameter, EditorRequired] public Func<Task> Action { get; set; } = default!;

    private string message = "";

    private async Task RunAsync()
    {
        message = "";
        try
        {
            await Action();
            message = "done";
        }
        catch (HttpRequestException ex)
        {
            Logger.LogWarning(ex, "The service is unavailable");
            message = "The service is unavailable, try later";
        }
    }
}
```

Файл: [`S02_TryButton.razor`](code/Solutions/S02_TryButton.razor).

Здесь перехватывается только `HttpRequestException`. Ошибка программиста (например, `NullReferenceException`) не маскируется под «сервис недоступен».

## Неожиданные ошибки: ErrorBoundary

`ErrorBoundary` — встроенный компонент. Пока всё хорошо, он показывает `ChildContent`; после исключения в потомке — `ErrorContent`. Вот компонент, который падает по кнопке:

**Код:** [`Ex01_Broken.razor`](code/Examples/Ex01_Broken.razor)

```razor
<button class="throw" @onclick="Throw">break (@Name)</button>

@code {
    [Parameter] public string Name { get; set; } = "widget";

    private void Throw() => throw new InvalidOperationException($"{Name} failed");
}
```

И граница вокруг него:

**Код:** [`Ex01_Boundary.razor`](code/Examples/Ex01_Boundary.razor)

```razor
<p>The rest of the page</p>

<ErrorBoundary @ref="boundary">
    <ChildContent>
        <Ex01_Broken />
    </ChildContent>
    <ErrorContent Context="exception">
        <p class="error">@exception.Message</p>
        <button id="retry" @onclick="() => boundary!.Recover()">retry</button>
    </ErrorContent>
</ErrorBoundary>

@code {
    private ErrorBoundary? boundary;
}
```

После нажатия вместо кнопки появляется `widget failed`, а абзац «The rest of the page» остаётся. `Recover()` сбрасывает ошибку и заново показывает `ChildContent`. Сообщение исключения выведено только для наглядности: в настоящем приложении показывайте общий текст.

## Логирование

`ILogger<T>` внедряется так же, как в остальном ASP.NET Core:

```razor
@inject ILogger<Checkout> Logger

@code {
    private void Fail(Exception ex) => Logger.LogError(ex, "Payment failed for order {OrderId}", 42);
}
```

- Исключение передают первым аргументом, а не склеивают с текстом: тогда сохраняется стек.
- Значения передают параметрами шаблона (`{OrderId}`), а не интерполяцией строки.
- При Interactive Server и static SSR записи попадают в лог сервера, при WebAssembly — в консоль браузера.

## Полоса `blazor-error-ui`

Элемент `<div id="blazor-error-ui">` из шаблона проекта скрыт стилями и показывается, когда происходит необработанная ошибка. Это не обработка ошибки, а уведомление о том, что её не обработали. Текст и вид элемента можно менять.

## Ошибки новичка

- Ждать, что после необработанного исключения страница продолжит работать.
- Писать `catch { }` без лога.
- Показывать пользователю `ex.ToString()`.
- Убрать `blazor-error-ui` или его стили из layout: полоса станет видна всегда или не появится вовсе.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Исключения в C#](../../../csharp/modules/08-exceptions/overview.ru.md)

## Источники

- [Handle errors](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/handle-errors?view=aspnetcore-11.0)
- [Logging](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/logging?view=aspnetcore-11.0)
