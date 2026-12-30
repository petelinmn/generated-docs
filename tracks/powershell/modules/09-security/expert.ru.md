---
title: "Безопасность: экспертная теория"
lang: ru
track: powershell
kind: module
doc: expert
slug: 09-security
part: 3
tags: [powershell, security, secrets, injection, code-signing, logging]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Безопасность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Журналы

Script Block Logging, Module Logging и транскрипты пишут выполненное; секрет в тексте скрипта попадёт в них.

## Режимы языка

Constrained Language Mode вместе с политикой приложений (WDAC, AppLocker) ограничивает доступные типы. JEA даёт пользователю узкий набор команд.

> ⚠️ Проверить: журналирование, режимы языка и JEA здесь не настраивались.

## Подвохи

- `SecureString` на не-Windows не шифруется в памяти.
- `-ExecutionPolicy Bypass` обходит политику: она не защита.
- Экранирование руками ненадёжно; есть `[System.Management.Automation.Language.CodeGeneration]`.
- `-WhatIf` работает только там, где его реализовали.

## Компромиссы

Удобство администратора против минимальных прав.

## Code review

Плохо:

```powershell
$password = 'P@ssw0rd'
Invoke-Expression "Get-Content reports\$($Request.name)"
```

Замечания: секрет в коде; имя отчёта может выполнить команду или выйти из папки.

Лучше: секрет из хранилища; `Get-Content -LiteralPath` с проверкой имени по списку. Фрагмент не запускался.

## Чек-лист code review

- Нет ли секретов в коде и выводе?
- Есть ли `Invoke-Expression`?
- Поддерживают ли удаления `-WhatIf`?
- Какие права нужны на самом деле?

## Вопросы с собеседований

**1. Что такое инъекция?**

<details><summary>Ответ</summary>

Данные выполняются как код.

</details>

**2. Защищает ли `SecureString`?**

<details><summary>Ответ</summary>

Только от случайного показа.

</details>

**3. Почему `iex` опасен?**

<details><summary>Ответ</summary>

Выполняет любой текст.

</details>

**4. Что делает `-WhatIf`?**

<details><summary>Ответ</summary>

Описывает без выполнения.

</details>

**5. Как добавить его функции?**

<details><summary>Ответ</summary>

`SupportsShouldProcess`.

</details>

**6. Где хранить секреты?**

<details><summary>Ответ</summary>

В хранилище.

</details>

**7. Политика выполнения — защита?**

<details><summary>Ответ</summary>

Нет.

</details>

**8. Что такое JEA?**

<details><summary>Ответ</summary>

Ограниченный набор команд по ролям.

</details>

**9. Зачем подпись?**

<details><summary>Ответ</summary>

Проверить автора и неизменность.

</details>

**10. Что попадает в журналы?**

<details><summary>Ответ</summary>

Текст выполненного кода.

</details>

## Шпаргалка

- Секрет из хранилища, ввод параметром, `-WhatIf`.

## Связанные материалы

- [Identity](../../../identity/overview.ru.md)

## Источники

- [SecretManagement](https://learn.microsoft.com/powershell/utility-modules/secretmanagement/overview)
- [about_Signing](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_signing)
