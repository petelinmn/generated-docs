---
title: "REST API"
lang: ru
track: rest
kind: track
doc: overview
slug: rest
tags: [rest, http, api-design, openapi]
versions: "HTTP semantics (RFC 9110), OpenAPI 3.x"
default_level: 4
status: draft
updated: 2026-12-31
---

# REST API

🌐 **Русский** · [English](overview.en.md)

## Коротко

REST — архитектурный стиль сетевых API поверх HTTP: ресурсы с адресами, единые методы и коды ответа, кэширование, отсутствие состояния сеанса на сервере. Трек разбирает проектирование такого API независимо от языка: от модели ресурсов до версионирования, защиты и эксплуатации.

**Пререквизиты:** базовое знакомство с клиент-серверной моделью; полезен трек [Сети](../networks/overview.ru.md).

## Как читать трек

Модули читаются по порядку: в каждом сначала `basics`, затем по желанию `advanced`, `expert`, квиз и упражнения. Сквозной пример — API интернет-магазина: товары, корзина, заказы, оплата.

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md).

## Окружение

| Что | Инструмент |
|---|---|
| Примеры | HTTP-запросы и ответы, описания OpenAPI, таблицы и диаграммы |
| Инструменты | `curl`; сервер для опытов описывается в модулях |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · HTTP для API](modules/01-http-basics/overview.ru.md) — запрос и ответ, методы, коды, заголовки, `curl`
- [02 · Ограничения REST](modules/02-rest-constraints/overview.ru.md) — клиент-сервер, отсутствие состояния, кэш, единый интерфейс, уровни зрелости
- [03 · Ресурсы и URI](modules/03-resource-modeling/overview.ru.md) — коллекции и элементы, связи, действия, которые не похожи на CRUD
- [04 · Методы и коды ответа](modules/04-methods-and-status-codes/overview.ru.md) — безопасность и идемпотентность, `PUT` и `PATCH`, выбор кода
- [05 · Представления](modules/05-representations/overview.ru.md) — JSON, согласование содержимого, имена, даты и деньги

### Часть 2. Продвинутые темы

- [06 · Ошибки](modules/06-errors/overview.ru.md) — Problem Details, ошибки проверки, что не раскрывать клиенту
- [07 · Коллекции](modules/07-collections/overview.ru.md) — пагинация по смещению и курсору, фильтры, сортировка, выбор полей
- [08 · Кэширование и конкурентность](modules/08-caching-and-concurrency/overview.ru.md) — `Cache-Control`, `ETag`, условные запросы, потерянное обновление
- [09 · Надёжность](modules/09-reliability/overview.ru.md) — ключи идемпотентности, повторы, лимиты частоты, долгие операции
- [10 · Безопасность](modules/10-security/overview.ru.md) — TLS, API-ключи и OAuth 2.0, доступ к чужим объектам, CORS

### Часть 3. Темы для опытных

- [11 · OpenAPI и контракт](modules/11-openapi-and-contracts/overview.ru.md) — сначала спецификация или сначала код, генерация клиентов
- [12 · Версионирование и эволюция](modules/12-versioning-and-evolution/overview.ru.md) — совместимые изменения, способы версионирования, вывод из эксплуатации
- [13 · События и вебхуки](modules/13-events-and-webhooks/overview.ru.md) — подписка, подпись, повторная доставка, SSE
- [14 · Ревью дизайна и альтернативы](modules/14-design-review/overview.ru.md) — чек-лист ревью API, сравнение с gRPC и GraphQL

## Связанные треки

- [ASP.NET Core](../aspnet-core/overview.ru.md)
- [Архитектура и system design](../system-design/overview.ru.md)
- [gRPC и Protocol Buffers](../grpc-and-protobuf/overview.ru.md)
- [GraphQL](../graphql/overview.ru.md)

## Источники

- [RFC 9110: HTTP Semantics](https://www.rfc-editor.org/rfc/rfc9110.html)
- [R. Fielding, chapter 5: REST](https://roy.gbiv.com/pubs/dissertation/rest_arch_style.htm)
