---
title: "Глобализация и локализация"
lang: ru
track: csharp
kind: module
doc: overview
slug: 09b-globalization-and-localization
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [globalization, localization, culture, resources, string-comparison]
versions: ".NET 11, C# 15"
status: verified
updated: 2026-12-30
---

# Глобализация и локализация

🌐 **Русский** · [English](overview.en.md)

## Коротко

Одна и та же программа печатает `1,234.50` у одного пользователя и `1 234,50` у другого. Глобализация (globalization) — код, который правильно работает с любой культурой; локализация (localization) — перевод текстов и ресурсов под конкретные языки.

## Ключевые идеи

- Для людей — культура пользователя, для машин — `CultureInfo.InvariantCulture`.
- `CurrentCulture` управляет форматами, `CurrentUICulture` — языком ресурсов.
- Идентификаторы сравнивают как `Ordinal`, тексты для людей — по правилам культуры.
- Переводы лежат в `.resx` и ищутся по цепочке `ru-RU` → `ru` → нейтральный.
- Правил множественного числа в .NET нет.

## Минимальный пример

```csharp
var price = 1234.5m;
var shown = price.ToString("N2", CultureInfo.GetCultureInfo("de-DE"));  // 1.234,50
var stored = price.ToString(CultureInfo.InvariantCulture);              // 1234.5
```

## Когда применять, а когда нет

- ✅ Любой вывод чисел и дат и любой разбор текста.
- ✅ Интерфейс больше чем на одном языке.
- ❌ Ресурсы для внутренних логов и сообщений только разработчикам.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | культуры, форматирование, ресурсы |
| [2. Продвинутая теория](advanced.ru.md) | сравнение и сортировка строк, множественное число, invariant-режим |
| [3. Экспертная теория](expert.ru.md) | ICU, поток культуры, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | [code/Examples/](code/Examples/): запускаемые примеры |
| 6. Тесты | [code/Tests/](code/Tests/): `dotnet test` в папке `code/` |

## Связанные материалы

- Пререквизиты: [02a · Строки и текст](../02a-strings-and-text/overview.ru.md), [09a · Дата и время](../09a-date-and-time/overview.ru.md)
- Дальше: [14 · Minimal API](../14-aspnet-core-minimal-api/overview.ru.md)
