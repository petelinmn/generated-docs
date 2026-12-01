---
title: "Проект: сервис заказов"
lang: ru
track: mssql
kind: project
doc: overview
slug: order-service
part: 2
tags: [mssql,order-service,transactions,indexes,execution-plan]
versions: "SQL Server 2022 (16.x), .NET 11"
status: draft
updated: 2026-12-01
---

# Проект: сервис заказов

🌐 **Русский** · [English](overview.en.md)

> База и небольшой .NET-сервис заказов: схема, оформление без перепродажи, быстрые выборки и эксплуатационный минимум.

**Закрепляет модули:** [03 · DDL](../../modules/03-data-modeling-ddl/overview.ru.md), [05 · Индексы](../../modules/05-indexes/overview.ru.md), [06 · Транзакции](../../modules/06-transactions/overview.ru.md), [09 · Планы](../../modules/09-performance-plans/overview.ru.md), [12 · Копии](../../modules/12-backups-and-recovery/overview.ru.md), [Dapper](../../libraries/dapper/overview.ru.md), [Очередь заданий](../../recipes/job-queue/overview.ru.md)
**Время:** ~12 ч

## Требования

### Обязательные

- Таблицы товаров, остатков, заказов и позиций с ключами и ограничениями.
- Оформление заказа одной транзакцией: остаток не уходит в минус при параллельных запросах.
- Идемпотентность по ключу запроса.
- Список заказов клиента с keyset-пагинацией.
- Outbox: событие о заказе в той же транзакции и воркер, который его забирает.
- Схема меняется нумерованными скриптами.

### Дополнительные

- Row-Level Security по клиенту.
- Отчёт на columnstore.
- Копия и восстановление на момент времени, описанные как процедура.

## Архитектура

```mermaid
flowchart LR
  API[".NET API"] --> DB[("SQL Server")]
  DB --> O["outbox table"]
  W["worker"] --> O
```

## Этапы

1. Схема и скрипты миграций.
2. Оформление заказа и тест на параллельность.
3. Пагинация и индексы, измерение logical reads.
4. Outbox и воркер.
5. Копии и восстановление.

## Критерии готовности

- Тест со 100 параллельными заказами на 10 единиц товара даёт ровно 10 успешных.
- Повтор запроса с тем же ключом не создаёт второй заказ.
- Для основных запросов приложены планы и число чтений.
- README с запуском в Docker.

## Подсказки

<details><summary>Застрял на этапе 2</summary>

`UPDATE ... SET qty -= @n WHERE id = @id AND qty >= @n` и проверка числа строк.

</details>

<details><summary>Застрял на этапе 4</summary>

Захват записей с `UPDLOCK, READPAST` и идемпотентный получатель.

</details>

## Связанные материалы

- [Платёжная система](../../../system-design/recipes/payment-system/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
