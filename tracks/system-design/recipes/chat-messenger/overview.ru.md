---
title: "Проектирование мессенджера"
lang: ru
track: system-design
kind: recipe
doc: overview
slug: chat-messenger
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [chat,websocket,ordering,presence,idempotency,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Проектирование мессенджера

🌐 **Русский** · [English](overview.en.md)

## Коротко

Как спроектировать чат: постоянные соединения, порядок и повторы, присутствие, отметки прочтения, отказы.

## Ключевые идеи

- Порядок — на чат, номер выдаёт сервер.
- `clientId` против дублей.
- Сначала сохранить, потом доставить.
- Отметки — водяные знаки.
- Клиент обнаруживает пропуски и синхронизируется.

## Минимальный пример

```csharp
var chat = new Conversation();
var sent = chat.Append(Guid.NewGuid(), "ann", "hi");
var missed = chat.After(seq: 0);
```

## Когда применять, а когда нет

- ✅ Двусторонний обмен в реальном времени.
- ❌ Редкие уведомления в одну сторону: проще push или SSE.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | требования, оценки, протокол, порядок |
| [2. Продвинутая теория](advanced.ru.md) | схема, присутствие, отметки, группы |
| [3. Экспертная теория](expert.ru.md) | пропуски, кластер, отказы, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | [code/Examples](code/Examples/Ex01_Conversation.cs) |
| 6. Тесты | [code/Tests](code/Tests/ChatTests.cs): `dotnet test` в `code/` |

## Связанные материалы

- Пререквизиты: [репликация и партиционирование](../../modules/06-replication-and-partitioning/overview.ru.md)
- Рядом: [лента новостей](../news-feed/overview.ru.md), [сервис уведомлений](../notification-service/overview.ru.md)
