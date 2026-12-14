---
title: "Blazor: производительность — экспертная теория"
lang: ru
track: blazor
kind: module
doc: expert
slug: 15-rendering-performance
part: 3
tags: [blazor, performance, rendering, virtualization, should-render, diffing]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: производительность — экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/)

## Под капотом

Razor компилируется в метод `BuildRenderTree`, который пишет кадры (открыть элемент, атрибут, текст, компонент) в `RenderTreeBuilder`. Номера последовательности в этих кадрах заданы на этапе компиляции и позволяют за линейное время понять, что вставлено, а что удалено. Результат сравнения — пакет изменений (`RenderBatch`), который применяется к DOM: локально в WebAssembly или через SignalR в Interactive Server.

## Обработчик без перерисовки

После любого обработчика `ComponentBase` вызывает `StateHasChanged`. Если обработчик ничего не меняет на экране, это можно отключить, реализовав `IHandleEvent`:

**Код:** [`Ex04_Silent.razor`](code/Examples/Ex04_Silent.razor)

```razor
@implements IHandleEvent

<button id="track" @onclick="Track">track</button>
<p>renders: @(++renders)</p>

@code {
    [Parameter] public EventCallback<int> Tracked { get; set; }

    private int renders;
    private int count;

    private Task Track() => Tracked.InvokeAsync(++count);

    // Replaces the default "handle, then StateHasChanged" behaviour.
    Task IHandleEvent.HandleEventAsync(EventCallbackWorkItem callback, object? arg) =>
        callback.InvokeAsync(arg);
}
```

После двух кликов компонент отрендерен один раз, а родитель получил значение 2. Плата: этот компонент не перерисуется ни после какого своего события без явного `StateHasChanged`.

## Частые события

`@onmousemove`, `@onscroll`, `@oninput` в Interactive Server — это сообщение на сервер на каждое срабатывание. Решения: ограничить частоту в JavaScript, дождаться паузы (debounce) на сервере или перенести взаимодействие в браузер.

Долгий цикл с `StateHasChanged` стоит рендерить только при видимом изменении — см. [упражнение 3](exercises.ru.md).

## Справочник

| Средство | Назначение |
|---|---|
| `ShouldRender` | пропустить рендер |
| `@key` | устойчивое сопоставление элементов |
| `Virtualize`: `Items`, `ItemsProvider`, `ItemSize`, `OverscanCount`, `MaxItemCount`, `SpacerElement`, `Placeholder`, `EmptyContent`, `AnchorMode` | виртуализация |
| `IHandleEvent` | своя реакция на событие |
| `CascadingValue IsFixed` | без подписки на изменения |
| `[StreamRendering]` | показать страницу до прихода данных |
| `@bind:event`, `@bind:after` | управление моментом обновления |

Значения по умолчанию у `Virtualize` в .NET 11: `ItemSize` 50, `OverscanCount` 15, `MaxItemCount` 100, `SpacerElement` `div`, `AnchorMode` `Start` (другие значения — `None`, `End`).

## Подвохи

### Подвох: лямбды и объекты «обновляют» ребёнка

Параметр-делегат или объект заставляет ребёнка получать параметры при каждом рендере родителя, даже если ничего не поменялось.

### Подвох: `ShouldRender` не действует в первый раз

Первый рендер происходит всегда.

### Подвох: `Virtualize` в таблице

Внутри `<tbody>` распорки по умолчанию — `div`, что даёт неверную разметку. Задайте `SpacerElement="tr"`.

### Подвох: prerendering и повторная загрузка

Страница с prerendering выполняет инициализацию дважды; тяжёлый запрос стоит сохранить через `[PersistentState]` ([DI и состояние](../09-dependency-injection-and-state/expert.ru.md)).

## Компромиссы и альтернативы

- **Компоненты или `RenderFragment`.** Компонент изолирует рендер, фрагмент дешевле, но обновляется вместе с владельцем.
- **Виртуализация или постраничный вывод.** Виртуализация удобна для прокрутки, но поиск по странице браузера видит только отрисованное.
- **QuickGrid или своя таблица.** Готовая таблица уже умеет виртуализацию и пагинацию.

## Вопросы с собеседований

**1. Что вызывает рендер компонента?**

<details><summary>Ответ</summary>

Первое появление, новые параметры от родителя, свой обработчик события, `StateHasChanged`, изменение каскадного значения.

</details>

**2. Почему ребёнок с объектом-параметром обновляется всегда?**

<details><summary>Ответ</summary>

Blazor не может узнать, изменился ли объект внутри.

</details>

**3. Для чего `@key`?**

<details><summary>Ответ</summary>

Чтобы экземпляры и DOM следовали за данными при вставках и перестановках.

</details>

**4. Чем плох индекс в роли ключа?**

<details><summary>Ответ</summary>

Он меняется вместе с позицией и не описывает элемент.

</details>

**5. Когда не вызывается `ShouldRender`?**

<details><summary>Ответ</summary>

Перед первым рендером.

</details>

**6. Что делает `Virtualize`?**

<details><summary>Ответ</summary>

Рисует только видимые строки и запас, заменяя остальное распорками.

</details>

**7. Как убрать перерисовку после события?**

<details><summary>Ответ</summary>

Реализовать `IHandleEvent` или вынести обработчик в дочерний компонент.

</details>

**8. Почему `@onmousemove` дорог в Interactive Server?**

<details><summary>Ответ</summary>

Каждое срабатывание — сообщение по сети и возможный рендер.

</details>

**9. Что такое `RenderBatch`?**

<details><summary>Ответ</summary>

Набор изменений дерева, который применяется к DOM.

</details>

**10. С чего начинать оптимизацию?**

<details><summary>Ответ</summary>

С измерения: что и сколько раз рендерится.

</details>

## Связанные материалы

- Дальше: 16 · WebAssembly подробно — в [дорожной карте](../../overview.ru.md)
- [C#: производительность](../../../csharp/modules/19-performance/expert.ru.md)

## Источники

- [Performance: rendering](https://learn.microsoft.com/aspnet/core/blazor/performance/rendering?view=aspnetcore-11.0)
- [Event handling](https://learn.microsoft.com/aspnet/core/blazor/components/event-handling?view=aspnetcore-11.0)
- [ASP.NET Core 11 release notes](https://learn.microsoft.com/aspnet/core/release-notes/aspnetcore-11)
