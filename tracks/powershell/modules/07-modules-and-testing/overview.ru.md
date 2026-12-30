---
title: "Модули и тесты"
lang: ru
track: powershell
kind: module
doc: overview
slug: 07-modules-and-testing
part: 2
levels: [1, 2, 3, 4]
tags: [powershell, modules, pester, psscriptanalyzer, testing]
versions: "PowerShell 7.7, Pester 6.3, PSScriptAnalyzer 1.25"
status: draft
updated: 2026-12-30
---

# Модули и тесты

🌐 **Русский** · [English](overview.en.md)

## Коротко

Модуль объединяет функции и объявляет, что доступно снаружи. Pester проверяет поведение, PSScriptAnalyzer — стиль и риски.

## Ключевые идеи

- `.psm1` — код, `.psd1` — манифест.
- Экспортируют только публичное.
- `Describe`, `It`, `Should`.
- Анализатор ловит типичные ошибки без запуска.

## Минимальный пример

```powershell
Describe 'Get-Discount' {
    It 'keeps a small total' { Get-Discount -Total 50 | Should -Be 50 }
}
```

## Когда это нужно

- ✅ Код, которым пользуются несколько скриптов или людей.
- ❌ Разовый скрипт на выброс.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | модуль, экспорт, Pester, анализатор |
| [2. Продвинутая теория](advanced.ru.md) | манифест, моки, галерея |
| [3. Экспертная теория](expert.ru.md) | структура и CI, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn powershell 07-modules-and-testing level 5` |
| 6. Тесты | ещё не создан — `/learn powershell 07-modules-and-testing level 6` |

## Связанные материалы

- Раньше: [04](../04-scripts-and-functions/overview.ru.md)
- Дальше: [08 · Удалённое управление](../08-remoting-and-parallelism/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)
