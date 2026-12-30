---
title: "Квиз: Основы PowerShell"
lang: ru
track: powershell
kind: module
doc: quiz
slug: 01-powershell-basics
part: 1
tags: [powershell, cmdlet, help, provider, execution-policy]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Квиз: Основы PowerShell

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как названы командлеты?

<details><summary>Ответ</summary>

Глагол-Существительное.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что такое `ls`?

<details><summary>Ответ</summary>

Псевдоним `Get-ChildItem`.

</details>

## 3. 🟢 Где переменные окружения?

<details><summary>Ответ</summary>

Диск `Env:`.

</details>

## 4. 🟢 Как посмотреть примеры команды?

<details><summary>Ответ</summary>

`Get-Help … -Examples`.

</details>

## 5. 🟡 Что выведет `$PSVersionTable.PSEdition` в 7?

<details><summary>Ответ</summary>

`Core`.

</details>

## 6. 🟡 Чем отличался `Set-Content` в 5.1?

<details><summary>Ответ</summary>

Писал в ANSI.

</details>

## 7. 🟡 Есть ли `??` в 5.1?

<details><summary>Ответ</summary>

Нет.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: скрипт для CI без `-NoProfile`

<details><summary>Ответ</summary>

Зависит от профиля машины.

</details>

## 9. 🔴 Что вызовется при одноимённых функции и командлете?

<details><summary>Ответ</summary>

Функция.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как сделать скрипт переносимым между 5.1 и 7?

<details><summary>Ответ</summary>

Явная кодировка, без новых операторов, проверка в обеих.

</details>
