---
title: "PowerShell"
lang: ru
track: powershell
kind: track
doc: overview
slug: powershell
tags: [powershell, shell, scripting, automation]
versions: "PowerShell 7.7; Pester 6.3; PSScriptAnalyzer 1.25"
default_level: 4
status: draft
updated: 2026-12-30
---

# PowerShell

🌐 **Русский** · [English](overview.en.md)

## Коротко

PowerShell — оболочка и язык сценариев, где по конвейеру идут объекты, а не текст. Он работает на Windows, Linux и macOS. Трек учит писать скрипты, которым можно доверить администрирование.

## Как читать трек

Модули читаются по порядку: в каждом сначала `basics`, затем по желанию `advanced`, `expert`, квиз и упражнения. Сквозной пример — интернет-магазин «Лавка чая». Перед началом нужен PowerShell 7 (`pwsh`), модулю 07 — ещё модули `Pester` и `PSScriptAnalyzer`. Примеры проверены на PowerShell 7.7 в Windows; удалённое выполнение, подпись скриптов и изменение политики выполнения не запускались и помечены `⚠️ Проверить`. Незнакомые понятия объясняет [словарь трека](glossary.ru.md).

## Окружение

| Что | Инструмент |
|---|---|
| Язык и среда | PowerShell 7; отличия Windows PowerShell 5.1 отмечаются отдельно |
| Инструменты | PSScriptAnalyzer |
| Тесты | Pester (с уровня 6) |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Основы PowerShell](modules/01-powershell-basics/overview.ru.md) — командлеты, справка, провайдеры, политика выполнения
- [02 · Конвейер и объекты](modules/02-pipeline-and-objects/overview.ru.md) — `Where-Object`, `Select-Object`, `ForEach-Object`, форматирование
- [03 · Язык](modules/03-language/overview.ru.md) — переменные, типы, коллекции, строки, ветвления и циклы
- [04 · Скрипты и функции](modules/04-scripts-and-functions/overview.ru.md) — параметры, проверки, области видимости, профили

### Часть 2. Продвинутые темы

- [05 · Ошибки и отладка](modules/05-errors-and-debugging/overview.ru.md) — terminating и non-terminating, `try`, коды выхода
- [06 · Файлы, текст и данные](modules/06-files-text-and-data/overview.ru.md) — кодировки, CSV, JSON, регулярные выражения, REST
- [07 · Модули и тесты](modules/07-modules-and-testing/overview.ru.md) — модули, галерея, Pester, PSScriptAnalyzer

### Часть 3. Темы для опытных

- [08 · Удалённое управление и параллельность](modules/08-remoting-and-parallelism/overview.ru.md) — сеансы, SSH, задания, `ForEach-Object -Parallel`
- [09 · Безопасность](modules/09-security/overview.ru.md) — секреты, подпись скриптов, минимальные права, журналы

## Связанные треки

- [Linux](../linux/overview.ru.md) — оболочки на основе текста
- [C# и .NET](../csharp/overview.ru.md) — объекты, с которыми работает оболочка
- [CI/CD](../cicd/overview.ru.md) — скрипты в конвейерах
- [Rust: консольные утилиты](../rust-cli/overview.ru.md)

## Источники

- [PowerShell documentation](https://learn.microsoft.com/powershell/scripting/overview)
- [Pester](https://pester.dev/docs/quick-start)
- [PSScriptAnalyzer](https://learn.microsoft.com/powershell/utility-modules/psscriptanalyzer/overview)
