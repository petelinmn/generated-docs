---
title: "Квиз: Скрипты и функции"
lang: ru
track: powershell
kind: module
doc: quiz
slug: 04-scripts-and-functions
part: 1
tags: [powershell, functions, parameters, validation, scope]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Квиз: Скрипты и функции

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Где объявляют параметры?

<details><summary>Ответ</summary>

В `param`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что проверяет `ValidateRange`?

<details><summary>Ответ</summary>

Диапазон.

</details>

## 3. 🟢 Как включить подробный вывод?

<details><summary>Ответ</summary>

`-Verbose`.

</details>

## 4. 🟢 Откуда взялись `Qty` и `Price`?

<details><summary>Ответ</summary>

Из свойств объектов конвейера.

</details>

## 5. 🟡 Что вернула `Get-Leak`?

<details><summary>Ответ</summary>

`result` и `0`.

</details>

## 6. 🟡 Значение `$count` после `Set-Count`?

<details><summary>Ответ</summary>

1.

</details>

## 7. 🟡 Как подавить ненужный вывод?

<details><summary>Ответ</summary>

`$null =`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: нет `process` у конвейерной функции

<details><summary>Ответ</summary>

Только последний объект.

</details>

## 9. 🔴 Проверяется ли значение по умолчанию атрибутом?

<details><summary>Ответ</summary>

Нет.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Спроектируйте функцию удаления отчётов

<details><summary>Ответ</summary>

`SupportsShouldProcess`, проверки, конвейер, вывод объектов.

</details>
