---
title: "Blazor: привязка данных и события — продвинутая теория"
lang: ru
track: blazor
kind: module
doc: advanced
slug: 03-data-binding-and-events
part: 1
tags: [blazor, data-binding, event-handling, event-callback, async-await]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Blazor: привязка данных и события — продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/) · [6. Тесты](code/Tests/)

## `@bind:get` и `@bind:set`

Когда значение нужно преобразовать по пути обратно, читать и писать задают отдельно.

**Код:** [`Ex03_BindGetSet.razor`](code/Examples/Ex03_BindGetSet.razor)

```razor
<input id="coupon" @bind:get="coupon" @bind:set="SetCoupon" @bind:event="oninput" />
```

```csharp
private void SetCoupon(string? value) =>
    coupon = new string([.. (value ?? "").Where(char.IsLetterOrDigit)]).ToUpperInvariant();
```

Ввод `ab-1 2` превращается в `AB12`, и это значение возвращается в элемент. Пара «`value` плюс `@oninput`», написанная вручную, не даёт такой синхронизации элемента с полем.

## Привязка к компоненту: `@bind-Value`

**Код:** [`Ex04_NumberPicker.razor`](code/Examples/Ex04_NumberPicker.razor), [`Ex04_Parent.razor`](code/Examples/Ex04_Parent.razor)

```razor
@code {
    [Parameter] public int Value { get; set; }
    [Parameter] public EventCallback<int> ValueChanged { get; set; }

    // The child does not assign Value: it asks the parent to change it.
    private Task Set(int next) => ValueChanged.InvokeAsync(next);
}
```

```razor
<Ex04_NumberPicker @bind-Value="quantity" />
<p id="total">total: @(quantity * 5)</p>
```

`@bind-Value="quantity"` — это `Value="quantity"` плюс `ValueChanged`, записывающий в `quantity`. Имя события — `<Имя параметра>Changed`. Для своего имени есть `@bind-Value:after`, `:get`, `:set`.

## Культура и формат

**Код:** [`Ex05_Culture.razor`](code/Examples/Ex05_Culture.razor)

```razor
<input id="german" @bind="price" @bind:culture="German" />
<input id="number" type="number" @bind="price" />
<input id="date" type="date" @bind="date" />
<input id="text-date" @bind="date" @bind:format="dd.MM.yyyy" />
```

При текущей культуре `de-DE`, `price = 1.5m` и `date = 31.12.2026`:

| Поле | `value` в HTML |
|---|---|
| `german` | `1,5` |
| `number` | `1.5` |
| `date` | `2026-12-31` |
| `text-date` | `31.12.2026` |

Поля `type="number"` и `type="date"` всегда используют инвариантную культуру: так требует HTML. Для текстовых полей действует текущая культура или `@bind:culture`.

## Отрисовка вокруг `await`

**Код:** [`Ex07_Async.razor`](code/Examples/Ex07_Async.razor)

```csharp
private async Task Load()
{
    status = "step 1";          // rendered at the first incomplete await
    await FirstStep();

    status = "step 2";          // not rendered by itself
    if (NotifyBetween)
    {
        StateHasChanged();
    }
    await SecondStep();

    status = "done";            // rendered when the handler completes
}
```

Без `StateHasChanged` пользователь увидит `step 1`, пока выполняется второй шаг, и сразу `done`. С ним — `step 2`.

## Лучшие практики

- Для асинхронного обработчика возвращайте `Task`.
- Пока операция идёт, блокируйте кнопку и проверяйте флаг в обработчике: второй клик может прийти до перерисовки.
- В Interactive Server не используйте `oninput` и события мыши без необходимости или ограничивайте их частоту.
- Числа и даты форматируйте с явной культурой.

## Частые ошибки

- ❌ Присваивать `Value` внутри ребёнка → ✅ вызывать `ValueChanged`.
- ❌ `@bind` и `@oninput`/`@onchange` на одном элементе для того же события → ✅ `@bind:after` или `@bind:set`.
- ❌ `StateHasChanged()` после каждой строки → ✅ только между `await`, когда промежуточное состояние нужно показать.

## Сравнение с другими треками

| | Blazor | React | Angular |
|---|---|---|---|
| Двусторонняя привязка | `@bind` | управляемый компонент: `value` + `onChange` | `[(ngModel)]`, `model()` |
| Событие наверх | `EventCallback` | функция в props | `output()` |

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [C#: async/await](../../../csharp/modules/10-async-await/overview.ru.md)

## Источники

- [Data binding](https://learn.microsoft.com/aspnet/core/blazor/components/data-binding?view=aspnetcore-11.0)
- [Globalization and localization](https://learn.microsoft.com/aspnet/core/blazor/globalization-localization?view=aspnetcore-11.0)
- [Component rendering](https://learn.microsoft.com/aspnet/core/blazor/components/rendering?view=aspnetcore-11.0)
