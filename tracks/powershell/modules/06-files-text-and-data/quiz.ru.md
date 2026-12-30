---
title: "Квиз: Файлы, текст и данные"
lang: ru
track: powershell
kind: module
doc: quiz
slug: 06-files-text-and-data
part: 2
tags: [powershell, csv, json, regex, encoding, rest]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Квиз: Файлы, текст и данные

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Чем читать CSV?

<details><summary>Ответ</summary>

`Import-Csv`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Тип `Qty` после чтения?

<details><summary>Ответ</summary>

Строка.

</details>

## 3. 🟢 `"2" + "1"`?

<details><summary>Ответ</summary>

`21`.

</details>

## 4. 🟢 Что стало с вложенным объектом при `-Depth 2`?

<details><summary>Ответ</summary>

Превратился в имя типа.

</details>

## 5. 🟡 Как получить группу `id`?

<details><summary>Ответ</summary>

`$Matches.id`.

</details>

## 6. 🟡 Сколько байт у «чай» в UTF-8?

<details><summary>Ответ</summary>

6.

</details>

## 7. 🟡 Что вернул REST в `$reply`?

<details><summary>Ответ</summary>

Массив из двух.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: JSON склейкой строк

<details><summary>Ответ</summary>

Нет экранирования.

</details>

## 9. 🔴 Как прочитать `a[1].txt`?

<details><summary>Ответ</summary>

`-LiteralPath`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Спроектируйте выгрузку отчёта в API

<details><summary>Ответ</summary>

Типы, `-Depth`, заголовок, тайм-аут, повторы.

</details>
