---
title: "Упражнения: изменение данных и движки семейства MergeTree"
lang: ru
track: clickhouse
kind: module
doc: exercises
slug: 08-updates-deletes-and-engines
part: 2
tags: [clickhouse, mutations, lightweight-delete, replacingmergetree, collapsingmergetree, final]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Упражнения: изменение данных и движки семейства MergeTree

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Последнее состояние устройства

**Задача:** Датчики присылают состояние. Нужна таблица, из которой можно получить последнее состояние каждого устройства, даже если сообщения приходят не по порядку.

**Ожидаемый результат:**

```text
┌─id─┬─temp─┐
│  1 │   22 │
│  2 │    5 │
└────┴──────┘
```

<details><summary>Подсказка</summary>

`ReplacingMergeTree` с временем измерения как версией.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE sensor (id UInt32, at DateTime('UTC'), temp Int16)
ENGINE = ReplacingMergeTree(at) ORDER BY id;

INSERT INTO sensor VALUES (1, '2026-12-08 10:05:00', 22), (2, '2026-12-08 10:00:00', 5);
INSERT INTO sensor VALUES (1, '2026-12-08 10:00:00', 20);

SELECT id, temp FROM sensor FINAL ORDER BY id;
```

```text
┌─id─┬─temp─┐
│  1 │   22 │
│  2 │    5 │
└────┴──────┘
```

Опоздавшее измерение с ранним временем не затёрло более свежее.

</details>

## 2. 🟡 Баланс без FINAL

**Задача:** Корзины меняются. Считай общую сумму всех корзин без `FINAL`, чтобы результат был верен до слияния.

**Ожидаемый результат:**

```text
┌─total─┬─carts─┐
│   130 │     1 │
└───────┴───────┘
```

<details><summary>Подсказка</summary>

`CollapsingMergeTree`: перед новой версией вставь старую со знаком `-1`.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE cart (id UInt32, total Int64, sign Int8)
ENGINE = CollapsingMergeTree(sign) ORDER BY id;

INSERT INTO cart VALUES (1, 100, 1), (2, 50, 1);
INSERT INTO cart VALUES (1, 100, -1), (1, 130, 1);
INSERT INTO cart VALUES (2, 50, -1);

SELECT sum(total * sign) AS total, sum(sign) AS carts FROM cart;
```

```text
┌─total─┬─carts─┐
│   130 │     1 │
└───────┴───────┘
```

Удаление корзины — это строка только со знаком `-1`.

</details>

## 3. 🔴 Удалить пользователя по-настоящему

**Задача:** Удали все события пользователя так, чтобы они исчезли и из файлов, и проверь это.

**Ожидаемый результат:**

```text
┌─rows─┬─of_user─┐
│  900 │       0 │
└──────┴─────────┘
```

<details><summary>Подсказка</summary>

`ALTER TABLE … DELETE` с `mutations_sync`, проверка с `apply_deleted_mask = 0`.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE audit (user_id UInt32, n UInt32) ENGINE = MergeTree ORDER BY (user_id, n);
INSERT INTO audit SELECT number % 10, number FROM numbers(1000);

ALTER TABLE audit DELETE WHERE user_id = 3 SETTINGS mutations_sync = 2;

SELECT count() AS rows, countIf(user_id = 3) AS of_user
FROM audit
SETTINGS apply_deleted_mask = 0;
```

```text
┌─rows─┬─of_user─┐
│  900 │       0 │
└──────┴─────────┘
```

Неактивные старые части удаляются с диска чуть позже; данные есть ещё в резервных копиях и в приёмниках представлений.

</details>
