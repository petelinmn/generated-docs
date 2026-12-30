---
title: "Скрипты и функции: продвинутая теория"
lang: ru
track: powershell
kind: module
doc: advanced
slug: 04-scripts-and-functions
part: 1
tags: [powershell, functions, parameters, validation, scope]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Скрипты и функции: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Справка в комментариях

```powershell
<#
.SYNOPSIS
Returns the order total.
.EXAMPLE
Get-OrderTotal -Qty 2 -Price 4.5d
#>
```

## Splatting

`$p = @{ Qty = 2; Price = 4.5d }; Get-OrderTotal @p`.

## Профили

Функцию, нужную в каждом интерактивном сеансе, кладут в файл `$PROFILE`: он выполняется при старте. Скрипты не должны на него рассчитывать — их запускают с `-NoProfile`. Общий код скриптов оформляют [модулем](../07-modules-and-testing/overview.ru.md).

## Наборы параметров

`ParameterSetName` задаёт взаимоисключающие способы вызова.

## Switch

`[switch]$Force` — ключ без значения.

## Частые ошибки

- ❌ Глагол не из списка `Get-Verb`.

## Связанные материалы

- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [about_Comment_Based_Help](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_comment_based_help)
- [about_Splatting](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_splatting)
