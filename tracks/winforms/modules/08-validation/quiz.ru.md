---
title: "Квиз: Проверка ввода"
lang: ru
track: winforms
kind: module
doc: quiz
slug: 08-validation
part: 2
tags: [winforms, validation, errorprovider, causesvalidation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Проверка ввода

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какое событие проверяет поле?

<details><summary>Ответ</summary>

`Validating`. → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Кто показывает значок ошибки?

<details><summary>Ответ</summary>

`ErrorProvider`. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Как убрать ошибку?

<details><summary>Ответ</summary>

`SetError(control, "")`. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что вернёт `ValidateChildren`, если одно поле неверно?

<details><summary>Ответ</summary>

`false`. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Приходит ли `Validated` после отмены?

<details><summary>Ответ</summary>

Нет. → [Базовая](basics.ru.md)

</details>

## 6. 🟡 Какое значение `CausesValidation` у кнопки отмены?

<details><summary>Ответ</summary>

`false`. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что в режиме по умолчанию мешает неверное поле?

<details><summary>Ответ</summary>

Уход фокуса и закрытие формы. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Откуда `ErrorProvider` возьмёт ошибки модели?

<details><summary>Ответ</summary>

`IDataErrorInfo` / `INotifyDataErrorInfo`. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Почему кнопка `ToolStrip` не запускает проверку?

<details><summary>Ответ</summary>

Она не забирает фокус. → [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Порядок событий ухода из поля?

<details><summary>Ответ</summary>

`Leave`, `Validating`, `Validated`. → [Экспертная](expert.ru.md)

</details>
