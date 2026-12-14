---
title: "Упражнения: режимы отрисовки"
lang: ru
track: blazor
kind: module
doc: exercises
slug: 08-render-modes
part: 2
tags: [blazor, render-modes, prerendering, interactive-server, webassembly, static-ssr]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Упражнения: режимы отрисовки

🌐 **Русский** · [English](exercises.en.md)

> Код решений лежит в [code/solutions/](code/Solutions/).

## 1. 🟢 Безопасная кнопка

**Задача:** кнопка отключена и показывает `Loading...`, пока компонент не интерактивен.

**Ожидаемый результат:** при пререндеринге — `<button disabled>Loading...</button>`.

<details><summary>Подсказка</summary>

`RendererInfo.IsInteractive`.

</details>

<details><summary>Решение</summary>

```razor
<button disabled="@(!RendererInfo.IsInteractive)" @onclick="OnClick">
    @(RendererInfo.IsInteractive ? Text : "Loading...")
</button>

@code {
    [Parameter] public string Text { get; set; } = "Go";
    [Parameter] public EventCallback OnClick { get; set; }
}
```

Файл: [`S01_SafeButton.razor`](code/Solutions/S01_SafeButton.razor).

</details>

## 2. 🟡 Значок режима

**Задача:** описать текущий режим словами.

**Ожидаемый результат:** на статической странице — `static page`.

<details><summary>Подсказка</summary>

`RendererInfo` вместе с `AssignedRenderMode`.

</details>

<details><summary>Решение</summary>

```razor
<span class="badge">@Describe()</span>

@code {
    private string Describe() => (RendererInfo.Name, RendererInfo.IsInteractive) switch
    {
        ("Static", false) => AssignedRenderMode is null ? "static page" : "prerendering",
        ("Server", _) => "on the server",
        ("WebAssembly", _) => "in the browser",
        var (name, _) => name,
    };
}
```

Файл: [`S02_ModeBadge.razor`](code/Solutions/S02_ModeBadge.razor).

</details>

## 3. 🟢 Остров «лайк»

**Задача:** интерактивная кнопка, которую можно поставить на статическую страницу.

**Ожидаемый результат:** все параметры сериализуемы.

<details><summary>Подсказка</summary>

Только строки и числа, обработчик внутри.

</details>

<details><summary>Решение</summary>

```razor
<button @onclick="() => likes++">@Title: @likes</button>

@code {
    // Only serializable values, so the component can be placed on a static page with @rendermode.
    [Parameter] public string Title { get; set; } = "";
    [Parameter] public int Initial { get; set; }

    private int likes;

    protected override void OnInitialized() => likes = Initial;
}
```

Файл: [`S03_LikeIsland.razor`](code/Solutions/S03_LikeIsland.razor).

</details>
