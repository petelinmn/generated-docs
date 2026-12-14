---
title: "Квиз: производительность рендеринга"
lang: ru
track: blazor
kind: module
doc: quiz
slug: 15-rendering-performance
part: 3
tags: [blazor, performance, rendering, virtualization, should-render, diffing]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: производительность рендеринга

🌐 **Русский** · [English](quiz.en.md)

> 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md)

## 1. 🟢 Родитель отрендерился. Обновится ли ребёнок с неизменной строкой-параметром?

<details><summary>Ответ</summary>

Нет: строки сравниваются по значению. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 А ребёнок с тем же объектом `User`?

<details><summary>Ответ</summary>

Да: объект мог измениться внутри. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как вывести 100 000 строк? A. `@foreach` B. `Virtualize` C. `StateHasChanged` в цикле

<details><summary>Ответ</summary>

B. Остальные создают огромный DOM или лишние рендеры. → [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟢 Что такое `RenderCount` в bUnit?

<details><summary>Ответ</summary>

Число рендеров компонента. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что выбрать ключом: индекс или `Id`?

<details><summary>Ответ</summary>

`Id`: он устойчив при перестановках. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `Virtualize` отрисовал все строки. Почему?

<details><summary>Ответ</summary>

У контейнера нет ограниченной высоты с прокруткой. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что верно? (несколько) A. `ShouldRender` не вызывается перед первым рендером. B. Неизменяемые записи упрощают сравнение. C. `@key` отключает рендеринг.

<details><summary>Ответ</summary>

A и B. `@key` управляет сопоставлением, а не пропуском рендера. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что сделает `IHandleEvent`, вызывающий только `callback.InvokeAsync`?

<details><summary>Ответ</summary>

Обработчик выполнится без автоматического `StateHasChanged`. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Какой `SpacerElement` нужен в таблице?

<details><summary>Ответ</summary>

`tr`. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Значение `OverscanCount` по умолчанию в .NET 11?

<details><summary>Ответ</summary>

15. → [Экспертная теория](expert.ru.md)

</details>
