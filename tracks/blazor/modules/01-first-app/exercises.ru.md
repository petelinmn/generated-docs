---
title: "Упражнения: первое приложение и режимы отрисовки"
lang: ru
track: blazor
kind: module
doc: exercises
slug: 01-first-app
part: 1
tags: [blazor, razor-components, render-modes, hosting-models, prerendering]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Упражнения: первое приложение и режимы отрисовки

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами, они же лежат в [code/Solutions/](code/Solutions/), тесты к ним — в [code/Tests/](code/Tests/).

## 1. 🟢 Значок

**Задача:** компонент `Badge` с обязательным параметром `Text` и параметром `Kind` (по умолчанию `info`).

**Ожидаемый результат:** для `Text="New" Kind="warn"`:

```html
<span class="badge badge-warn">New</span>
```

<details><summary>Подсказка</summary>

`[Parameter, EditorRequired]`, выражение можно вставить внутрь значения атрибута.

</details>

<details><summary>Решение</summary>

```razor
<span class="badge badge-@Kind">@Text</span>

@code {
    [Parameter, EditorRequired]
    public string Text { get; set; } = "";

    [Parameter]
    public string Kind { get; set; } = "info";
}
```

`EditorRequired` даёт предупреждение компилятора, если параметр не задан. Файл: [`S01_Badge.razor`](code/Solutions/S01_Badge.razor).

</details>

## 2. 🟢 Письмо из компонента

**Задача:** получить строку HTML приветственного письма по имени пользователя, без веб-сервера.

**Ожидаемый результат:** имя `<Ann>` попадает в HTML закодированным: `<h1>Welcome, &lt;Ann&gt;</h1>`.

<details><summary>Подсказка</summary>

`HtmlRenderer` и `Dispatcher.InvokeAsync`.

</details>

<details><summary>Решение</summary>

```csharp
public static Task<string> WelcomeAsync(string name) =>
    Examples.Ex02_HtmlRendering.RenderAsync<S02_WelcomeEmail>(
        new Dictionary<string, object?> { [nameof(S02_WelcomeEmail.Name)] = name });
```

Кодирование делает сам Razor. Файлы: [`S02_Email.cs`](code/Solutions/S02_Email.cs), [`S02_WelcomeEmail.razor`](code/Solutions/S02_WelcomeEmail.razor).

</details>

## 3. 🟡 Какие режимы просит страница

**Задача:** по HTML ответа сервера вернуть список интерактивных режимов на странице.

**Ожидаемый результат:** для `/static` — пусто, для `/server` — `server`.

<details><summary>Подсказка</summary>

Ищите комментарии `<!--Blazor:{"type":"…`.

</details>

<details><summary>Решение</summary>

```csharp
[GeneratedRegex("""<!--Blazor:\{"type":"(?<type>\w+)""")]
private static partial Regex Marker();

public static string[] RenderModes(string html) =>
    [.. Marker().Matches(html).Select(m => m.Groups["type"].Value).Distinct()];
```

Маркеры — внутренний формат фреймворка: годится для изучения и отладки, но не для рабочей логики. Файл: [`S03_Markers.cs`](code/Solutions/S03_Markers.cs).

</details>

## 4. 🟡 Счётчик, который ждёт интерактивности

**Задача:** компонент со значением, кнопками `-` и `+`, параметрами `Step` и `Min`. Пока он не интерактивен, показывать `Connecting...`. Ниже `Min` опуститься нельзя.

**Ожидаемый результат:** при `Step=5`, `Min=10` после `+`, `+`, `-` значение `15`.

<details><summary>Подсказка</summary>

`RendererInfo.IsInteractive` и атрибут `disabled` с булевым выражением.

</details>

<details><summary>Решение</summary>

```razor
@if (!RendererInfo.IsInteractive)
{
    <p id="loading">Connecting...</p>
}
else
{
    <button id="minus" disabled="@(value <= Min)" @onclick="() => value -= Step">-</button>
    <span id="value">@value</span>
    <button id="plus" @onclick="() => value += Step">+</button>
}

@code {
    [Parameter] public int Step { get; set; } = 1;
    [Parameter] public int Min { get; set; }

    private int value;

    protected override void OnInitialized() => value = Min;
}
```

В bUnit интерактивность задаётся явно: `Renderer.SetRendererInfo(new RendererInfo("Server", true))`. Файл: [`S04_Stepper.razor`](code/Solutions/S04_Stepper.razor).

</details>
