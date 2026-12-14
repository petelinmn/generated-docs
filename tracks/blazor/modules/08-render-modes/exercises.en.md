---
title: "Exercises: render modes"
lang: en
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

# Exercises: render modes

🌐 [Русский](exercises.ru.md) · **English**

> The solution code is in [code/solutions/](code/Solutions/).

## 1. 🟢 A safe button

**Task:** the button is disabled and shows `Loading...` while the component is not interactive.

**Expected result:** `<button disabled>Loading...</button>` during prerendering.

<details><summary>Hint</summary>

`RendererInfo.IsInteractive`.

</details>

<details><summary>Solution</summary>

```razor
<button disabled="@(!RendererInfo.IsInteractive)" @onclick="OnClick">
    @(RendererInfo.IsInteractive ? Text : "Loading...")
</button>

@code {
    [Parameter] public string Text { get; set; } = "Go";
    [Parameter] public EventCallback OnClick { get; set; }
}
```

File: [`S01_SafeButton.razor`](code/Solutions/S01_SafeButton.razor).

</details>

## 2. 🟡 A mode badge

**Task:** describe the current mode in words.

**Expected result:** `static page` on a static page.

<details><summary>Hint</summary>

`RendererInfo` together with `AssignedRenderMode`.

</details>

<details><summary>Solution</summary>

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

File: [`S02_ModeBadge.razor`](code/Solutions/S02_ModeBadge.razor).

</details>

## 3. 🟢 A "like" island

**Task:** an interactive button that can be placed on a static page.

**Expected result:** all parameters are serializable.

<details><summary>Hint</summary>

Only strings and numbers, the handler inside.

</details>

<details><summary>Solution</summary>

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

File: [`S03_LikeIsland.razor`](code/Solutions/S03_LikeIsland.razor).

</details>
