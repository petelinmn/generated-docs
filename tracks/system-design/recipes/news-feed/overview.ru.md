---
title: "Проектирование ленты новостей"
lang: ru
track: system-design
kind: recipe
doc: overview
slug: news-feed
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [news-feed,fan-out,pagination,caching,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Проектирование ленты новостей

🌐 **Русский** · [English](overview.en.md)

## Коротко

Как спроектировать ленту подписок: от требований и оценок до гибридного fan-out и отказов.

## Ключевые идеи

- Начинайте с требований и чисел.
- Push делает работу при записи, pull — при чтении.
- Знаменитости ломают чистый push: нужен гибрид.
- Страницы — по курсору.
- Входящие — кэш, который можно перестроить.

## Минимальный пример

```csharp
var feed = new HybridFeed(celebrityThreshold: 3);
feed.Follow("ann", "bob");
feed.Publish("bob", "hello");
var page = feed.Read("ann", limit: 20);
```

## Когда применять, а когда нет

- ✅ Подписки и поток событий для многих читателей.
- ❌ Маленькое приложение: хватит запроса `JOIN` с индексом.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | план проектирования, оценки, pull и push |
| [2. Продвинутая теория](advanced.ru.md) | гибрид, схема, узкие места |
| [3. Экспертная теория](expert.ru.md) | отказы, порядок, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | [code/Examples](code/Examples/Ex03_Hybrid.cs) |
| 6. Тесты | [code/Tests](code/Tests/FeedTests.cs): `dotnet test` в `code/` |

## Связанные материалы

- Пререквизиты: [процесс проектирования](../../modules/01-design-process/overview.ru.md)
- Дальше: [сервис уведомлений](../notification-service/overview.ru.md), [мессенджер](../chat-messenger/overview.ru.md)
