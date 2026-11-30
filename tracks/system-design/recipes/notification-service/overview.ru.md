---
title: "Проектирование сервиса уведомлений"
lang: ru
track: system-design
kind: recipe
doc: overview
slug: notification-service
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [notifications,idempotency,retry,backoff,queue,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Проектирование сервиса уведомлений

🌐 **Русский** · [English](overview.en.md)

## Коротко

Как спроектировать надёжную отправку email, SMS и push: приём, очереди, повторы, настройки и отказы.

## Ключевые идеи

- Принимайте быстро (`202`), отправляйте асинхронно.
- Ключ идемпотентности против дублей.
- Повторы только для временных ошибок, с паузой и пределом.
- Срочное отделено от массового.
- Ровно один раз у внешнего провайдера не гарантируется.

## Минимальный пример

```csharp
var intake = new Intake();
intake.Submit(new("order-1", "ann", "paid"));   // Accepted
intake.Submit(new("order-1", "ann", "paid"));   // Duplicate
```

## Когда применять, а когда нет

- ✅ Несколько сервисов и каналов.
- ❌ Одно редкое письмо: достаточно фоновой задачи.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | требования, оценки, приём |
| [2. Продвинутая теория](advanced.ru.md) | схема, повторы, настройки, приоритеты |
| [3. Экспертная теория](expert.ru.md) | отказы, метрики, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | [code/Examples](code/Examples/Ex02_Retry.cs) |
| 6. Тесты | [code/Tests](code/Tests/NotifyTests.cs): `dotnet test` в `code/` |

## Связанные материалы

- Пререквизиты: [сообщения и события](../../modules/08-messaging-and-events/overview.ru.md)
- Рядом: [лента новостей](../news-feed/overview.ru.md), [мессенджер](../chat-messenger/overview.ru.md)
