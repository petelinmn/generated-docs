---
title: "Логи и обработка ошибок: продвинутая теория"
lang: ru
track: application-security
kind: module
doc: advanced
slug: 13-logging-and-errors
part: 3
tags: [security, application-security, logging, error-handling, audit]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Логи и обработка ошибок: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Оповещения

Лог, который никто не читает, не защищает. Правила замечают всплески: много отказов входа, много `403` и `404` от одного пользователя, новые администраторы.

```python
from collections import deque

class Alerts:
    def __init__(self, limit, window):
        self.limit, self.window, self.events = limit, window, {}

    def failed(self, key, now):
        q = self.events.setdefault(key, deque())
        q.append(now)
        while q[0] <= now - self.window:
            q.popleft()
        return len(q) >= self.limit

a = Alerts(limit=3, window=60)
print([a.failed("eve", t) for t in (0, 10, 20, 100)])
```

```text
[False, False, True, False]
```

## Ответы об ошибках

```csharp
builder.Services.AddProblemDetails();
app.UseExceptionHandler();
app.MapGet("/fail", string () => throw new InvalidOperationException("Password for db is s3cr3t"));
```

В рабочей среде клиент получает `500` с телом `application/problem+json` из полей:

```text
type, title, status, traceId
Internal Server Error
```

Сообщения исключения там нет, а `traceId` позволяет найти подробности в логе.

## Отказ в безопасное состояние

- Ошибка или тайм-аут проверки прав означает отказ.
- Транзакция откатывается целиком, а не частично.
- Неизвестное значение перечисления отклоняется.
- Ресурсы освобождаются: иначе ошибки превращаются в отказ в обслуживании.

## Лучшие практики

- Централизованный сбор: локальный файл атакующий сотрёт.
- Права на чтение логов ограничены, срок хранения задан.
- Синхронизированное время на всех машинах.
- Проверяй, что оповещения действительно приходят.

## Частые ошибки

- ❌ Логировать тело запроса целиком → ✅ выбранные поля.
- ❌ Сотни ложных оповещений → ✅ настроить пороги, иначе их отключат.
- ❌ Ловить всё и продолжать → ✅ продолжать только то, что понимаешь.

## Связанные материалы

- [Наблюдаемость в C#](../../../csharp/modules/22-observability/overview.ru.md)

## Источники

- [ASP.NET Core: Handle errors](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling)
- [OWASP Top 10:2025, A10](https://top10.owasp.org/2025/A10_2025-Mishandling_of_Exceptional_Conditions)
- [OWASP: Error Handling Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Error_Handling_Cheat_Sheet.html)
