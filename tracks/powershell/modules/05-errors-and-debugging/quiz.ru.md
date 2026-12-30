---
title: "Квиз: Ошибки и отладка"
lang: ru
track: powershell
kind: module
doc: quiz
slug: 05-errors-and-debugging
part: 2
tags: [powershell, error-handling, try-catch, exit-code, debugging]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Квиз: Ошибки и отладка

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что ловит `catch`?

<details><summary>Ответ</summary>

Terminating-ошибки.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как превратить ошибку в terminating?

<details><summary>Ответ</summary>

`-ErrorAction Stop`.

</details>

## 3. 🟢 Когда выполняется `finally`?

<details><summary>Ответ</summary>

Всегда.

</details>

## 4. 🟢 Что вывел первый случай?

<details><summary>Ответ</summary>

Ошибку и «continued».

</details>

## 5. 🟡 Значение `$LASTEXITCODE`?

<details><summary>Ответ</summary>

3.

</details>

## 6. 🟡 Было ли исключение от внешней программы?

<details><summary>Ответ</summary>

Нет.

</details>

## 7. 🟡 Сколько ошибок собрано?

<details><summary>Ответ</summary>

2.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: пустой `catch`

<details><summary>Ответ</summary>

Сбой скрыт.

</details>

## 9. 🔴 Наследует ли модуль preference скрипта?

<details><summary>Ответ</summary>

Нет.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Спроектируйте безопасный backup

<details><summary>Ответ</summary>

Stop, копия, проверка, потом удаление, код выхода.

</details>
