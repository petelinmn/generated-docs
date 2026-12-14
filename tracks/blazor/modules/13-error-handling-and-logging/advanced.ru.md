---
title: "Blazor: ошибки и логирование — продвинутая теория"
lang: ru
track: blazor
kind: module
doc: advanced
slug: 13-error-handling-and-logging
part: 2
tags: [blazor, error-boundary, error-handling, logging, circuit, observability]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: ошибки и логирование — продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Область действия границы

Граница ловит исключения компонентов, которые находятся внутри неё. Код компонента, в разметке которого она написана, внутри неё не находится:

**Код:** [`Ex02_Scope.razor`](code/Examples/Ex02_Scope.razor)

```razor
<ErrorBoundary>
    <ChildContent>
        <button id="own" @onclick="Fail">handler of the parent</button>
    </ChildContent>
    <ErrorContent>
        <p class="error">caught</p>
    </ErrorContent>
</ErrorBoundary>

@code {
    // The handler belongs to Ex02_Scope, which is outside the boundary.
    private void Fail() => throw new InvalidOperationException("parent failed");
}
```

Кнопка нарисована внутри границы, но обработчик `Fail` принадлежит `Ex02_Scope`. Исключение проходит мимо `ErrorContent` и завершает circuit.

## Своя граница с логированием

`ErrorBoundary` можно унаследовать и переопределить `OnErrorAsync`:

**Код:** [`Ex03_LoggingBoundary.cs`](code/Examples/Ex03_LoggingBoundary.cs)

```csharp
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Logging;

namespace Examples;

public sealed partial class Ex03_LoggingBoundary : ErrorBoundary
{
    [Inject] private ILogger<Ex03_LoggingBoundary> Logger { get; set; } = default!;

    [Parameter] public string Area { get; set; } = "page";

    protected override Task OnErrorAsync(Exception exception)
    {
        LogFailure(Logger, exception, Area);
        return Task.CompletedTask;
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "UI failure in {Area}")]
    private static partial void LogFailure(ILogger logger, Exception exception, string area);
}
```

Атрибут `LoggerMessage` генерирует метод записи в лог на этапе компиляции: без разбора шаблона и упаковки значений при каждом вызове.

## Сброс ошибки при навигации

Граница в layout остаётся тем же экземпляром при переходе между страницами, поэтому показанная ошибка не исчезает. Её сбрасывают в `OnParametersSet`:

```razor
<ErrorBoundary @ref="boundary">
    @Body
</ErrorBoundary>

@code {
    private ErrorBoundary? boundary;

    protected override void OnParametersSet() => boundary?.Recover();
}
```

Вызывать `Recover()` из разметки нельзя: если причина ошибки не устранена, получится бесконечный цикл.

## Фоновая работа

Задачу, которую никто не ждёт (`_ = RunAsync()`), Blazor не видит: её исключение не дойдёт ни до границы, ни до обычной обработки. Метод `DispatchExceptionAsync` передаёт его компоненту:

**Код:** [`Ex04_Background.razor`](code/Examples/Ex04_Background.razor), [`Ex04_Host.razor`](code/Examples/Ex04_Host.razor)

```razor
<button id="start" @onclick="Start">start</button>

@code {
    [Parameter, EditorRequired] public Func<Task> Work { get; set; } = default!;

    private void Start() => _ = RunAsync();

    private async Task RunAsync()
    {
        try
        {
            await Work();
        }
        catch (Exception ex)
        {
            // As if it happened in a lifecycle method: boundaries and logging see it.
            await DispatchExceptionAsync(ex);
        }
    }
}
```

```razor
<ErrorBoundary>
    <ChildContent>
        <Ex04_Background Work="Work" />
    </ChildContent>
    <ErrorContent Context="exception">
        <p class="error">@exception.Message</p>
    </ErrorContent>
</ErrorBoundary>

@code {
    [Parameter, EditorRequired] public Func<Task> Work { get; set; } = default!;
}
```

Так же поступают в обработчиках таймеров и событий обычных .NET-объектов.

## Режимы рендеринга

| Где стоит граница | Что она ловит |
|---|---|
| на static SSR странице или layout | ошибки статического рендеринга |
| внутри интерактивного компонента | ошибки интерактивных потомков, включая обработчики событий |

Граница на статической странице вокруг интерактивного «острова» не поймает ошибку его кнопки: после prerendering этой границы в circuit уже нет. `MainLayout` нельзя сделать интерактивным через `@rendermode` — его параметр `Body` не сериализуется. Для глобальной интерактивности режим задают на `Routes` и `HeadOutlet`.

Ошибки static SSR обрабатывает обычный конвейер ASP.NET Core — `UseExceptionHandler`.

## JavaScript и диспетчер

- Сбой вызова JavaScript из .NET приходит как `JSException`; его перехватывают через `try`/`catch`.
- Исключение из метода `[JSInvokable]` не завершает circuit: JavaScript получает отклонённый Promise.
- Вызов `StateHasChanged` из чужого потока даёт `InvalidOperationException`; используйте `InvokeAsync`.

## Лучшие практики

- Границы ставьте вокруг независимых частей, а не вокруг каждого элемента.
- В сообщении пользователю давайте код ошибки, по которому её можно найти в логе (см. [упражнение 3](exercises.ru.md)).
- Отмену (`OperationCanceledException` после `Dispose`) не считайте ошибкой.
- Не включайте подробные ошибки (`DetailedErrors`) на сервере, доступном из интернета.

## Частые ошибки

- Граница в том же компоненте, где обработчик.
- `async void` вместо `async Task`: исключение уходит мимо Blazor.
- Забытый `DispatchExceptionAsync` у таймера.
- Ошибка в `ErrorContent`: заменять уже нечем.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [Жизненный цикл: фоновые обновления](../05-lifecycle/advanced.ru.md)

## Источники

- [Handle errors](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/handle-errors?view=aspnetcore-11.0)
- [Synchronization context](https://learn.microsoft.com/aspnet/core/blazor/components/synchronization-context?view=aspnetcore-11.0)
