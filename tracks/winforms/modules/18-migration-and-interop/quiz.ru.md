---
title: "Квиз: Миграция и интероп"
lang: ru
track: winforms
kind: module
doc: quiz
slug: 18-migration-and-interop
part: 3
tags: [winforms, migration, pinvoke, wndproc, elementhost]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Миграция и интероп

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какой метод видит все сообщения окна?

<details><summary>Ответ</summary>

`WndProc`. → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Как вызвать функцию из `user32.dll`?

<details><summary>Ответ</summary>

P/Invoke. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Ждёт ли `PostMessage` обработки?

<details><summary>Ответ</summary>

Нет. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что делать с сообщениями, которые не нужны?

<details><summary>Ответ</summary>

`base.WndProc`. → [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что разместит WPF в форме?

<details><summary>Ответ</summary>

`ElementHost`. → [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Чем заменить `BinaryFormatter` в буфере обмена?

<details><summary>Ответ</summary>

`SetDataAsJson` / `TryGetData`. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Чем заменить `MainMenu`?

<details><summary>Ответ</summary>

`MenuStrip`. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🔴 Где регистрировать горячую клавишу?

<details><summary>Ответ</summary>

`OnHandleCreated`. → [Экспертная](expert.ru.md)

</details>

## 9. 🔴 Видит ли `IMessageFilter` отправленные `SendMessage`?

<details><summary>Ответ</summary>

Нет. → [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что блокирует сообщения от менее привилегированной программы?

<details><summary>Ответ</summary>

UIPI. → [Экспертная](expert.ru.md)

</details>
