---
title: "Transactional outbox"
lang: ru
track: postgresql
kind: recipe
doc: overview
slug: outbox
part: 3
levels: [1, 2, 3, 4]
tags: [transactional-outbox,messaging,idempotency,skip-locked]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-12-01
---

# Transactional outbox

🌐 **Русский** · [English](overview.en.md)

## Коротко

Outbox надёжно публикует события: событие пишется в таблицу той же транзакцией, что и данные, а relay отправляет его в брокер.

## Ключевые идеи

- Нет двойной записи.
- `FOR UPDATE SKIP LOCKED` для нескольких работников.
- Доставка минимум один раз, потребитель идемпотентен.
- Порядок `id` не равен порядку фиксации.

## Минимальный пример

```sql
BEGIN;
INSERT INTO orders (total) VALUES (10);
INSERT INTO outbox (topic, payload) VALUES ('order.created', '{"total": 10}');
COMMIT;
```

## Когда применять, а когда нет

- ✅ Изменение данных должно порождать событие без потерь.
- ❌ Потеря события допустима, и проще отправить после коммита.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Минимальное решение](basics.ru.md) | таблица и транзакция |
| [2. Production](advanced.ru.md) | relay и идемпотентность |
| [3. Масштаб](expert.ru.md) | порядок, альтернативы, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn postgresql outbox level 5` |
| 6. Тесты | ещё не созданы — `/learn postgresql outbox level 6` |

## Связанные материалы

- Пререквизиты: [транзакции](../../modules/06-transactions/overview.ru.md)
- То же в других треках: [распределённые транзакции](../../../system-design/modules/10-distributed-transactions/overview.ru.md), [доставка в Kafka](../../../kafka/modules/05-delivery-semantics/overview.ru.md)
- [Рецепт: outbox с RabbitMQ](../../../rabbitmq/recipes/outbox/overview.ru.md)
- Приём событий и данных PostgreSQL в ClickHouse: [Интеграции](../../../clickhouse/modules/13-integrations/overview.ru.md)
