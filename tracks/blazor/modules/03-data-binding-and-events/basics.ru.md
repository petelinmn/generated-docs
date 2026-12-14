---
title: "Blazor: привязка данных и события — базовая теория"
lang: ru
track: blazor
kind: module
doc: basics
slug: 03-data-binding-and-events
part: 1
tags: [blazor, data-binding, event-handling, event-callback, async-await]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Blazor: привязка данных и события — базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md) · [5. Запускаемые примеры](code/Examples/) · [6. Тесты](code/Tests/)

**Пререквизиты:** [02 · Компоненты и Razor](../02-components-and-razor/basics.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Интерфейс без реакции на пользователя — это просто HTML. Привязка избавляет от кода «прочитать поле — записать в переменную — обновить экран».

## Привязка `@bind`

**Код:** [`Ex01_BindBasics.razor`](code/Examples/Ex01_BindBasics.razor)

```razor
<input id="name" @bind="name" />
<input id="live" @bind="live" @bind:event="oninput" />
<input id="age" @bind="age" />
<input id="agree" type="checkbox" @bind="agree" />

<p id="out">name=@name; live=@live; age=@age; agree=@agree</p>
```

- Обычный `@bind` записывает значение по событию `change`: когда поле потеряло фокус или нажат Enter.
- `@bind:event="oninput"` — после каждого изменения текста.
- Значение преобразуется в тип поля. Если ввести в `age` текст `abc`, поле останется равным `18`, а в элемент вернётся `18`.
- Для `checkbox` привязывается `bool`, для `<select>` — значение выбранного пункта.

## Код после привязки

**Код:** [`Ex02_BindAfter.razor`](code/Examples/Ex02_BindAfter.razor)

```razor
<input id="query" @bind="query" @bind:event="oninput" @bind:after="Search" />
```

```csharp
private void Search() =>
    found = [.. All.Where(x => x.Contains(query, StringComparison.OrdinalIgnoreCase))];
```

`@bind:after` вызывается, когда поле уже содержит новое значение. Метод может быть асинхронным.

## События

**Код:** [`Ex06_Events.razor`](code/Examples/Ex06_Events.razor)

```razor
<div id="outer" @onclick='() => log.Add("outer")'>
    <button id="bubble" @onclick='() => log.Add("inner")'>bubbles</button>
    <button id="stop" @onclick='() => log.Add("inner")' @onclick:stopPropagation>stops</button>
</div>

<button id="point" @onclick="Clicked">where</button>
<input id="key" @onkeydown="KeyDown" />
<a id="link" href="/elsewhere" @onclick='() => log.Add("link")' @onclick:preventDefault>link</a>
```

- Обработчик — метод или лямбда; аргумент события необязателен.
- `MouseEventArgs` несёт координаты и модификаторы, `KeyboardEventArgs` — клавишу (`Key`).
- Нажатие первой кнопки даёт `inner`, затем `outer`: событие всплывает. `stopPropagation` это отменяет.
- `preventDefault` отменяет действие браузера по умолчанию — здесь переход по ссылке.
- Лямбда со строкой внутри требует одинарных кавычек у атрибута.

## Ошибки новичка

- ❌ Ждать обновления на каждую букву от обычного `@bind` → ✅ `@bind:event="oninput"`.
- ❌ `value="@name"` и ожидать записи обратно → ✅ `@bind="name"`.
- ❌ Назвать поле `code` и писать `@code` в разметке → ✅ `@code` — это директива (ошибка `RZ2005`), выберите другое имя.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [C#: делегаты, события и лямбды](../../../csharp/modules/09-delegates-events-lambdas/overview.ru.md)

## Источники

- [Data binding](https://learn.microsoft.com/aspnet/core/blazor/components/data-binding?view=aspnetcore-11.0)
- [Event handling](https://learn.microsoft.com/aspnet/core/blazor/components/event-handling?view=aspnetcore-11.0)
