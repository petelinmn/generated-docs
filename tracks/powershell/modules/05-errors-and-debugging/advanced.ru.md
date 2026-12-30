---
title: "Ошибки и отладка: продвинутая теория"
lang: ru
track: powershell
kind: module
doc: advanced
slug: 05-errors-and-debugging
part: 2
tags: [powershell, error-handling, try-catch, exit-code, debugging]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Ошибки и отладка: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Отладка

`Write-Verbose`, `Write-Debug`, `Set-PSBreakpoint`, `Wait-Debugger`, отладчик VS Code; `Set-PSDebug -Trace 1` печатает строки по мере выполнения.

## Строгий режим

Запрещает обращаться к неприсвоенным переменным и несуществующим свойствам.

## Коды выхода скрипта

`exit 1` в скрипте виден вызывающему и CI; `pwsh -File` передаёт его дальше.

## Повторы

```powershell
foreach ($try in 1..3) {
    try { Invoke-Operation; break }
    catch { if ($try -eq 3) { throw }; Start-Sleep -Seconds (2 * $try) }
}
```

## Частые ошибки

- ❌ `throw $_.Exception.Message`: теряется исходная запись; пишите `throw`.

## Связанные материалы

- [Наблюдаемость](../../../observability/overview.ru.md)

## Источники

- [Set-StrictMode](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/set-strictmode)
- [about_Debuggers](https://learn.microsoft.com/powershell/module/microsoft.powershell.core/about/about_debuggers)
