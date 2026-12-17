---
title: "02 · Табло с ценой"
lang: ru
track: blazor
kind: code-review
doc: task
slug: 02-stock-ticker
part: 2
tags: [code-review]
versions: ".NET 11, bUnit 2, xUnit v3"
status: draft
updated: 2026-12-16
---


# 02 · Табло с ценой 🟡

🌐 **Русский** · [English](02-stock-ticker.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Компонент показывает текущую цену из службы котировок. Служба (не меняется) вызывает событие **из своего потока**:

```csharp
public sealed class StockFeed
{
    public decimal Current { get; private set; }
    public event Action<decimal>? PriceChanged;
    public int Subscribers => PriceChanged?.GetInvocationList().Length ?? 0;
    public void Publish(decimal price) { Current = price; PriceChanged?.Invoke(price); }
}
```

Требования:

- Сразу после появления показывается текущая цена, затем каждая новая.
- Цена показывается с двумя знаками и **точкой**, как в ленте котировок, при любых региональных настройках.
- Когда компонент удалён со страницы, он не реагирует на события, и служба не держит его в памяти.

## Код

`StockTicker.razor`:

```razor
@inject StockFeed Feed

<p class="price">@_price.ToString("0.00")</p>

@code {
    private decimal _price;

    protected override void OnInitialized()
    {
        Feed.PriceChanged += OnPriceChanged;
    }

    private void OnPriceChanged(decimal price)
    {
        _price = price;
        StateHasChanged();
    }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 2 блокера, 1 важная и 1 мелочь. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 3 · мелочь · формат зависит от региональных настроек**

С русской культурой получится `5,00`, а лента использует точку. Для данных, которые не локализуются, передавай `CultureInfo.InvariantCulture`.

**Комментарий к PR:** «`InvariantCulture` для формата цены»

</details>

<details><summary>Проблема 2</summary>

**Строка 8 · важно · текущая цена не показывается**

Компонент ждёт следующего события, и до него на экране `0.00`, хотя служба уже знает цену. В `OnInitialized` нужно прочитать `Feed.Current`.

**Комментарий к PR:** «Прочитай `Feed.Current` при создании»

</details>

<details><summary>Проблема 3</summary>

**Строка 10 · блокер · подписка на событие никогда не снимается**

Служба живёт дольше страницы (singleton). Её событие держит ссылку на каждый когда-либо созданный компонент: утечка памяти, а удалённые компоненты продолжают получать события. Реализуй `IDisposable` и отпишись в `Dispose`.

**Комментарий к PR:** «Блокер: утечка, нужен `IDisposable`»

</details>

<details><summary>Проблема 4</summary>

**Строка 16 · блокер · `StateHasChanged` вызывается из чужого потока**

Событие приходит из потока службы, а рендерер Blazor работает в своём контексте синхронизации. Прямой вызов `StateHasChanged` бросает `InvalidOperationException` («The current thread is not associated with the Dispatcher»). Переключайся через `InvokeAsync(...)`.

**Комментарий к PR:** «Блокер: нужен `InvokeAsync`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 6.** Поле `decimal` без блокировки читается и пишется только в контексте рендерера (в исправленном варианте — внутри `InvokeAsync`), поэтому защищать его `lock` не нужно.

</details>

<details><summary>Замечания вне счёта</summary>

Событие с `Action<decimal>` не проверяет, что компонент ещё жив; после `Dispose` вызов `InvokeAsync` может бросить `ObjectDisposedException` при гонке отписки. Для служб с потоком обновлений часто берут `IObservable` или канал.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/Fixed/StockTicker.razor](code/Fixed/StockTicker.razor), [code/Tests/StockTickerTests.cs](code/Tests/StockTickerTests.cs).

```bash
cd tracks/blazor/code-review/code
dotnet test --filter "FullyQualifiedName~StockTickerTests"
```

</details>

<details><summary>Связанные материалы</summary>

- [Blazor: жизненный цикл компонента](../modules/05-lifecycle/overview.ru.md)
- [Blazor: DI и состояние](../modules/09-dependency-injection-and-state/overview.ru.md)
- [Blazor: производительность рендеринга](../modules/15-rendering-performance/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Component disposal with IDisposable](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/lifecycle#component-disposal-with-idisposable-and-iasyncdisposable)
- [Invoke component methods externally to update state](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/lifecycle#invoke-component-methods-externally-to-update-state)
- [Standard numeric format strings](https://learn.microsoft.com/en-us/dotnet/standard/base-types/standard-numeric-format-strings)

</details>
