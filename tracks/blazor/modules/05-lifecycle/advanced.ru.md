---
title: "Blazor: жизненный цикл — продвинутая теория"
lang: ru
track: blazor
kind: module
doc: advanced
slug: 05-lifecycle
part: 1
tags: [blazor, component-lifecycle, async-await, disposal, rendering]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: жизненный цикл — продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Смена параметров и отмена

`OnParametersSetAsync` вызывается и тогда, когда нужный параметр не менялся. Запоминайте ключ и отменяйте предыдущий запрос.

**Код:** [`Ex03_ParametersSet.razor`](code/Examples/Ex03_ParametersSet.razor)

```razor
@implements IDisposable

<p id="result">@result</p>

@code {
    [Parameter] public int Id { get; set; }
    [Parameter] public string? Title { get; set; }
    [Parameter, EditorRequired] public Func<int, CancellationToken, Task<string>> Load { get; set; } = default!;

    private int? loadedId;
    private string result = "";
    private CancellationTokenSource? cts;

    protected override async Task OnParametersSetAsync()
    {
        if (loadedId == Id)
        {
            return;                     // only Title changed, nothing to reload
        }
        loadedId = Id;

        cts?.Cancel();
        cts?.Dispose();
        var current = cts = new CancellationTokenSource();
        result = "...";
        try
        {
            var value = await Load(Id, current.Token);
            if (!current.IsCancellationRequested)
            {
                result = value;         // a late answer must not overwrite a newer one
            }
        }
        catch (OperationCanceledException)
        {
        }
    }

    public void Dispose()
    {
        cts?.Cancel();
        cts?.Dispose();
    }
}
```

Если для `Id=1` ответ приходит позже, чем для `Id=2`, на экране остаётся результат второго запроса.

## `OnAfterRender`

**Код:** [`Ex04_AfterRender.razor`](code/Examples/Ex04_AfterRender.razor)

```razor
<p id="renders">@message</p>

@code {
    private string message = "first";
    private int renders;

    protected override void OnAfterRender(bool firstRender)
    {
        renders++;
        // Without the guard StateHasChanged here would render forever.
        if (firstRender)
        {
            message = "second";
            StateHasChanged();
        }
    }

    public int Renders => renders;
}
```

- `firstRender` равен `true` только один раз.
- Изменения, сделанные здесь, сами не отрисовываются: нужен `StateHasChanged`, и обязательно под условием, иначе цикл.
- Здесь инициализируют JavaScript-библиотеки и ставят фокус (`ElementReference.FocusAsync`).

## Освобождение ресурсов

**Код:** [`Ex05_Timer.razor`](code/Examples/Ex05_Timer.razor)

```razor
@implements IAsyncDisposable
@inject TimeProvider Time

<p id="ticks">@ticks</p>

@code {
    private int ticks;
    private PeriodicTimer? timer;
    private Task loop = Task.CompletedTask;

    protected override void OnInitialized()
    {
        timer = new PeriodicTimer(TimeSpan.FromSeconds(1), Time);
        loop = RunAsync(timer);
    }

    private async Task RunAsync(PeriodicTimer source)
    {
        while (await source.WaitForNextTickAsync())
        {
            ticks++;
            await InvokeAsync(StateHasChanged);
        }
    }

    public async ValueTask DisposeAsync()
    {
        timer?.Dispose();      // makes WaitForNextTickAsync return false
        await loop;
    }
}
```

`TimeProvider` регистрируют в DI (`builder.Services.AddSingleton(TimeProvider.System)`), а в проверках подменяют. `DisposeAsync` сначала останавливает таймер, затем дожидается цикла. Компонент освобождается, когда исчезает из дерева:

**Код:** [`Ex05_Host.razor`](code/Examples/Ex05_Host.razor)

```razor
<button @onclick="() => show = !show">toggle</button>
@if (show)
{
    <Ex01_Lifecycle Log="Log" Value="1" />
}

@code {
    [Parameter, EditorRequired] public List<string> Log { get; set; } = default!;

    private bool show = true;
}
```

## Лучшие практики

- Всё, что подписали, отпишите; всё, что запустили, остановите.
- Долгим операциям передавайте `CancellationToken` и отменяйте его в `Dispose`.
- Не делайте тяжёлую работу в `OnParametersSet` без проверки, что вход изменился.
- JavaScript вызывайте только из `OnAfterRenderAsync` и обработчиков.

## Частые ошибки

- ❌ `StateHasChanged` в `OnAfterRender` без условия → ✅ `if (firstRender)`.
- ❌ Подписка на событие singleton без отписки → ✅ `IDisposable`.
- ❌ Ждать, что `Dispose` прервёт уже идущий `await` → ✅ отменять токеном и проверять.

## Сравнение с другими треками

| Этап | Blazor | React | Angular |
|---|---|---|---|
| Инициализация | `OnInitialized` | `useEffect` с `[]` | `ngOnInit` |
| Новые входы | `OnParametersSet` | зависимости эффекта | `ngOnChanges`, сигналы |
| DOM готов | `OnAfterRender` | `useEffect` | `afterNextRender` |
| Уборка | `Dispose` | функция очистки | `DestroyRef` |

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [C#: память и GC](../../../csharp/modules/12-memory-and-gc/overview.ru.md)

## Источники

- [Component lifecycle](https://learn.microsoft.com/aspnet/core/blazor/components/lifecycle?view=aspnetcore-11.0)
- [Component disposal](https://learn.microsoft.com/aspnet/core/blazor/components/component-disposal?view=aspnetcore-11.0)
