---
title: "Проектирование подсказок в поиске"
lang: ru
track: system-design
kind: recipe
doc: overview
slug: search-autocomplete
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [autocomplete,trie,caching,top-k,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Проектирование подсказок в поиске

🌐 **Русский** · [English](overview.en.md)

## Коротко

Как отвечать на каждую набранную букву: префиксное дерево с готовым топом и фоновое обновление.

## Ключевые идеи

- Считать заранее, читать из памяти.
- Топ в узлах дерева.
- Новая версия индекса подменяется целиком.
- Фильтрация нежелательного.

## Минимальный пример

```csharp
var index = new SuggestionIndex([new("cat", 30), new("car", 10)], size: 5);
var suggestions = index.Suggest("ca");
```

## Когда применять, а когда нет

- ✅ Огромный поток коротких запросов.
- ❌ Небольшой каталог: хватит поиска по префиксу в базе.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | требования, оценки, дерево |
| [2. Продвинутая теория](advanced.ru.md) | схема, обновление |
| [3. Экспертная теория](expert.ru.md) | шарды, тренды, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | [code/Examples](code/Examples/Ex01_Trie.cs) |
| 6. Тесты | [code/Tests](code/Tests/SuggestTests.cs): `dotnet test` в `code/` |

## Связанные материалы

- Пререквизиты: [кэширование](../../modules/03-caching/overview.ru.md)
- Рядом: [сервис такси](../ride-hailing/overview.ru.md), [видеохостинг](../video-platform/overview.ru.md)
