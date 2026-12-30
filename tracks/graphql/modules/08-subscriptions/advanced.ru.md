---
title: "Подписки: продвинутая теория"
lang: ru
track: graphql
kind: module
doc: advanced
slug: 08-subscriptions
part: 2
tags: [graphql, subscriptions, websocket, sse, real-time]
versions: "graphql-js 17, Node.js 24"
status: draft
updated: 2026-12-30
---

# Подписки: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Восстановление после разрыва

Порядок: подписаться, затем запросить текущее состояние и отбросить устаревшие события по версии.

## Фильтрация

Подписка на тему `order:1` в шине дешевле, чем фильтр всех событий в каждом подписчике.

## Медленный потребитель

Очередь сообщений растёт; задайте предел и отключайте или отбрасывайте старые.

## Частые ошибки

- ❌ Одна подписка «на всё» с фильтрацией на клиенте.

## Связанные материалы

- [Микросервисы](../../../microservices/overview.ru.md)

## Источники

- [Spec: Subscription](https://spec.graphql.org/September2025/#sec-Subscription)
