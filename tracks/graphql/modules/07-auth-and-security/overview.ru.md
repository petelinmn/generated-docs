---
title: "Доступ и безопасность"
lang: ru
track: graphql
kind: module
doc: overview
slug: 07-auth-and-security
part: 2
levels: [1, 2, 3, 4]
tags: [graphql, authorization, security, depth-limit, rate-limiting]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Доступ и безопасность

🌐 **Русский** · [English](overview.en.md)

## Коротко

Один адрес и свободный запрос требуют прав на уровне данных и ограничения стоимости запроса.

## Ключевые идеи

- Аутентификация — до GraphQL, авторизация — там, где берутся данные.
- Права проверяют на каждом пути к объекту.
- Глубину и стоимость ограничивают до выполнения.
- Скрытая интроспекция — не защита.

## Минимальный пример

```js
validate(schema, document, [...specifiedRules, depthLimit(10)]);
```

## Когда это нужно

- ✅ Любой сервер, доступный не только своему коду.
- ❌ Считать фронтенд защитой.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | аутентификация в context, права на полях, лимит глубины, подсказки схемы |
| [2. Продвинутая теория](advanced.ru.md) | стоимость, тайм-ауты, интроспекция |
| [3. Экспертная теория](expert.ru.md) | атаки и защита, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn graphql 07-auth-and-security level 5` |
| 6. Тесты | ещё не создан — `/learn graphql 07-auth-and-security level 6` |

## Связанные материалы

- Раньше: [04 · Резолверы](../04-resolvers/overview.ru.md)
- Дальше: [08 · Подписки](../08-subscriptions/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md), [Identity](../../../identity/overview.ru.md)
