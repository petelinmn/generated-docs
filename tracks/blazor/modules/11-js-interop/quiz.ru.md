---
title: "Квиз: JavaScript interop"
lang: ru
track: blazor
kind: module
doc: quiz
slug: 11-js-interop
part: 2
tags: [blazor, js-interop, javascript-modules, element-reference, disposal]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: JavaScript interop

🌐 **Русский** · [English](quiz.en.md)

> 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md)

## 1. 🟢 Какой сервис вызывает JavaScript?

<details><summary>Ответ</summary>

`IJSRuntime`. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Где вызывать функцию, которой нужен элемент?

<details><summary>Ответ</summary>

`OnAfterRenderAsync` или обработчик. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 По какому адресу доступен модуль из библиотеки `Examples`?

<details><summary>Ответ</summary>

`./_content/Examples/…`. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Какой атрибут разрешает вызов из JavaScript?

<details><summary>Ответ</summary>

`[JSInvokable]`. → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Зачем ловить `JSDisconnectedException` в `DisposeAsync`?

<details><summary>Ответ</summary>

Circuit может быть уже разорван. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 После каждого открытия панели нажатие обрабатывается на раз больше. Почему?

<details><summary>Ответ</summary>

Обработчик не снимается. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Что будет при interop во время пререндеринга?

<details><summary>Ответ</summary>

`InvalidOperationException`. → [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Где доступен синхронный вызов?

<details><summary>Ответ</summary>

Только в WebAssembly. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Как передать большой файл в .NET?

<details><summary>Ответ</summary>

Потоком, а не одним аргументом. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: как подключить стороннюю библиотеку графиков?

<details><summary>Ключевые пункты ответа</summary>

- Обёртка-компонент с пустым контейнером.
- Модуль с `create`, `update`, `destroy`.
- Вызовы после отрисовки и освобождение.

</details>
