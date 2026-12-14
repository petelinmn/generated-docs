---
title: "SignalR и gRPC"
lang: ru
track: aspnet-core
kind: module
doc: overview
slug: 18-realtime-and-grpc
part: 3
levels: [1, 2, 3, 4]
tags: [aspnet-core, signalr, grpc, server-sent-events, websockets]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# SignalR и gRPC

🌐 **Русский** · [English](overview.en.md)

## Коротко

Обычный HTTP отвечает только на запрос. Для обновлений от сервера есть Server-Sent Events (поток в одну сторону) и SignalR (двусторонняя связь поверх WebSocket). gRPC — это вызовы по строгому контракту Protocol Buffers поверх HTTP/2, обычно между сервисами.

## Ключевые идеи

- SSE проще всего, когда клиенту нужно только получать.
- Хаб SignalR вызывает методы клиента, а клиент — методы хаба.
- Группы доставляют сообщение части клиентов.
- gRPC генерирует код из `.proto` и поддерживает потоки.
- Долгие соединения усложняют масштабирование.

## Минимальный пример

```csharp
app.MapHub<ChatHub>("/chat");

public class ChatHub : Hub
{
    public Task Send(string text) => Clients.All.SendAsync("message", text);
}
```

## Когда применять, а когда нет

- ✅ SignalR — чаты, уведомления, совместная работа; gRPC — быстрые внутренние вызовы.
- ❌ Для редких обновлений достаточно обычного опроса; gRPC из браузера напрямую не работает (нужен gRPC-Web).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | хаб SignalR, клиент, SSE |
| [2. Продвинутая теория](advanced.ru.md) | группы, gRPC-сервис и потоки |
| [3. Экспертная теория](expert.ru.md) | масштабирование, выбор транспорта, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn aspnet-core 18-realtime-and-grpc level 5` |
| 6. Тесты | ещё не создан — `/learn aspnet-core 18-realtime-and-grpc level 6` |

## Связанные материалы

- Пререквизиты: [04 · Minimal API](../04-minimal-apis/overview.ru.md), [16 · Kestrel и протоколы](../16-kestrel-and-protocols/overview.ru.md)
- Рецепты: [SignalR](../../../csharp/recipes/signalr-realtime/overview.ru.md), [gRPC](../../../csharp/recipes/grpc-service/overview.ru.md)
- Следующий шаг: [19 · Развёртывание и наблюдаемость](../19-deployment-and-observability/overview.ru.md)
