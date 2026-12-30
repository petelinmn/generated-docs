---
title: "Словарь терминов: PowerShell"
lang: ru
track: powershell
kind: track
doc: glossary
slug: powershell
tags: [powershell, glossary]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Словарь терминов: PowerShell

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Командлет

<!-- match: ~командлет, ~командлеты, ~командлета, ~командлетов, ~командлетом, ~командлетам, ~cmdlet -->

Команда PowerShell с именем вида «Глагол-Существительное», возвращающая объекты. [Подробнее](modules/01-powershell-basics/basics.ru.md)

## Провайдер

<!-- match: ~провайдер, ~провайдеры, ~провайдера, ~провайдеров -->

Представляет хранилище (файлы, переменные окружения) в виде диска с общими командами. [Подробнее](modules/01-powershell-basics/basics.ru.md)

## Политика выполнения

<!-- match: ~политика выполнения, ~политику выполнения, ~политики выполнения, ~политикой выполнения -->

Настройка Windows, какие файлы скриптов запускать; защита от случайности, а не граница безопасности. [Подробнее](modules/01-powershell-basics/basics.ru.md)

## Вычисляемое свойство

<!-- match: ~вычисляемое свойство, ~вычисляемые свойства, ~вычисляемых свойств, ~вычисляемым свойством -->

Свойство, заданное в `Select-Object` таблицей с именем и выражением. [Подробнее](modules/02-pipeline-and-objects/basics.ru.md)

## Интерполяция

<!-- match: ~интерполяция, ~интерполяции, ~интерполяцию -->

Подстановка значений переменных и выражений в строку в двойных кавычках. [Подробнее](modules/03-language/basics.ru.md)

## Splatting

<!-- match: ~splatting, `splatting` -->

Передача параметров команде одной таблицей: `@params`. [Подробнее](modules/04-scripts-and-functions/basics.ru.md)

## Terminating error

<!-- match: ~terminating, ~прерывающая ошибка, ~прерывающие ошибки -->

Ошибка, прерывающая выполнение и перехватываемая `catch`. [Подробнее](modules/05-errors-and-debugging/basics.ru.md)

## Pester

<!-- match: =Pester, `Pester` -->

Фреймворк тестов PowerShell с блоками `Describe`, `It`, `Should`. [Подробнее](modules/07-modules-and-testing/basics.ru.md)

## PSScriptAnalyzer

<!-- match: =PSScriptAnalyzer, `PSScriptAnalyzer` -->

Статический анализатор скриптов PowerShell. [Подробнее](modules/07-modules-and-testing/basics.ru.md)

## Runspace

<!-- match: ~runspace -->

Отдельное окружение выполнения PowerShell внутри процесса. [Подробнее](modules/08-remoting-and-parallelism/basics.ru.md)

## Инъекция в скрипт

<!-- match: ~инъекция, ~инъекции, ~инъекцию -->

Ситуация, когда внешние данные выполняются как код, например через `Invoke-Expression`. [Подробнее](modules/09-security/basics.ru.md)
