---
title: "Квиз: Тестирование"
lang: ru
track: winforms
kind: module
doc: quiz
slug: 15-testing
part: 3
tags: [winforms, testing, xunit, sta, ui-automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Тестирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как запустить проект тестов xUnit v3?

<details><summary>Ответ</summary>

`dotnet run`. → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Какой режим потока нужен элементам?

<details><summary>Ответ</summary>

STA. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что заменяет форму в тесте презентера?

<details><summary>Ответ</summary>

Поддельная реализация интерфейса View. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Сработает ли `PerformClick` на непоказанной форме?

<details><summary>Ответ</summary>

Нет. → [Базовая](basics.ru.md)

</details>

## 5. 🟡 Зачем `Application.Run` в асинхронном тесте?

<details><summary>Ответ</summary>

Чтобы выполнялись продолжения `await`. → [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Чем управлять завершением загрузки в тесте?

<details><summary>Ответ</summary>

`TaskCompletionSource`. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Входит ли `&` в доступное имя кнопки?

<details><summary>Ответ</summary>

Нет. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🔴 Куда уйдёт исключение из обработчика под `Application.Run`?

<details><summary>Ответ</summary>

`Application.ThreadException`. → [Экспертная](expert.ru.md)

</details>

## 9. 🔴 Что проверяет `DrawToBitmap`?

<details><summary>Ответ</summary>

Результат рисования. → [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Какие части Windows требуют STA?

<details><summary>Ответ</summary>

Буфер обмена, перетаскивание, файловые диалоги. → [Экспертная](expert.ru.md)

</details>
