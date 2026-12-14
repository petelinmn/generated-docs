---
title: "Blazor: жизненный цикл — базовая теория"
lang: ru
track: blazor
kind: module
doc: basics
slug: 05-lifecycle
part: 1
tags: [blazor, component-lifecycle, async-await, disposal, rendering]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: жизненный цикл — базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

**Пререквизиты:** [03 · Привязка данных и события](../03-data-binding-and-events/basics.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Загрузить данные, отреагировать на новый параметр, обратиться к DOM, остановить таймер — у каждого действия есть своё правильное место.

## Порядок вызовов

**Код:** [`Ex01_Lifecycle.razor`](code/Examples/Ex01_Lifecycle.razor)

```razor
@implements IDisposable

<p>@Value</p>

@code {
    [Parameter] public int Value { get; set; }
    [Parameter, EditorRequired] public List<string> Log { get; set; } = default!;
    [Parameter] public Func<Task>? Load { get; set; }

    public override Task SetParametersAsync(ParameterView parameters)
    {
        // Log is read from the view: the properties are not assigned yet.
        parameters.GetValueOrDefault<List<string>>(nameof(Log))?.Add("SetParametersAsync");
        return base.SetParametersAsync(parameters);
    }

    protected override void OnInitialized() => Log.Add("OnInitialized");

    protected override async Task OnInitializedAsync()
    {
        Log.Add("OnInitializedAsync start");
        if (Load is not null)
        {
            await Load();
        }
        Log.Add("OnInitializedAsync end");
    }

    protected override void OnParametersSet() => Log.Add($"OnParametersSet Value={Value}");

    protected override bool ShouldRender()
    {
        Log.Add("ShouldRender");
        return true;
    }

    protected override void OnAfterRender(bool firstRender) =>
        Log.Add($"OnAfterRender firstRender={firstRender}");

    public void Dispose() => Log.Add("Dispose");
}
```

Журнал при первой отрисовке, пока `Load` ещё не завершён:

```text
SetParametersAsync | OnInitialized | OnInitializedAsync start | OnAfterRender firstRender=True
```

После завершения `Load`:

```text
OnInitializedAsync end | OnParametersSet Value=1 | ShouldRender | OnAfterRender firstRender=False
```

Новое значение параметра:

```text
OnParametersSet Value=2 | ShouldRender | OnAfterRender firstRender=False
```

Обратите внимание: первая отрисовка случилась **раньше** `OnParametersSet`, а `ShouldRender` для неё не вызывался.

```mermaid
flowchart TD
    A[SetParametersAsync] --> B{first time?}
    B -->|yes| C[OnInitialized / Async] --> D[OnParametersSet / Async]
    B -->|no| D
    D --> E[render] --> F[OnAfterRender / Async]
    F -.->|removed| G[Dispose]
```

## Состояние загрузки

**Код:** [`Ex02_AsyncInit.razor`](code/Examples/Ex02_AsyncInit.razor)

```razor
@if (items is null)
{
    <p class="loading">Loading...</p>
}
else
{
    <ul>
        @foreach (var item in items)
        {
            <li @key="item">@item</li>
        }
    </ul>
}

@code {
    [Parameter, EditorRequired] public Func<Task<string[]>> Load { get; set; } = default!;

    private string[]? items;

    protected override async Task OnInitializedAsync() => items = await Load();
}
```

На первом незавершённом `await` Blazor отрисовывает компонент как есть. Поле ещё `null`, поэтому разметка обязана это учитывать, иначе получите `NullReferenceException`.

## Ошибки новичка

- ❌ Обращаться к данным в разметке без проверки на `null` → ✅ ветка «Loading».
- ❌ Загружать по параметру маршрута только в `OnInitialized` → ✅ при смене параметра компонент переиспользуется: `OnParametersSet`.
- ❌ `async void OnInitialized()` → ✅ `async Task OnInitializedAsync()`.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [C#: async/await](../../../csharp/modules/10-async-await/overview.ru.md)

## Источники

- [Component lifecycle](https://learn.microsoft.com/aspnet/core/blazor/components/lifecycle?view=aspnetcore-11.0)
