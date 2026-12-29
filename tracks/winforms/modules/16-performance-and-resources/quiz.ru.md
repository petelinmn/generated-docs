---
title: "Квиз: Производительность и ресурсы"
lang: ru
track: winforms
kind: module
doc: quiz
slug: 16-performance-and-resources
part: 3
tags: [winforms, performance, memory-leak, idisposable, gdi-objects]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Производительность и ресурсы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что держит закрытую форму в памяти?

<details><summary>Ответ</summary>

Ссылка, например подписка на статическое событие. → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Где отписываться?

<details><summary>Ответ</summary>

`FormClosed`. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Нужно ли отписываться от своей кнопки?

<details><summary>Ответ</summary>

Нет. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Выполняется ли обработчик освобождённой, но подписанной формы?

<details><summary>Ответ</summary>

Да. → [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что откладывает пересчёт компоновки?

<details><summary>Ответ</summary>

`SuspendLayout`. → [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Уничтожает ли `Controls.Remove` окно элемента?

<details><summary>Ответ</summary>

Нет. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Сколько объектов USER у процесса по умолчанию?

<details><summary>Ответ</summary>

10 000. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🔴 Каким инструментом найти, кто держит объект?

<details><summary>Ответ</summary>

`dotnet-dump` (`gcroot`). → [Экспертная](expert.ru.md)

</details>

## 9. 🔴 Какая ошибка при исчерпании дескрипторов?

<details><summary>Ответ</summary>

"Error creating window handle". → [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Найди ошибку: `foreach (Control c in Controls) c.Dispose();`

<details><summary>Ответ</summary>

Коллекция меняется во время обхода, часть элементов пропускается. → [Экспертная](expert.ru.md)

</details>
