---
title: "Федерация и развитие"
lang: ru
track: graphql
kind: module
doc: overview
slug: 10-federation-and-evolution
part: 3
levels: [1, 2, 3, 4]
tags: [graphql, federation, schema-evolution, deprecation, breaking-changes]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Федерация и развитие

🌐 **Русский** · [English](overview.en.md)

## Коротко

Схема развивается добавлением и устареванием, а не версиями. Федерация собирает одну схему из нескольких сервисов.

## Ключевые идеи

- Добавлять безопасно, удалять и менять типы — нет.
- `@deprecated` предупреждает заранее.
- Проверку изменений ставят в CI.
- Роутер делит запрос между сервисами.

## Минимальный пример

```js
findBreakingChanges(oldSchema, newSchema);
```

## Когда это нужно

- ✅ Схема с несколькими клиентами или командами.
- ❌ Федерация ради одной команды и одного сервиса.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | ломающие изменения, deprecation, проверка схемы |
| [2. Продвинутая теория](advanced.ru.md) | федерация, сущности, роутер |
| [3. Экспертная теория](expert.ru.md) | владение схемой, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn graphql 10-federation-and-evolution level 5` |
| 6. Тесты | ещё не создан — `/learn graphql 10-federation-and-evolution level 6` |

## Связанные материалы

- Раньше: [06](../06-pagination-and-schema-design/overview.ru.md)
- [Микросервисы](../../../microservices/overview.ru.md), [gRPC](../../../grpc-and-protobuf/overview.ru.md), [CI/CD](../../../cicd/overview.ru.md)
