---
title: "Квиз: Списки и ввод"
lang: ru
track: winforms
kind: module
doc: quiz
slug: 04-lists-and-input
part: 1
tags: [winforms, listview, treeview, combobox, keyboard, focus]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Списки и ввод

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что включает колонки в `ListView`?

- A) `View = View.Details`
- B) `FullRowSelect = true`
- C) `View = View.List`

<details><summary>Ответ</summary>

**A.** `FullRowSelect` отвечает за выделение, `List` — список без колонок. → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Где хранить объект заказа для строки?

<details><summary>Ответ</summary>

В `Tag`. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что вернёт `GetNodeCount(true)`?

<details><summary>Ответ</summary>

Число всех узлов, включая вложенные. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Отклонит ли `MaskedTextBox` неполный номер?

<details><summary>Ответ</summary>

Нет, только `MaskCompleted` будет `false`. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Что задаёт порядок обхода клавишей Tab?

<details><summary>Ответ</summary>

`TabIndex`. → [Базовая](basics.ru.md)

</details>

## 6. 🟡 Колонка с `100`, `9`, `25` отсортирована через `Sorting`. Какой порядок?

<details><summary>Ответ</summary>

`100, 25, 9`: сравнивается текст. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Сколько раз придёт `SelectedIndexChanged` при смене выделенной строки?

<details><summary>Ответ</summary>

Дважды: снятие и установка. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Нужно показать миллион строк. Что взять?

<details><summary>Ответ</summary>

Виртуальный режим. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Найди ошибку: `var o = (Order)list.SelectedItems[0].Tag!;` в `SelectedIndexChanged`.

<details><summary>Ответ</summary>

Нет проверки `SelectedItems.Count`. → [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Можно ли добавить один `TreeNode` в два дерева?

<details><summary>Ответ</summary>

Нет, нужен `Clone()`. → [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Какое событие `ComboBox` отражает только выбор пользователя?

<details><summary>Ответ</summary>

`SelectionChangeCommitted`. → [Экспертная](expert.ru.md)

</details>
