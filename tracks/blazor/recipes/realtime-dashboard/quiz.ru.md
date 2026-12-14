---
title: "Квиз: панель реального времени"
lang: ru
track: blazor
kind: recipe
doc: quiz
slug: realtime-dashboard
part: 3
tags: [blazor, real-time, background-service, channels, invoke-async, signalr]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: панель реального времени

🌐 **Русский** · [English](quiz.en.md)

> 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md)

## 1. 🟢 Кто производит данные в рецепте?

<details><summary>Ответ</summary>

`BackgroundService`. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где снимают подписку?

<details><summary>Ответ</summary>

В `Dispose`. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что вызывают из обработчика события? A. `StateHasChanged` напрямую B. `InvokeAsync` C. `NavigationManager`

<details><summary>Ответ</summary>

B. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Сколько производителей при десяти вкладках?

<details><summary>Ответ</summary>

Один. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что хранит очередь ёмкостью 1 с `DropOldest`?

<details><summary>Ответ</summary>

Только самое новое значение. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Что должен сделать `DisposeAsync`?

<details><summary>Ответ</summary>

Отменить чтение и дождаться задачи. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что верно? (несколько) A. Цикл из `OnAfterRender` идёт в контексте компонента. B. Неограниченная очередь безопаснее. C. Частоту рендеринга стоит ограничивать.

<details><summary>Ответ</summary>

A и C. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что произойдёт при исключении в `ExecuteAsync` по умолчанию?

<details><summary>Ответ</summary>

Остановится хост. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Найдите ошибку: `<rect width="@percent" />` при культуре `ru-RU` и дробном `percent`.

<details><summary>Ответ</summary>

Дробная часть отделится запятой; нужна инвариантная культура. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что нужно для двух экземпляров?

<details><summary>Ответ</summary>

Общий источник данных и привязка клиентов к экземплярам. → [Экспертная теория](expert.ru.md)

</details>
