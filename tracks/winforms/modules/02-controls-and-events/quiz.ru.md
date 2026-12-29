---
title: "Квиз: Элементы и события"
lang: ru
track: winforms
kind: module
doc: quiz
slug: 02-controls-and-events
part: 1
tags: [winforms, controls, events, event-handler, designer]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Элементы и события

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как подписаться на щелчок?

- A) `save.Click += OnSave;`
- B) `save.Click = OnSave();`

<details><summary>Ответ</summary>

**A.** → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что такое `sender`?

<details><summary>Ответ</summary>

Элемент, поднявший событие. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 `PerformClick` у отключённой кнопки?

<details><summary>Ответ</summary>

Ничего не произойдёт. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Придёт ли `SelectedIndexChanged` при повторном выборе того же индекса из кода?

<details><summary>Ответ</summary>

Нет. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Где писать свою логику формы?

<details><summary>Ответ</summary>

В `MainForm.cs`, не в `Designer.cs`. → [Базовая](basics.ru.md)

</details>

## 6. 🟡 Три кнопки с лямбдой, использующей переменную `for`. Что напечатает первая?

<details><summary>Ответ</summary>

Значение после цикла, 3. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Кнопку убрали из `Controls`. Освободит ли её форма?

<details><summary>Ответ</summary>

Нет. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что делает `e.Handled = true` в `KeyPress`?

<details><summary>Ответ</summary>

Не пускает символ в поле. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Нужна форме клавиша раньше элемента. Что включить?

<details><summary>Ответ</summary>

`KeyPreview`. → [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Порядок событий щелчка мышью по кнопке?

<details><summary>Ответ</summary>

`MouseDown`, `Click`, `MouseClick`, `MouseUp`. → [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Два поля синхронизируют друг друга через `TextChanged`. Что может случиться?

<details><summary>Ключевые пункты ответа</summary>

- взаимные вызовы событий;
- нужен флаг или сравнение значений перед присваиванием.

</details>
