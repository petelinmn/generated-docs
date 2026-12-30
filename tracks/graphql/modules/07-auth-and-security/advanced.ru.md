---
title: "Доступ и безопасность: продвинутая теория"
lang: ru
track: graphql
kind: module
doc: advanced
slug: 07-auth-and-security
part: 2
tags: [graphql, authorization, security, depth-limit, rate-limiting]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Доступ и безопасность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Оценка стоимости

Каждому полю дают вес, спискам — множитель по `first`: `products(first: 100) { reviews(first: 50) }` стоит порядка 100 × 50. Бюджет тратится на клиента за интервал.

## CSRF

Если аутентификация по cookie, не принимайте мутации через `GET` и «простые» типы содержимого.

## Интроспекция и подсказки

В закрытом API их можно отключить для уменьшения утечки, не считая это защитой.

## Частые ошибки

- ❌ Авторизация по имени операции: его задаёт клиент.

## Связанные материалы

- [Безопасность инфраструктуры](../../../infrastructure-security/overview.ru.md)

## Источники

- [OWASP API Security Top 10](https://owasp.org/API-Security/)
- [graphql-js: MaxIntrospectionDepthRule](https://www.graphql-js.org/api-v16/validation/)
