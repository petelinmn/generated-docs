---
title: "Скрипты и функции: экспертная теория"
lang: ru
track: powershell
kind: module
doc: expert
slug: 04-scripts-and-functions
part: 1
tags: [powershell, functions, parameters, validation, scope]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Скрипты и функции: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Связывание параметров

Конвейерный ввод связывается по значению (`ValueFromPipeline`) или по имени свойства; преобразование типов происходит при связывании.

## Области

Динамические: функция видит переменные вызывающего. Dot-sourcing (`. ./file.ps1`) выполняет код в текущей области.

## Подвохи

- Без `[CmdletBinding()]` лишние аргументы молча попадают в `$args`.
- `return` выводит значение и выходит, но прежний вывод тоже остаётся.
- Значение по умолчанию не проверяется атрибутами `Validate*`.
- `[CmdletBinding()]` требует блока `param`.

## Компромиссы

Строгость объявлений против краткости.

## Code review

Плохо:

```powershell
function Report($d) { $list = @(); foreach ($x in $d) { $list += $x }; Write-Host $list }
```

Замечания: нет типов и проверок, `+=` в цикле, результат нельзя передать дальше.

Лучше: объявить параметры, выводить объекты по одному.

## Чек-лист code review

- Типы и проверки у параметров?
- Нет ли случайного вывода?
- Работает ли с конвейером?
- Одобренный глагол?

## Вопросы с собеседований

**1. Что даёт `CmdletBinding`?**

<details><summary>Ответ</summary>

Общие параметры и строгое связывание.

</details>

**2. `process`?**

<details><summary>Ответ</summary>

Выполняется на каждый объект.

</details>

**3. Что является выводом?**

<details><summary>Ответ</summary>

Всё незахваченное.

</details>

**4. Что делает dot-sourcing?**

<details><summary>Ответ</summary>

Выполняет в текущей области.

</details>

**5. Как изменить внешнюю переменную?**

<details><summary>Ответ</summary>

`$script:` или вернуть значение.

</details>

**6. `Write-Host` против вывода?**

<details><summary>Ответ</summary>

Только на экран.

</details>

**7. Как сделать параметр обязательным?**

<details><summary>Ответ</summary>

`Mandatory`.

</details>

**8. Что такое `[switch]`?**

<details><summary>Ответ</summary>

Флаг.

</details>

**9. Почему `f(1,2)` неверно?**

<details><summary>Ответ</summary>

Передаётся массив.

</details>

**10. Как принять объект по свойствам?**

<details><summary>Ответ</summary>

`ValueFromPipelineByPropertyName`.

</details>

## Шпаргалка

- `[CmdletBinding()] param(...) begin process end`.

## Связанные материалы

- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [about_Comment_Based_Help](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_comment_based_help)
- [about_Splatting](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_splatting)
