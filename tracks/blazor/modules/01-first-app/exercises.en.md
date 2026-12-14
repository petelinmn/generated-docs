---
title: "Exercises: the first app and render modes"
lang: en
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

# Exercises: the first app and render modes

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers, they are also in [code/Solutions/](code/Solutions/) with tests in [code/Tests/](code/Tests/).

## 1. 🟢 A badge

**Task:** a `Badge` component with a required `Text` parameter and a `Kind` parameter (`info` by default).

**Expected result:** for `Text="New" Kind="warn"`:

```html
<span class="badge badge-warn">New</span>
```

<details><summary>Hint</summary>

`[Parameter, EditorRequired]`; an expression can be put inside an attribute value.

</details>

<details><summary>Solution</summary>

```razor
<span class="badge badge-@Kind">@Text</span>

@code {
    [Parameter, EditorRequired]
    public string Text { get; set; } = "";

    [Parameter]
    public string Kind { get; set; } = "info";
}
```

`EditorRequired` produces a compiler warning if the parameter is not set. File: [`S01_Badge.razor`](code/Solutions/S01_Badge.razor).

</details>

## 2. 🟢 An e-mail from a component

**Task:** get the HTML string of a welcome e-mail for a user name, without a web server.

**Expected result:** the name `<Ann>` gets into the HTML encoded: `<h1>Welcome, &lt;Ann&gt;</h1>`.

<details><summary>Hint</summary>

`HtmlRenderer` and `Dispatcher.InvokeAsync`.

</details>

<details><summary>Solution</summary>

```csharp
public static Task<string> WelcomeAsync(string name) =>
    Examples.Ex02_HtmlRendering.RenderAsync<S02_WelcomeEmail>(
        new Dictionary<string, object?> { [nameof(S02_WelcomeEmail.Name)] = name });
```

Razor does the encoding itself. Files: [`S02_Email.cs`](code/Solutions/S02_Email.cs), [`S02_WelcomeEmail.razor`](code/Solutions/S02_WelcomeEmail.razor).

</details>

## 3. 🟡 Which modes does a page ask for

**Task:** from the HTML of a server response return the list of interactive modes on the page.

**Expected result:** empty for `/static`, `server` for `/server`.

<details><summary>Hint</summary>

Look for the `<!--Blazor:{"type":"…` comments.

</details>

<details><summary>Solution</summary>

```csharp
[GeneratedRegex("""<!--Blazor:\{"type":"(?<type>\w+)""")]
private static partial Regex Marker();

public static string[] RenderModes(string html) =>
    [.. Marker().Matches(html).Select(m => m.Groups["type"].Value).Distinct()];
```

The markers are an internal format of the framework: fine for learning and debugging, not for production logic. File: [`S03_Markers.cs`](code/Solutions/S03_Markers.cs).

</details>

## 4. 🟡 A counter that waits for interactivity

**Task:** a component with a value, `-` and `+` buttons, and `Step` and `Min` parameters. While it is not interactive, show `Connecting...`. It must not go below `Min`.

**Expected result:** with `Step=5`, `Min=10`, after `+`, `+`, `-` the value is `15`.

<details><summary>Hint</summary>

`RendererInfo.IsInteractive` and a `disabled` attribute with a boolean expression.

</details>

<details><summary>Solution</summary>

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

In bUnit interactivity is set explicitly: `Renderer.SetRendererInfo(new RendererInfo("Server", true))`. File: [`S04_Stepper.razor`](code/Solutions/S04_Stepper.razor).

</details>
