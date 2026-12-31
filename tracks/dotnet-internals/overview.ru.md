---
title: "Внутреннее устройство .NET"
lang: ru
track: dotnet-internals
kind: track
doc: overview
slug: dotnet-internals
tags: [dotnet, clr, jit, gc, diagnostics]
versions: ".NET 11"
default_level: 4
status: draft
updated: 2026-12-31
---

# Внутреннее устройство .NET

🌐 **Русский** · [English](overview.en.md)

## Коротко

Трек о том, что происходит под кодом на [C#](../csharp/overview.ru.md): загрузка сборок, размещение объектов, JIT-компиляция, сборщик мусора, потоки и диагностика работающего приложения.

**Пререквизиты:** C#: модули 01–12, 18, 19.

## Как читать трек

Модули читаются по порядку: в каждом сначала `basics`, затем по желанию `advanced`, `expert`, квиз и упражнения. Сквозной пример — сервис заказов интернет-магазина, в котором ищут утечки и задержки.

## Окружение

| Что | Инструмент |
|---|---|
| SDK | .NET 11 |
| Диагностика | `dotnet-counters`, `dotnet-trace`, `dotnet-dump`, `dotnet-gcdump` |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |
| Запустить пример | `dotnet run app.cs` или `dotnet new console` |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Среда выполнения и IL](modules/01-runtime-and-il/overview.ru.md) — CLR, сборки, метаданные, чтение IL
- [02 · Загрузка сборок](modules/02-assembly-loading/overview.ru.md) — `AssemblyLoadContext`, разрешение зависимостей, выгрузка
- [03 · Типы в памяти](modules/03-type-system-and-layout/overview.ru.md) — заголовок объекта, таблица методов, выравнивание, упаковка
- [04 · JIT-компиляция](modules/04-jit/overview.ru.md) — многоуровневая компиляция, PGO, инлайнинг, чтение ассемблера

### Часть 2. Продвинутые темы

- [05 · Сборщик мусора](modules/05-gc/overview.ru.md) — поколения, LOH и POH, режимы, настройки
- [06 · Проблемы с памятью](modules/06-memory-problems/overview.ru.md) — утечки, финализаторы, фрагментация, анализ дампа
- [07 · Потоки и пул потоков](modules/07-threads-and-thread-pool/overview.ru.md) — очереди, голодание пула, блокировки в среде выполнения
- [08 · Устройство async](modules/08-async-internals/overview.ru.md) — конечный автомат, `ExecutionContext`, `ValueTask`

### Часть 3. Темы для опытных

- [09 · Исключения и стек](modules/09-exceptions-and-stacks/overview.ru.md) — раскрутка стека, цена исключений, аварийное завершение
- [10 · Инструменты диагностики](modules/10-diagnostics-tools/overview.ru.md) — EventPipe, трассы, дампы, контейнеры
- [11 · Native AOT и обрезка](modules/11-native-aot-and-trimming/overview.ru.md) — ограничения, предупреждения, размер и запуск
- [12 · Разбор инцидентов](modules/12-investigations/overview.ru.md) — высокий CPU, рост памяти, зависание: порядок действий

## Связанные треки

- [C#](../csharp/overview.ru.md)
- [Операционные системы](../operating-systems/overview.ru.md)
- [Наблюдаемость](../observability/overview.ru.md)

## Источники

- [.NET diagnostics](https://learn.microsoft.com/dotnet/core/diagnostics/)
- [Book of the Runtime](https://github.com/dotnet/runtime/tree/main/docs/design/coreclr/botr)
