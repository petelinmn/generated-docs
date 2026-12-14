---
title: "Упражнения: жизненный цикл"
lang: ru
track: blazor
kind: module
doc: exercises
slug: 05-lifecycle
part: 1
tags: [blazor, component-lifecycle, async-await, disposal, rendering]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Упражнения: жизненный цикл

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Код решений лежит в [code/solutions/](code/Solutions/).

## 1. 🟡 Загрузчик с повтором

**Задача:** состояния «загрузка», «ошибка» с кнопкой повтора и «данные» через шаблон.

**Ожидаемый результат:** при `HttpRequestException` видно сообщение, после повтора — данные.

<details><summary>Подсказка</summary>

`@typeparam T`, один метод `LoadAsync` для инициализации и кнопки.

</details>

<details><summary>Решение</summary>

```razor
@typeparam T

@if (error is not null)
{
    <p class="error">@error</p>
    <button @onclick="LoadAsync">Retry</button>
}
else if (!loaded)
{
    <p class="loading">Loading...</p>
}
else
{
    @ChildContent(data!)
}

@code {
    [Parameter, EditorRequired] public Func<Task<T>> Load { get; set; } = default!;
    [Parameter, EditorRequired] public RenderFragment<T> ChildContent { get; set; } = default!;

    private T? data;
    private bool loaded;
    private string? error;

    protected override Task OnInitializedAsync() => LoadAsync();

    private async Task LoadAsync()
    {
        error = null;
        loaded = false;
        try
        {
            data = await Load();
            loaded = true;
        }
        catch (HttpRequestException ex)
        {
            error = ex.Message;
        }
    }
}
```

Файл: [`S01_Loader.razor`](code/Solutions/S01_Loader.razor).

</details>

## 2. 🟡 Обратный отсчёт

**Задача:** раз в секунду уменьшать число, на нуле вызвать событие и освободить таймер.

**Ожидаемый результат:** событие вызывается ровно один раз.

<details><summary>Подсказка</summary>

`TimeProvider.CreateTimer` и `InvokeAsync`.

</details>

<details><summary>Решение</summary>

```razor
@implements IDisposable
@inject TimeProvider Time

<p>@left</p>

@code {
    [Parameter] public int Seconds { get; set; } = 3;
    [Parameter] public EventCallback OnFinished { get; set; }

    private int left;
    private ITimer? timer;

    protected override void OnInitialized()
    {
        left = Seconds;
        var second = TimeSpan.FromSeconds(1);
        timer = Time.CreateTimer(_ => _ = InvokeAsync(TickAsync), null, second, second);
    }

    private async Task TickAsync()
    {
        if (left == 0)
        {
            return;
        }

        left--;
        StateHasChanged();
        if (left == 0)
        {
            timer?.Dispose();
            await OnFinished.InvokeAsync();
        }
    }

    public void Dispose() => timer?.Dispose();
}
```

Файл: [`S02_Countdown.razor`](code/Solutions/S02_Countdown.razor).

</details>

## 3. 🟢 Счётчик изменений

**Задача:** считать, сколько раз действительно изменился `Key`.

**Ожидаемый результат:** смена `Note` счётчик не увеличивает.

<details><summary>Подсказка</summary>

Запомните предыдущее значение в `OnParametersSet`.

</details>

<details><summary>Решение</summary>

```razor
<p>@Key: @changes</p>

@code {
    [Parameter, EditorRequired] public string Key { get; set; } = "";
    [Parameter] public string? Note { get; set; }

    private string? previous;
    private int changes;

    protected override void OnParametersSet()
    {
        if (previous is not null && previous != Key)
        {
            changes++;
        }
        previous = Key;
    }
}
```

Файл: [`S03_ChangeCounter.razor`](code/Solutions/S03_ChangeCounter.razor).

</details>

## 4. 🟢 Фокус при открытии

**Задача:** поставить фокус в поле после появления в DOM.

**Ожидаемый результат:** один вызов фокусировки.

<details><summary>Подсказка</summary>

`ElementReference` и `OnAfterRenderAsync`.

</details>

<details><summary>Решение</summary>

```razor
<input @ref="input" />

@code {
    private ElementReference input;

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            await input.FocusAsync();
        }
    }
}
```

Файл: [`S04_AutoFocus.razor`](code/Solutions/S04_AutoFocus.razor).

</details>
