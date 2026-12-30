---
title: "Основы PowerShell: продвинутая теория"
lang: ru
track: powershell
kind: module
doc: advanced
slug: 01-powershell-basics
part: 1
tags: [powershell, cmdlet, help, provider, execution-policy]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Основы PowerShell: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Политика выполнения

Определяет, какие файлы скриптов запускаются на Windows: `Restricted`, `AllSigned`, `RemoteSigned`, `Unrestricted`, `Bypass`. Это защита от случайного запуска, а не граница безопасности.

```powershell
Get-ExecutionPolicy -List
```

> ⚠️ Проверить: изменение политики здесь не выполнялось.

## Профили

`$PROFILE` — скрипт, выполняющийся при старте. В автоматизации отключается `-NoProfile`.

## Модули

`Find-Module`, `Install-Module`, `Save-Module`, `Import-Module`, `Get-Module -ListAvailable`.

## Лучшие практики

- `#Requires -Version 7.0` в начале скрипта.

## Частые ошибки

- ❌ Устанавливать модули из галереи без проверки издателя.

## Связанные материалы

- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [about_Execution_Policies](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_execution_policies)
- [about_Profiles](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_profiles)
