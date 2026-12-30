---
title: "GraphQL"
lang: ru
track: graphql
kind: track
doc: overview
slug: graphql
tags: [graphql, api, schema, resolvers]
versions: "не зафиксированы"
default_level: 4
status: draft
updated: 2026-12-30
---

# GraphQL

🌐 **Русский** · [English](overview.en.md)

## Коротко

GraphQL — язык запросов к API и способ описать его типизированной схемой: клиент сам перечисляет нужные поля. Трек разбирает, как проектировать схему, реализовать сервер и не получить лавину запросов к базе.

> Пока это заготовка: есть только дорожная карта, модули не созданы. Версии инструментов фиксируются при создании первых модулей.

## Окружение

| Что | Инструмент |
|---|---|
| Язык и среда | Node.js или .NET SDK |
| Инструменты | Apollo Server или GraphQL Yoga; Hot Chocolate для .NET |
| Тесты | стандартный раннер языка (с уровня 6) |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Основы GraphQL](modules/01-graphql-basics/overview.ru.md) — зачем, запрос и ответ, сравнение с REST
- [02 · Схема и типы](modules/02-schema-and-types/overview.ru.md) — объекты, скаляры, списки и null, интерфейсы, union
- [03 · Запросы и мутации](modules/03-queries-and-mutations/overview.ru.md) — аргументы, переменные, фрагменты, ошибки
- [04 · Резолверы](modules/04-resolvers/overview.ru.md) — выполнение запроса, контекст, источники данных

### Часть 2. Продвинутые темы

- [05 · N+1 и DataLoader](modules/05-n-plus-one-and-dataloader/overview.ru.md) — пакетная загрузка и кеш на запрос
- [06 · Пагинация и дизайн схемы](modules/06-pagination-and-schema-design/overview.ru.md) — курсоры, connections, мутации с payload
- [07 · Доступ и безопасность](modules/07-auth-and-security/overview.ru.md) — авторизация по полям, лимиты глубины и стоимости
- [08 · Подписки](modules/08-subscriptions/overview.ru.md) — обновления в реальном времени и их цена

### Часть 3. Темы для опытных

- [09 · Кеширование и производительность](modules/09-caching-and-performance/overview.ru.md) — persisted queries, кеш клиента и HTTP
- [10 · Федерация и развитие](modules/10-federation-and-evolution/overview.ru.md) — несколько сервисов, deprecation, проверка изменений схемы

## Связанные треки

- [gRPC и Protocol Buffers](../grpc-and-protobuf/overview.ru.md) — другой контрактный подход
- [ASP.NET Core](../aspnet-core/overview.ru.md) — сервер на .NET
- [JavaScript](../javascript/overview.ru.md) — клиенты и сервер

## Источники

- [Learn GraphQL](https://graphql.org/learn/)
- [GraphQL specification](https://spec.graphql.org/)
- [Hot Chocolate documentation](https://chillicream.com/docs/hotchocolate)
