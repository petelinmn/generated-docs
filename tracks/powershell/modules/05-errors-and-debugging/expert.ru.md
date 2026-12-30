---
title: "Ошибки и отладка: экспертная теория"
lang: ru
track: powershell
kind: module
doc: expert
slug: 05-errors-and-debugging
part: 2
tags: [powershell, error-handling, try-catch, exit-code, debugging]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Ошибки и отладка: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Виды terminating

`throw` прерывает весь скрипт; `$PSCmdlet.ThrowTerminatingError()` — команду. Их распространение различается, поэтому в модулях задают `-ErrorAction Stop` явно.

## ErrorRecord

`Exception`, `CategoryInfo`, `FullyQualifiedErrorId`, `TargetObject`, `ScriptStackTrace`.

## Подвохи

- `$?` отражает только последнюю команду.
- `$ErrorActionPreference` функции модуля не наследуется от вызывающего скрипта.
- `return` в `finally` запрещён.
- Вывод, уже отданный до ошибки, остаётся.

## Компромиссы

Остановиться на первой против обработать всё и отчитаться.

## Code review

Плохо:

```powershell
try { Copy-Item data backup } catch {}
Remove-Item old-backup -Recurse
```

Замечания: ошибка копирования не поймается и тем более не остановит удаление.

Лучше: `Copy-Item … -ErrorAction Stop`, `catch` с `throw`, удаление только после проверки копии. Фрагмент не запускался.

## Чек-лист code review

- Ловятся ли non-terminating?
- Проверяются ли коды выхода?
- Нет ли пустых `catch`?
- Что после ошибки опасно?

## Вопросы с собеседований

**1. Два вида ошибок?**

<details><summary>Ответ</summary>

terminating и non-terminating.

</details>

**2. Как поймать non-terminating?**

<details><summary>Ответ</summary>

`-ErrorAction Stop`.

</details>

**3. Что в `$_` в catch?**

<details><summary>Ответ</summary>

ErrorRecord.

</details>

**4. `$?`?**

<details><summary>Ответ</summary>

Успех последней команды.

</details>

**5. `$LASTEXITCODE`?**

<details><summary>Ответ</summary>

Код внешней программы.

</details>

**6. Что делает `finally`?**

<details><summary>Ответ</summary>

Выполняется всегда.

</details>

**7. `throw` без аргумента?**

<details><summary>Ответ</summary>

Повторно бросает.

</details>

**8. StrictMode?**

<details><summary>Ответ</summary>

Ловит обращения к отсутствующему.

</details>

**9. `-ErrorVariable`?**

<details><summary>Ответ</summary>

Собирает ошибки.

</details>

**10. Почему `exit` в функции плох?**

<details><summary>Ответ</summary>

Закрывает сеанс.

</details>

## Шпаргалка

- `Stop` + `try` для командлетов, `$LASTEXITCODE` для программ.

## Связанные материалы

- [Наблюдаемость](../../../observability/overview.ru.md)

## Источники

- [Set-StrictMode](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/set-strictmode)
- [about_Debuggers](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_debuggers)
