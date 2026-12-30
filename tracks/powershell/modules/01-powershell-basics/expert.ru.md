---
title: "Основы PowerShell: экспертная теория"
lang: ru
track: powershell
kind: module
doc: expert
slug: 01-powershell-basics
part: 1
tags: [powershell, cmdlet, help, provider, execution-policy]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Основы PowerShell: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Как разрешается имя

При одинаковых именах порядок: псевдоним → функция → командлет → внешняя программа. Поэтому функция может перекрыть команду.

## Режимы разбора

После имени команды слова считаются аргументами; в выражениях — значениями и операторами. Отсюда `Write-Output 2+2` печатает `2+2`, а `2+2` — `4`.

## Внешние программы

`&` вызывает по пути в переменной; `--%` прекращает разбор остатка строки.

## Подвохи

- `echo`, `sort`, `where` — псевдонимы, а не программы.
- Скрипт без пути не запускается: нужен `./`.
- Переносить строку обратным апострофом хрупко; лучше splatting.
- В 5.1 файл UTF-8 без метки читается как ANSI.

## Компромиссы

Удобство интерактива против однозначности скрипта.

## Code review

Плохо:

```powershell
gci | ? {$_.Length -gt 1mb} | % {del $_}
```

Замечания: псевдонимы и удаление без проверки.

Лучше: полные имена и сначала `Remove-Item -WhatIf`. Фрагмент не запускался.

## Чек-лист code review

- Нет ли псевдонимов?
- Указана ли требуемая версия?
- Явна ли кодировка, если нужна 5.1?

## Вопросы с собеседований

**1. Что такое командлет?**

<details><summary>Ответ</summary>

Команда вида Глагол-Существительное на .NET или скрипте.

</details>

**2. Как найти команду?**

<details><summary>Ответ</summary>

`Get-Command`.

</details>

**3. Как узнать свойства результата?**

<details><summary>Ответ</summary>

`Get-Member`.

</details>

**4. 5.1 против 7?**

<details><summary>Ответ</summary>

Разные среды и продукты.

</details>

**5. Что такое провайдер?**

<details><summary>Ответ</summary>

Хранилище в виде диска.

</details>

**6. Защищает ли политика выполнения?**

<details><summary>Ответ</summary>

Нет, это не граница.

</details>

**7. Зачем `-NoProfile`?**

<details><summary>Ответ</summary>

Воспроизводимость.

</details>

**8. Порядок разрешения имени?**

<details><summary>Ответ</summary>

alias, function, cmdlet, программа.

</details>

**9. Кодировка по умолчанию в 7?**

<details><summary>Ответ</summary>

UTF-8 без BOM.

</details>

**10. Как вызвать программу по пути в переменной?**

<details><summary>Ответ</summary>

`& $path`.

</details>

## Шпаргалка

- `Get-Command`, `Get-Help`, `Get-Member`.

## Связанные материалы

- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [about_Execution_Policies](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_execution_policies)
- [about_Profiles](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_profiles)
