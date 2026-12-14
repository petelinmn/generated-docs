---
title: "Упражнения: ошибки и логирование"
lang: ru
track: blazor
kind: module
doc: exercises
slug: 13-error-handling-and-logging
part: 2
tags: [blazor, error-boundary, error-handling, logging, circuit, observability]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Упражнения: ошибки и логирование

🌐 **Русский** · [English](exercises.en.md)

> Код решений лежит в [code/solutions/](code/Solutions/).

## 1. 🟢 Раздел, который восстанавливается сам

**Задача:** компонент-обёртка с параметром `Key`. Ошибка внутри показывает «This section is unavailable», а смена `Key` возвращает содержимое.

**Ожидаемый результат:** после перехода с `a` на `b` кнопка снова видна.

<details><summary>Подсказка</summary>

Запомните предыдущее значение и вызовите `Recover()` в `OnParametersSet`.

</details>

<details><summary>Решение</summary>

```razor
<ErrorBoundary @ref="boundary">
    <ChildContent>@ChildContent</ChildContent>
    <ErrorContent>
        <p class="error">This section is unavailable</p>
    </ErrorContent>
</ErrorBoundary>

@code {
    [Parameter, EditorRequired] public string Key { get; set; } = "";
    [Parameter] public RenderFragment? ChildContent { get; set; }

    private ErrorBoundary? boundary;
    private string? shownKey;

    protected override void OnParametersSet()
    {
        if (shownKey is not null && shownKey != Key)
        {
            boundary?.Recover();
        }
        shownKey = Key;
    }
}
```

Файл: [`S01_Section.razor`](code/Solutions/S01_Section.razor).

</details>

## 2. 🟡 Кнопка с понятным отказом

**Задача:** кнопка выполняет переданное действие. `HttpRequestException` превращается в сообщение и предупреждение в логе, остальные исключения не перехватываются.

**Ожидаемый результат:** при недоступном сервисе виден текст «The service is unavailable, try later».

<details><summary>Подсказка</summary>

Укажите в `catch` конкретный тип.

</details>

<details><summary>Решение</summary>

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

</details>

## 3. 🟡 Код ошибки для пользователя

**Задача:** метод записывает исключение в лог и возвращает короткий код, который можно показать на экране.

**Ожидаемый результат:** код из восьми символов есть и на экране, и в записи лога.

<details><summary>Подсказка</summary>

Используйте часть `Guid` и передайте её параметром шаблона.

</details>

<details><summary>Решение</summary>

```csharp
using Microsoft.Extensions.Logging;

namespace Solutions;

public static class ErrorReport
{
    public static string Log(ILogger logger, Exception exception)
    {
        var code = Guid.NewGuid().ToString("N")[..8];
        logger.LogError(exception, "Failure {ErrorCode}", code);
        return code;
    }
}
```

Файл: [`ErrorReport.cs`](code/Solutions/ErrorReport.cs).

</details>
