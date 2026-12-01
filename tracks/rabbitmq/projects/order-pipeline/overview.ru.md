---
title: "Проект: конвейер заказов"
lang: ru
track: rabbitmq
kind: project
doc: overview
slug: order-pipeline
part: 3
tags: [rabbitmq,topic-exchange,outbox,retry,idempotent-consumer]
versions: "RabbitMQ 4.4.1; Python"
status: draft
updated: 2026-12-01
---

# Проект: конвейер заказов

🌐 **Русский** · [English](overview.en.md)

> Несколько сервисов обмениваются событиями о заказах через topic-обменник и переживают сбои без потерь и двойного списания.

**Закрепляет:** [маршрутизацию](../../modules/02-exchanges-and-routing/overview.ru.md), [надёжность](../../modules/05-reliability/overview.ru.md), [типы очередей](../../modules/07-queue-types/overview.ru.md), [outbox](../../recipes/outbox/overview.ru.md), [повторы](../../recipes/task-queue-with-retries/overview.ru.md), [мониторинг](../../modules/09-monitoring/overview.ru.md)
**Время:** ~10 ч

## Требования

### Обязательные

- Сервис заказов пишет заказ и событие `order.created` через outbox.
- Оплата и склад получают событие из своих quorum-очередей.
- Оплата идемпотентна по `message_id`.
- Неудачи повторяются с задержкой, затем уходят в parking-очередь.
- Уведомления подписаны на `order.*`.

### Дополнительные

- Prometheus-метрики и тревога на рост parking-очереди.
- Отдельные пользователи с минимальными правами.
- Кластер из трёх узлов и остановка одного под нагрузкой.

## Архитектура

```mermaid
flowchart LR
  O[orders + outbox] --> X{{orders topic}}
  X --> P[payments]
  X --> S[stock]
  X --> N[notifications]
  P --> X
```

## Этапы

1. Топология и права.
2. Outbox и relay.
3. Идемпотентные потребители.
4. Повторы и parking.
5. Отказы: перезапуск брокера, падение потребителя.

## Критерии готовности

- После `docker restart` во время нагрузки ни один заказ не потерян.
- Принудительный повтор события не создаёт второе списание.
- «Ядовитое» сообщение оказывается в parking и не блокирует остальные.
- README объясняет запуск и гарантии.

## Подсказки

<details><summary>Застрял на этапе 3</summary>

Уникальное ограничение на `message_id` и запись эффекта в одной транзакции.

</details>

<details><summary>Застрял на этапе 5</summary>

Подтверждения издателя на всех публикациях и ручной ack после фиксации.

</details>

## Связанные материалы

- [Платёжная система](../../../system-design/recipes/payment-system/overview.ru.md)
- [Kafka](../../../kafka/overview.ru.md)
