---
title: "Квиз: Модули и тесты"
lang: ru
track: powershell
kind: module
doc: quiz
slug: 07-modules-and-testing
part: 2
tags: [powershell, modules, pester, psscriptanalyzer, testing]
versions: "PowerShell 7.7, Pester 6.3, PSScriptAnalyzer 1.25"
status: draft
updated: 2026-12-30
---

# Квиз: Модули и тесты

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Расширение файла модуля?

<details><summary>Ответ</summary>

`.psm1`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что объявляет манифест?

<details><summary>Ответ</summary>

Версию и экспорт.

</details>

## 3. 🟢 Как запустить тесты?

<details><summary>Ответ</summary>

`Invoke-Pester`.

</details>

## 4. 🟢 Где загружать модуль в тесте?

<details><summary>Ответ</summary>

В `BeforeAll`.

</details>

## 5. 🟡 Сколько тестов дал `-ForEach`?

<details><summary>Ответ</summary>

Два.

</details>

## 6. 🟡 Что анализатор нашёл в строке 1?

<details><summary>Ответ</summary>

Пароль открытым текстом.

</details>

## 7. 🟡 Почему тесты падали с `0.9`?

<details><summary>Ответ</summary>

`double` вместо `decimal`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: тест без `Should`

<details><summary>Ответ</summary>

Ничего не проверяет.

</details>

## 9. 🔴 Какая версия Pester встроена в Windows?

<details><summary>Ответ</summary>

Старая 3.4.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Спроектируйте конвейер модуля

<details><summary>Ответ</summary>

Анализатор, тесты, версия, публикация.

</details>
