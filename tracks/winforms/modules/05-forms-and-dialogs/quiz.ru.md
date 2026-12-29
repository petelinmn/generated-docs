---
title: "Квиз: Окна и диалоги"
lang: ru
track: winforms
kind: module
doc: quiz
slug: 05-forms-and-dialogs
part: 1
tags: [winforms, modal-dialog, dialogresult, owner, taskdialog]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Окна и диалоги

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какой метод открывает окно модально?

- A) `Show`
- B) `ShowDialog`
- C) `Activate`

<details><summary>Ответ</summary>

**B.** `Show` — немодально, `Activate` только выводит вперёд. → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что делает `DialogResult` у кнопки?

<details><summary>Ответ</summary>

Щелчок задаёт результат формы и закрывает диалог. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что назначает `CancelButton`?

<details><summary>Ответ</summary>

Кнопку для клавиши Esc. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Жив ли объект диалога после `ShowDialog`?

<details><summary>Ответ</summary>

Да, до `Dispose`. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Что вернёт диалог, закрытый крестиком?

<details><summary>Ответ</summary>

`Cancel`. → [Базовая](basics.ru.md)

</details>

## 6. 🟡 Можно ли повторно вызвать `Show` у закрытой немодальной формы?

<details><summary>Ответ</summary>

Нет: `ObjectDisposedException`. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Чему равно `Enabled` главной формы во время диалога?

<details><summary>Ответ</summary>

`True`: ввод блокирует Windows. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Какую причину закрытия получит дочернее окно при закрытии владельца?

<details><summary>Ответ</summary>

`FormOwnerClosing`. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Найди ошибку: `new SearchForm().Show(this);` в обработчике кнопки «Поиск».

<details><summary>Ответ</summary>

Каждое нажатие открывает ещё одно окно. → [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Почему таймеры работают во время `ShowDialog`?

<details><summary>Ответ</summary>

Крутится вложенный цикл сообщений. → [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Что означает ошибка `WFO1000`?

<details><summary>Ответ</summary>

Для свойства не настроена сериализация дизайнером. → [Экспертная](expert.ru.md)

</details>
