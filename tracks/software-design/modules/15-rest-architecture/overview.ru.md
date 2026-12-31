---
title: "REST как архитектурный стиль"
lang: ru
track: software-design
kind: module
doc: overview
slug: 15-rest-architecture
part: 3
levels: [1, 2, 3, 4]
tags: [rest, hateoas, http-caching, etag, conditional-requests, richardson-maturity-model, api-versioning, long-running-operations, resource-modeling]
versions: "Python 3.12+ (examples run on 3.10); HTTP: RFC 9110, RFC 9111"
status: draft
updated: 2026-12-09
---

# REST как архитектурный стиль

🌐 **Русский** · [English](overview.en.md)

## Коротко

REST (representational state transfer) — не протокол и не стандарт, а **архитектурный стиль**: набор ограничений, которые Рой Филдинг описал в диссертации 2000 года на примере устройства Web. «REST API» в обиходе часто означает просто «JSON по HTTP», но стиль требует большего: ресурсы с адресами, единый интерфейс, отсутствие состояния на сервере между запросами, кэшируемость и гипермедиа — ответы, в которых сервер сам подсказывает клиенту следующие шаги. Этот модуль объясняет ограничения и то, что они дают архитектуре; практические приёмы проектирования API (идемпотентность, пагинация, ошибки) собраны в [проектировании API](../../../system-design/modules/05-api-design/overview.ru.md).

## Ключевые идеи

- Шесть ограничений: клиент-сервер, отсутствие состояния, кэширование, единый интерфейс, слоистая система, код по требованию (необязательное). Каждое покупается свойством: масштабируемость, простота, независимая эволюция.
- Единый интерфейс — центр стиля: идентификация ресурсов, работа через представления, самоописательные сообщения и гипермедиа как механизм состояния приложения (HATEOAS).
- **Модель зрелости Ричардсона** (уровни 0–3) показывает путь от «одного адреса и JSON» к ресурсам, методам HTTP и гипермедиа.
- Ресурс — это существительное предметной области («заказ»), а не вызов процедуры; действия моделируются состояниями и подресурсами.
- Кэширование и условные запросы (`ETag`, `If-None-Match`, `If-Match`) — часть стиля, а не оптимизация «на потом»; они же дают оптимистичную конкурентность.
- Долгие операции выражаются как ресурсы: `202 Accepted` и адрес статуса.
- Эволюция без поломок: совместимые изменения, согласование содержимого, заголовки `Deprecation` и `Sunset`.

## Минимальный пример

Один и тот же запрос «дай заказ 99» в стиле RPC поверх HTTP и в стиле REST. Во втором случае статус-код сам говорит, что произошло, и этому могут верить кэши, прокси и клиентские библиотеки:

```python
orders = {1: {"id": 1, "total": 40}}


def rpc_style(request):
    # one URL, one verb: even "not found" travels as 200 OK
    order = orders.get(request["id"])
    return 200, {"ok": order is not None, "order": order}


def rest_style(method, path):
    # the URL names the resource, the method the action, the status code the outcome
    order = orders.get(int(path.rsplit("/", 1)[1]))
    return (200, order) if order else (404, {"error": "not found"})


print(rpc_style({"action": "getOrder", "id": 99}))
print(rest_style("GET", "/orders/99"))
```

```text
(200, {'ok': False, 'order': None})
(404, {'error': 'not found'})
```

## Когда использовать и когда нет

- ✅ Публичные и межкомандные API, где клиентов много и они развиваются независимо.
- ✅ Когда нужны кэширование, прокси, балансировщики и инструменты вокруг HTTP «из коробки».
- ❌ Для внутренних вызовов с жёсткой схемой и стримингом удобнее RPC (gRPC), см. [обмен в реальном времени и RPC](../../../networks/modules/09-realtime-and-rpc/overview.ru.md).
- ❌ Для гибких выборок на стороне клиента рассматривают GraphQL; для команд и событий — очереди и [события](../../../system-design/modules/08-messaging-and-events/overview.ru.md).
- ⚠️ Полный HATEOAS (уровень 3) нужен не всегда: его цена и польза разобраны в [продвинутой теории](advanced.ru.md).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | ограничения Филдинга, модель Ричардсона, моделирование ресурсов, методы и статус-коды |
| [2. Продвинутая теория](advanced.ru.md) | гипермедиа и HATEOAS, кэширование и условные запросы, долгие операции, версионирование |
| [3. Экспертная теория](expert.ru.md) | справочник методов, статусов и заголовков, PATCH, подвохи, вопросы с собеседований |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не сгенерированы — `/learn software-design 15-rest-architecture level 5` |
| 6. Тесты | пока не сгенерированы — `/learn software-design 15-rest-architecture level 6` |

## Связанные материалы

- Пререквизиты: [HTTP](../../../networks/modules/05-http/overview.ru.md), [архитектурные шаблоны](../10-architectural-patterns/overview.ru.md)
- Рядом: [проектирование API](../../../system-design/modules/05-api-design/overview.ru.md), [паттерны доступа к данным](../09-data-access-patterns/overview.ru.md) (DTO), [минимальный API в ASP.NET Core](../../../csharp/modules/14-aspnet-core-minimal-api/overview.ru.md)
- Дальше: [архитектурные стили в system design](../../../system-design/modules/11-architecture-styles/overview.ru.md)
- Практика: [REST API · Ограничения REST](../../../rest/modules/02-rest-constraints/overview.ru.md)
