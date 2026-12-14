---
title: "Blazor: композиция компонентов — экспертная теория"
lang: ru
track: blazor
kind: module
doc: expert
slug: 04-component-composition
part: 1
tags: [blazor, render-fragment, cascading-values, component-ref, generic-components, dynamic-component]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: композиция компонентов — экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Под капотом

`CascadingValue` — обычный компонент, который регистрируется как поставщик. Потомок при создании ищет вверх по дереву ближайшего поставщика подходящего типа (и имени) и, если тот не фиксированный, подписывается на него. `RenderFragment<T>` — это `Func<T, RenderFragment>`: вызов `@Row(item)` возвращает делегат, который дописывает узлы в `RenderTreeBuilder`.

## Корневые каскадные значения

Значение можно объявить не в разметке, а в DI: тогда оно доступно всему приложению. Чтобы сообщать об изменениях, регистрируют `CascadingValueSource<T>`.

**Код:** [`TickState.cs`](code/Examples/TickState.cs), [`Ex07_Clock.razor`](code/Examples/Ex07_Clock.razor)

```csharp
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace Examples;

public sealed class TickState
{
    public int Ticks { get; set; }
}

public sealed class Ticker
{
    public Ticker() => Source = new CascadingValueSource<TickState>(State, isFixed: false);

    public TickState State { get; } = new();

    public CascadingValueSource<TickState> Source { get; }

    public Task TickAsync()
    {
        State.Ticks++;
        // Without this call subscribers keep showing the old number.
        return Source.NotifyChangedAsync();
    }
}

public static class TickRegistration
{
    public static IServiceCollection AddTicker(this IServiceCollection services) =>
        services
            .AddScoped<Ticker>()
            .AddCascadingValue(sp => sp.GetRequiredService<Ticker>().Source);
}
```

```razor
<span id="clock">@State?.Ticks</span>

@code {
    [CascadingParameter] public TickState? State { get; set; }
}
```

```csharp
builder.Services.AddTicker();
```

Изменение `State.Ticks` само по себе на экран не попадает: потребитель увидит его при следующей отрисовке по другой причине или после `NotifyChangedAsync`.

## Справочник

| Средство | Назначение | Замечания |
|---|---|---|
| `RenderFragment`, `RenderFragment<T>` | шаблоны | имя аргумента — `Context` |
| `@typeparam T` | параметр типа | допускает `where T : …` |
| `CascadingValue Value Name IsFixed` | значение поддереву | ближайший поставщик выигрывает |
| `[CascadingParameter(Name = "…")]` | получить значение | свойство может быть любой видимости |
| `AddCascadingValue` | корневое значение из DI | `CascadingValueSource<T>` для уведомлений |
| `@ref` | ссылка на компонент или элемент | только после отрисовки |
| `DynamicComponent Type Parameters` | компонент по типу | `Instance` — созданный компонент |
| `SectionOutlet`, `SectionContent` | области макета | по `SectionName` или `SectionId` |

## Подвохи

### Подвох: каскад не пересекает границу режима отрисовки

Если статический макет передаёт `CascadingValue`, интерактивный компонент внутри страницы его не получит: параметры через границу сериализуются, а каскадные значения — нет. Для общих значений используют `AddCascadingValue` или сервис DI.

### Подвох: фиксированный каскад не обновляется

См. таблицу в [продвинутой теории](advanced.ru.md): с `IsFixed="true"` изменение свойства объекта остаётся невидимым.

### Подвох: `@ref` на элементе списка

Ссылки, накопленные в коллекции внутри цикла, устаревают при удалении элементов. Храните их по ключу записи и удаляйте вместе с записью.

### Подвох: забытый `StateHasChanged` в публичном методе

Без него вызов `toast.Show("…")` изменит поле, но на экране ничего не появится, пока компонент не перерисуется по другой причине.

## Компромиссы и альтернативы

- **Каскад или сервис.** Сервис DI явнее и тестируется отдельно; каскад удобен, когда значение зависит от места в дереве.
- **`@ref` или параметры.** Параметры декларативны и переживают перерисовки; `@ref` — для действий (показать, сфокусировать, спросить).
- **`DynamicComponent` или `switch` в разметке.** `switch` проверяется компилятором; динамический вариант нужен для расширяемых наборов.

## Вопросы с собеседований

**1. Чем `RenderFragment<T>` отличается от `RenderFragment`?**

<details><summary>Ответ</summary>

Это функция от `T`, возвращающая фрагмент: шаблон получает данные от компонента.

</details>

**2. Как сопоставляется `[CascadingParameter]`?**

<details><summary>Ответ</summary>

По типу и, если задано, по имени; берётся ближайший поставщик выше по дереву.

</details>

**3. Что даёт `IsFixed`?**

<details><summary>Ответ</summary>

Нет подписки на изменения: меньше работы, но потребители не обновляются из-за поставщика.

</details>

**4. Когда доступна ссылка `@ref`?**

<details><summary>Ответ</summary>

После первой отрисовки, в `OnAfterRender` и обработчиках событий.

</details>

**5. Как передать данные через границу режимов отрисовки?**

<details><summary>Ответ</summary>

Сериализуемыми параметрами или сервисами; каскадные значения и делегаты не проходят.

</details>

**6. Как обновить подписчиков корневого каскадного значения?**

<details><summary>Ответ</summary>

Вызвать `NotifyChangedAsync` у `CascadingValueSource<T>`.

</details>

**7. Как сделать обобщённый компонент?**

<details><summary>Ответ</summary>

`@typeparam TItem`; тип выводится из параметров или задаётся атрибутом `TItem="…"`.

</details>

**8. Зачем контейнеру передавать `this`?**

<details><summary>Ответ</summary>

Чтобы дети могли зарегистрироваться и читать общее состояние контейнера.

</details>

**9. Что делают секции?**

<details><summary>Ответ</summary>

Позволяют странице заполнить область, объявленную в макете или другом компоненте.

</details>

**10. Чем опасен `DynamicComponent` с типом из запроса?**

<details><summary>Ответ</summary>

Пользователь сможет отрисовать любой компонент сборки, в том числе не предназначенный для него. Нужен список разрешённых.

</details>

## Связанные материалы

- Дальше: [05 · Жизненный цикл](../05-lifecycle/expert.ru.md)
- [C#: DI](../../../csharp/modules/13-di-config-logging/overview.ru.md)

## Источники

- [Cascading values and parameters](https://learn.microsoft.com/aspnet/core/blazor/components/cascading-values-and-parameters?view=aspnetcore-11.0)
- [Render modes: cascading parameters](https://learn.microsoft.com/aspnet/core/blazor/components/render-modes?view=aspnetcore-11.0)
