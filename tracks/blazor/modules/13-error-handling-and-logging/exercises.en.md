---
title: "Exercises: error handling and logging"
lang: en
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

# Exercises: error handling and logging

🌐 [Русский](exercises.ru.md) · **English**

> The solution code is in [code/solutions/](code/Solutions/).

## 1. 🟢 A section that recovers by itself

**Task:** a wrapper component with a `Key` parameter. An error inside shows "This section is unavailable", and changing `Key` brings the content back.

**Expected result:** after switching from `a` to `b` the button is visible again.

<details><summary>Hint</summary>

Remember the previous value and call `Recover()` in `OnParametersSet`.

</details>

<details><summary>Solution</summary>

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

File: [`S01_Section.razor`](code/Solutions/S01_Section.razor).

</details>

## 2. 🟡 A button with a clear refusal

**Task:** a button runs the action passed to it. `HttpRequestException` becomes a message and a warning in the log, other exceptions are not caught.

**Expected result:** when the service is down the text "The service is unavailable, try later" is visible.

<details><summary>Hint</summary>

Name a specific type in `catch`.

</details>

<details><summary>Solution</summary>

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

File: [`S02_TryButton.razor`](code/Solutions/S02_TryButton.razor).

</details>

## 3. 🟡 An error code for the user

**Task:** a method logs the exception and returns a short code that can be shown on screen.

**Expected result:** an eight-character code is both on screen and in the log record.

<details><summary>Hint</summary>

Use part of a `Guid` and pass it as a template parameter.

</details>

<details><summary>Solution</summary>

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

File: [`ErrorReport.cs`](code/Solutions/ErrorReport.cs).

</details>
