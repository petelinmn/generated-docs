---
title: "03 · Транзакции"
lang: ru
track: rust-databases
kind: module
doc: overview
slug: 03-transactions
part: 1
levels: [1, 2, 3, 4]
tags: [rust, sqlx, transactions, isolation-levels, postgresql]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 03 · Транзакции

🌐 **Русский** · [English](overview.en.md)

> Транзакция делает несколько запросов одним целым. В sqlx она — значение: `commit` фиксирует, а уничтожение без `commit` откатывает.

## Коротко

Модуль разбирает оформление заказа, видимость изменений, потерянное обновление и повторы.

## Ключевые идеи

- `pool.begin()` закрепляет одно соединение за транзакцией.
- Ранний выход через `?` приводит к откату.
- Запрос через `&pool` в транзакцию не входит.
- Схема «прочитать, посчитать, записать» теряет обновления.
- Конфликт сериализации лечится повтором всей транзакции.

## Минимальный пример

```rust
let mut tx = pool.begin().await?;
sqlx::query("UPDATE products SET stock = stock - 1 WHERE id = 1").execute(&mut *tx).await?;
tx.commit().await?;
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| несколько связанных записей | транзакция |
| одно изменение | один `UPDATE` с условием |
| вызов внешнего сервиса | вне транзакции |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `begin`, `commit`, откат при `Drop` |
| [2. Продвинутая теория](advanced.ru.md) | потерянное обновление, изоляция, блокировка строк, повторы |
| [3. Экспертная теория](expert.ru.md) | точки сохранения, прерванная транзакция, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rust-databases 03-transactions level 5` |
| 6. Тесты | пока не создан — `/learn rust-databases 03-transactions level 6` |

## Связанные материалы

- [sqlx: запросы и пул](../01-sqlx-basics/overview.ru.md)
- [Проверка запросов при компиляции](../02-checked-queries/overview.ru.md)
- [Транзакции и изоляция (SQL)](../../../sql/modules/12-transactions-and-isolation/overview.ru.md)
- [Транзакции (Go)](../../../go-databases/modules/04-transactions/overview.ru.md)
