---
title: "Упражнения: Interactive Server"
lang: ru
track: blazor
kind: module
doc: exercises
slug: 17-interactive-server-in-depth
part: 3
tags: [blazor, interactive-server, circuit, signalr, scaling, persistent-state]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Упражнения: Interactive Server

🌐 **Русский** · [English](exercises.en.md)

> Код решений лежит в [code/solutions/](code/Solutions/).

## 1. 🟢 Статистика, которая обновляется сама

**Задача:** покажите число открытых и подключённых circuit-ов и обновляйте его раз в секунду.

**Ожидаемый результат:** вторая вкладка увеличивает оба числа.

<details><summary>Подсказка</summary>

`PeriodicTimer`, запущенный после первого рендера, и `Dispose`.

</details>

<details><summary>Решение</summary>

```razor
@implements IAsyncDisposable
@inject Examples.CircuitStats Stats

<p id="stats">open: @Stats.Open, connected: @Stats.Connected</p>

@code {
    private readonly PeriodicTimer timer = new(TimeSpan.FromSeconds(1));
    private Task? loop;

    protected override void OnAfterRender(bool firstRender)
    {
        if (firstRender)
        {
            loop = RefreshAsync();
        }
    }

    private async Task RefreshAsync()
    {
        while (await timer.WaitForNextTickAsync())
        {
            StateHasChanged();
        }
    }

    public async ValueTask DisposeAsync()
    {
        timer.Dispose();
        if (loop is not null)
        {
            await loop;
        }
    }
}
```

Файл: [`S01_Stats.razor`](code/Solutions/S01_Stats.razor).

</details>

## 2. 🟡 Последняя активность

**Задача:** запоминайте, когда пользователь последний раз что-то делал.

**Ожидаемый результат:** время меняется после каждого клика.

<details><summary>Подсказка</summary>

`CreateInboundActivityHandler` и scoped-регистрация одного экземпляра под двумя типами.

</details>

<details><summary>Решение</summary>

```csharp
using Microsoft.AspNetCore.Components.Server.Circuits;

namespace Solutions;

// Register as scoped, both as itself and as CircuitHandler: one instance per circuit.
public sealed class S02_LastActivity(TimeProvider time) : CircuitHandler
{
    public DateTimeOffset LastSeen { get; private set; } = time.GetUtcNow();

    public override Func<CircuitInboundActivityContext, Task> CreateInboundActivityHandler(
        Func<CircuitInboundActivityContext, Task> next) => context =>
    {
        LastSeen = time.GetUtcNow();
        return next(context);
    };
}
```

Файл: [`S02_LastActivity.cs`](code/Solutions/S02_LastActivity.cs).

</details>

## 3. 🟡 Что пережило паузу

**Задача:** в своём компоненте сделайте одно свойство `[PersistentState]` и одно обычное поле, вызовите в консоли `Blazor.pauseCircuit()` и `Blazor.resumeCircuit()`.

**Ожидаемый результат:** свойство сохраняет значение, поле обнуляется.

<details><summary>Подсказка</summary>

Свойство должно быть `public` и с обоими accessor-ами.

</details>

<details><summary>Решение</summary>

Готовый вариант — пример `Ex01_Cart.razor`: после паузы `persisted` сохраняется, `plain field` равен 0.

</details>
