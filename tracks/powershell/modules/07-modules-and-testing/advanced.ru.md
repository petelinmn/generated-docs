---
title: "Модули и тесты: продвинутая теория"
lang: ru
track: powershell
kind: module
doc: advanced
slug: 07-modules-and-testing
part: 2
tags: [powershell, modules, pester, psscriptanalyzer, testing]
versions: "PowerShell 7.7, Pester 6.3, PSScriptAnalyzer 1.25"
status: draft
updated: 2026-12-30
---

# Модули и тесты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Манифест

```powershell
New-ModuleManifest ./ShopTools/ShopTools.psd1 -RootModule ShopTools.psm1 -ModuleVersion 1.0.0 -FunctionsToExport Get-Discount
```

## Моки

```powershell
Mock Invoke-RestMethod { @{ status = 'Paid' } } -ModuleName ShopTools
Should -Invoke Invoke-RestMethod -ModuleName ShopTools -Times 1
```

> ⚠️ Проверить: манифест и моки здесь не запускались.

## Настройки анализатора

Файл `PSScriptAnalyzerSettings.psd1`; точечное подавление — `SuppressMessageAttribute` с обоснованием.

## Частые ошибки

- ❌ `FunctionsToExport = '*'` в манифесте.

## Связанные материалы

- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [Pester: Mocking](https://pester.dev/docs/usage/mocking)
- [New-ModuleManifest](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/new-modulemanifest)
