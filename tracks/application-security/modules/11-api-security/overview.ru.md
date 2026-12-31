---
title: "Безопасность API"
lang: ru
track: application-security
kind: module
doc: overview
slug: 11-api-security
part: 3
levels: [1, 2, 3, 4]
tags: [security, application-security, api-security, rate-limiting, owasp]
versions: ".NET 11, OWASP API Security Top 10 2023"
status: draft
updated: 2026-12-14
---

# Безопасность API

🌐 **Русский** · [English](overview.en.md)

## Коротко

API отдаёт данные и действия напрямую: интерфейса, который «не показал бы кнопку», нет. Главные риски — доступ к чужим объектам и полям, отсутствие лимитов и забытые версии. Для этого есть отдельный список OWASP API Security Top 10.

## Ключевые идеи

- Права проверяют на объект, на поле и на функцию.
- Любой ресурс ограничен: частота, размер страницы, тело, время.
- Возвращай только нужные поля.
- Знай все свои конечные точки и версии.
- Ответам чужих API тоже нельзя доверять.

## Минимальный пример

```python
def page_size(requested):
    return max(1, min(requested or 20, 100))

print(page_size(1000000), page_size(-5), page_size(None))
```

```text
100 1 20
```

## Когда применять, а когда нет

- ✅ Для публичных и внутренних API.
- ❌ Не считай API закрытым, потому что его адрес «никто не знает».

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | чем API отличается от сайта, права на объекты и поля |
| [2. Продвинутая теория](advanced.ru.md) | лимиты, инвентаризация, чужие API |
| [3. Экспертная теория](expert.ru.md) | GraphQL и gRPC, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn application-security 11-api-security level 5` |
| 6. Тесты | ещё не создан — `/learn application-security 11-api-security level 6` |

## Связанные материалы

- Пререквизиты: [05 · Контроль доступа](../05-access-control/overview.ru.md), [06 · SSRF](../06-ssrf/overview.ru.md)
- Проектирование: [проектирование API](../../../system-design/modules/05-api-design/overview.ru.md), [REST](../../../software-design/modules/15-rest-architecture/overview.ru.md)
- Лимиты: [rate limiting в ASP.NET Core](../../../csharp/recipes/rate-limiting/overview.ru.md), [распределённый rate limiter](../../../system-design/recipes/distributed-rate-limiter/overview.ru.md)
- Следующий шаг: [12 · Бизнес-логика и гонки](../12-business-logic-and-races/overview.ru.md)
- [Идентификация · Токены и JWT](../../../identity/modules/04-tokens-and-jwt/overview.ru.md)
- [Идентификация · OAuth 2.0](../../../identity/modules/06-oauth2/overview.ru.md)
- [Идентификация · Аутентификация API и сервисов](../../../identity/modules/10-service-authentication/overview.ru.md)
- [08 · Аутентификация и авторизация (FastAPI)](../../../fastapi/modules/08-security/overview.ru.md)
- Со стороны дизайна API: [REST API · Безопасность](../../../rest/modules/10-security/overview.ru.md)
