---
title: "Квиз: Проверка ввода"
lang: ru
track: wpf
kind: module
doc: quiz
slug: 12-validation
part: 2
tags: [wpf, validation, data-binding, error-handling]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Проверка ввода

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Правило вернуло ошибку. Что в модели?

- A) новое значение
- B) старое значение

<details><summary>Ответ</summary>

**B.** → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Какой интерфейс сообщает об ошибках view model?

<details><summary>Ответ</summary>

`INotifyDataErrorInfo`. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Как узнать, есть ли ошибка у элемента?

<details><summary>Ответ</summary>

`Validation.GetHasError`. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 `INotifyDataErrorInfo` и пустое имя: запишется ли оно в модель?

<details><summary>Ответ</summary>

Да. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 В поле `int` введено `abc`. Вызовется ли сеттер?

<details><summary>Ответ</summary>

Нет. → [Базовая](basics.ru.md)

</details>

## 6. 🟡 Что включает превращение исключений сеттера в ошибки?

<details><summary>Ответ</summary>

`ValidatesOnExceptions=True`. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что обозначает `AdornedElementPlaceholder`?

<details><summary>Ответ</summary>

Место проверяемого элемента внутри шаблона ошибки. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 `CommitEdit` группы вернул `false`. Что записано?

<details><summary>Ответ</summary>

Ничего. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Асинхронная проверка вернулась после нового ввода. Что делать?

<details><summary>Ответ</summary>

Отбросить устаревший ответ. → [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Что получает правило с `ValidationStep=RawProposedValue`?

<details><summary>Ответ</summary>

Значение элемента до конвертера. → [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Как заблокировать «Сохранить» с учётом ошибок преобразования?

<details><summary>Ключевые пункты ответа</summary>

- ошибки вида (`Validation.HasError`, событие `Validation.Error` с `NotifyOnValidationError`);
- вместе с `HasErrors` view model.

</details>
