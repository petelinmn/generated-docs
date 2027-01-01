---
title: "Roslyn"
lang: ru
track: roslyn
kind: track
doc: overview
slug: roslyn
tags: [csharp, roslyn, analyzers, source-generators]
versions: ".NET 11, Microsoft.CodeAnalysis"
default_level: 4
status: draft
updated: 2026-12-31
---

# Roslyn

🌐 **Русский** · [English](overview.en.md)

## Коротко

Roslyn — компилятор [C#](../csharp/overview.ru.md), доступный как библиотека: синтаксические деревья, семантическая модель и точки расширения. На нём пишут анализаторы, исправления кода и генераторы исходников.

**Пререквизиты:** C#: модули 01–12, 20.

## Как читать трек

Модули читаются по порядку: в каждом сначала `basics`, затем по желанию `advanced`, `expert`, квиз и упражнения. Сквозной пример — набор правил и генераторов для кода интернет-магазина.

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| SDK | .NET 11 |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |
| Запустить пример | консольный проект с пакетом `Microsoft.CodeAnalysis.CSharp`; анализаторы и генераторы — библиотека `netstandard2.0` |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Компилятор как библиотека](modules/01-compiler-pipeline/overview.ru.md) — этапы компиляции, `Compilation`, диагностики
- [02 · Синтаксические деревья](modules/02-syntax-trees/overview.ru.md) — узлы, токены, trivia, обход
- [03 · Семантическая модель](modules/03-semantic-model/overview.ru.md) — символы, типы, привязка имён
- [04 · Изменение кода](modules/04-rewriting-code/overview.ru.md) — неизменяемые деревья, `SyntaxRewriter`, `SyntaxFactory`

### Часть 2. Продвинутые темы

- [05 · Анализаторы](modules/05-analyzers/overview.ru.md) — `DiagnosticAnalyzer`, регистрация действий, настройка правил
- [06 · Исправления кода](modules/06-code-fixes/overview.ru.md) — `CodeFixProvider`, массовое исправление
- [07 · Инкрементальные генераторы](modules/07-source-generators/overview.ru.md) — конвейер, `ForAttributeWithMetadataName`, вывод файлов
- [08 · Тестирование](modules/08-testing/overview.ru.md) — тесты анализаторов и генераторов, снимки

### Часть 3. Темы для опытных

- [09 · Производительность](modules/09-performance/overview.ru.md) — кэширование в генераторах, равенство моделей, память
- [10 · Упаковка и распространение](modules/10-packaging/overview.ru.md) — NuGet, `.editorconfig`, версии компилятора и IDE
- [11 · Перехватчики и скрипты](modules/11-interceptors-and-scripting/overview.ru.md) — interceptors, Scripting API, компиляция в памяти
- [12 · Инструменты над решением](modules/12-tooling/overview.ru.md) — `MSBuildWorkspace`, массовый рефакторинг

## Связанные треки

- [C#](../csharp/overview.ru.md)

## Источники

- [The .NET Compiler Platform SDK](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/)
- [Incremental generators](https://github.com/dotnet/roslyn/blob/main/docs/features/incremental-generators.md)
