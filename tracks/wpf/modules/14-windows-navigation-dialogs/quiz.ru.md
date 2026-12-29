---
title: "Квиз: Окна, навигация и диалоги"
lang: ru
track: wpf
kind: module
doc: quiz
slug: 14-windows-navigation-dialogs
part: 2
tags: [wpf, window, dialog, navigation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Окна, навигация и диалоги

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что вернёт `ShowDialog`, если нажали кнопку с `IsCancel`?

<details><summary>Ответ</summary>

`false`. → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что делает `DialogResult = true`?

<details><summary>Ответ</summary>

Задаёт результат и закрывает окно. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Как реагировать на Enter?

<details><summary>Ответ</summary>

`IsDefault="True"`. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 `DialogResult` в окне, открытом через `Show`?

<details><summary>Ответ</summary>

`InvalidOperationException`. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Какой диалог выбирает папку?

<details><summary>Ответ</summary>

`OpenFolderDialog`. → [Базовая](basics.ru.md)

</details>

## 6. 🟡 Как отменить закрытие?

<details><summary>Ответ</summary>

`e.Cancel = true` в `Closing`. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что видно сразу после `Frame.Navigate`?

<details><summary>Ответ</summary>

Переход только поставлен в очередь. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Как view model спросить «удалить?»

<details><summary>Ответ</summary>

Через сервис диалогов. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Как реализовать экраны без `Page`?

<details><summary>Ответ</summary>

`ContentControl` и неявные `DataTemplate`. → [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Где впервые есть `HWND`?

<details><summary>Ответ</summary>

`SourceInitialized`. → [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Как спросить пользователя асинхронно перед закрытием?

<details><summary>Ключевые пункты ответа</summary>

- отменить закрытие;
- дождаться ответа;
- поставить флаг и вызвать `Close` снова.

</details>
