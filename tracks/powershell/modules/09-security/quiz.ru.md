---
title: "Квиз: Безопасность"
lang: ru
track: powershell
kind: module
doc: quiz
slug: 09-security
part: 3
tags: [powershell, security, secrets, injection, code-signing, logging]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Квиз: Безопасность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что выводит `"$secure"`?

<details><summary>Ответ</summary>

Имя типа.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Можно ли получить пароль из `PSCredential`?

<details><summary>Ответ</summary>

Да.

</details>

## 3. 🟢 Что напечатал инъекционный ввод?

<details><summary>Ответ</summary>

`INJECTED`.

</details>

## 4. 🟢 Что сделал тот же ввод параметром?

<details><summary>Ответ</summary>

Остался текстом.

</details>

## 5. 🟡 Что даёт `SupportsShouldProcess`?

<details><summary>Ответ</summary>

`-WhatIf` и `-Confirm`.

</details>

## 6. 🟡 Удалил ли вызов с `-WhatIf` файл?

<details><summary>Ответ</summary>

Нет.

</details>

## 7. 🟡 Где не хранить пароль?

<details><summary>Ответ</summary>

В скрипте и git.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: `irm url | iex`

<details><summary>Ответ</summary>

Выполняет неизвестный код.

</details>

## 9. 🔴 Защищает ли `Export-Clixml` секрет на Linux?

<details><summary>Ответ</summary>

Нет.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Спроектируйте скрипт очистки

<details><summary>Ответ</summary>

Минимальные права, `-WhatIf`, журнал, без секретов.

</details>
