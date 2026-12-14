---
title: "Квиз: привязка данных и события"
lang: ru
track: blazor
kind: module
doc: quiz
slug: 03-data-binding-and-events
part: 1
tags: [blazor, data-binding, event-handling, event-callback, async-await]
versions: ".NET 11; bUnit 2.15; xUnit v3"
status: draft
updated: 2026-12-14
---

# Квиз: привязка данных и события

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Когда `<input @bind="x" />` обновит `x`?

- A) На каждое нажатие клавиши
- B) При потере фокуса или Enter
- C) Только при отправке формы
- D) Раз в секунду

<details><summary>Ответ</summary>

**B.** Для A нужен `@bind:event="oninput"`. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `@bind="age"`, `age = 18`, пользователь ввёл `abc`. Что будет?

- A) Исключение
- B) `age` станет `0`
- C) `age` останется `18`, поле вернётся к `18`
- D) `age` станет `null`

<details><summary>Ответ</summary>

**C.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что выведет клик по внутренней кнопке?

```razor
<div @onclick='() => log.Add("outer")'>
    <button @onclick='() => log.Add("inner")'>b</button>
</div>
```

<details><summary>Ответ</summary>

`inner`, затем `outer`: событие всплывает. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Для чего `@bind:after`?

<details><summary>Ответ</summary>

Выполнить код после того, как новое значение уже записано в поле. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что нужно ребёнку для `@bind-Value`?

- A) Только `[Parameter] Value`
- B) `Value` и `EventCallback<T> ValueChanged`
- C) `Value` и метод `OnValue`
- D) `[CascadingParameter]`

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Текущая культура `de-DE`, `price = 1.5m`. Что в `value` у `<input type="number" @bind="price" />`?

<details><summary>Ответ</summary>

`1.5`: числовые поля всегда используют инвариантную культуру. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что видит пользователь во время второго `await`?

```csharp
status = "step 1";
await First();
status = "step 2";
await Second();
```

<details><summary>Ответ</summary>

`step 1`: между `await` отрисовки нет без `StateHasChanged`. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Родитель передал `OnAction="() => count++"` в параметр типа `Action`. Что покажет родитель после вызова?

<details><summary>Ответ</summary>

Старое значение: `Action` не уведомляет родителя. С `EventCallback` — новое. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Найди ошибку

```csharp
private void OnTimer(object? state)
{
    ticks++;
    StateHasChanged();
}
```

<details><summary>Ответ</summary>

Вызов идёт из потока таймера: `InvalidOperationException`. Нужно `_ = InvokeAsync(() => { ticks++; StateHasChanged(); });`. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос

Кнопка «Оплатить» иногда списывает деньги дважды, хотя на время запроса получает `disabled`. Почему и что сделать?

<details><summary>Ключевые пункты ответа</summary>

- Второй клик может уйти до того, как браузер получил перерисовку (особенно в Interactive Server).
- Проверять флаг в обработчике и выходить.
- Настоящая защита — идемпотентность на сервере.

</details>
