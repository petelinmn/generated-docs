---
title: "Квиз: Потоки и асинхронность"
lang: ru
track: winforms
kind: module
doc: quiz
slug: 10-threading-and-async
part: 2
tags: [winforms, threading, async-await, invokeasync, progress, cancellation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Потоки и асинхронность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какой поток меняет элементы?

<details><summary>Ответ</summary>

Создавший их UI-поток. → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Где выполняется тело `Task.Run`?

<details><summary>Ответ</summary>

В потоке пула. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Куда возвращается обработчик после `await`?

<details><summary>Ответ</summary>

В UI-поток. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Каким методом из фона обновить элемент с `await`?

<details><summary>Ответ</summary>

`InvokeAsync`. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Нужен ли `Task.Run` для асинхронного чтения файла?

<details><summary>Ответ</summary>

Нет. → [Базовая](basics.ru.md)

</details>

## 6. 🟡 Найди ошибку: `var x = LoadAsync().Result;` в обработчике.

<details><summary>Ответ</summary>

Взаимная блокировка. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Где нужно создавать `Progress<T>`?

<details><summary>Ответ</summary>

В UI-потоке. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Остановит ли `Cancel()` работу, не проверяющую токен?

<details><summary>Ответ</summary>

Нет. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Какой контекст синхронизации у UI-потока?

<details><summary>Ответ</summary>

`WindowsFormsSynchronizationContext`. → [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что вернёт `InvokeRequired` без дескриптора?

<details><summary>Ответ</summary>

`False`. → [Экспертная](expert.ru.md)

</details>
