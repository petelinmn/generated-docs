---
title: "Квиз: репликация и шардирование"
lang: ru
track: clickhouse
kind: module
doc: quiz
slug: 11-replication-and-sharding
part: 3
tags: [clickhouse, replication, sharding, clickhouse-keeper, distributed-table, quorum]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Квиз: репликация и шардирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Чем отличаются шарды и реплики?

a) это синонимы / they are synonyms
b) шарды — разные данные, реплики — копии / shards hold different data, replicas copies
c) реплики — разные данные / replicas hold different data

<details><summary>Ответ</summary>

**b.** Шарды масштабируют объём, реплики защищают от отказа.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что выведет код на двух шардах с ключом `id`?

```sql
SET distributed_ddl_output_mode = 'none';
DROP DATABASE IF EXISTS shop ON CLUSTER learn_shards SYNC;
CREATE DATABASE shop ON CLUSTER learn_shards;
CREATE TABLE shop.q ON CLUSTER learn_shards (id UInt32) ENGINE = MergeTree ORDER BY id;
CREATE TABLE shop.q_all ON CLUSTER learn_shards AS shop.q
ENGINE = Distributed(learn_shards, shop, q, id);
INSERT INTO shop.q_all SELECT number FROM numbers(7) SETTINGS distributed_foreground_insert = 1;
SELECT (SELECT count() FROM shop.q) AS local, count() AS total FROM shop.q_all;
```

<details><summary>Ответ</summary>

`4, 7`: чётные 0, 2, 4, 6 — на первом шарде, всего семь строк.

→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что хранит ClickHouse Keeper?

a) копии всех данных / copies of all data
b) метаданные и журнал репликации / metadata and the replication log
c) результаты запросов / query results

<details><summary>Ответ</summary>

**b.** Части реплики передают друг другу напрямую.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что делает `ON CLUSTER`?

a) реплицирует строки / replicates rows
b) выполняет DDL на всех узлах кластера / runs DDL on every node of the cluster
c) создаёт `Distributed` / creates a `Distributed` table

<details><summary>Ответ</summary>

**b.** Репликацию строк даёт только движок `Replicated…`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что означает успех вставки в `Distributed` при настройках по умолчанию?

a) строки на всех шардах / the rows are on all shards
b) часть строк может ждать отправки в локальной очереди / some rows may be waiting in a local queue
c) строки на двух репликах / the rows are on two replicas

<details><summary>Ответ</summary>

**b.** `distributed_foreground_insert = 0`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Какие утверждения о репликации верны? (несколько)

a) вставлять можно на любую реплику / you can insert on any replica
b) она асинхронна / it is asynchronous
c) `DROP PARTITION` реплицируется / `DROP PARTITION` is replicated
d) она заменяет резервные копии / it replaces backups

<details><summary>Ответ</summary>

**a, b, c.** Именно из-за пункта c репликация не является резервной копией.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Найди проблему: события шардируются по `toYYYYMM(ts)`.

<details><summary>Ответ</summary>

Все текущие вставки идут на один шард, остальные простаивают; запросы по свежим данным тоже нагружают только его. Ключ должен распределять запись равномерно, например хеш пользователя.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Вставка с `insert_quorum = 2` вернула таймаут. Что с данными?

a) точно отменены / certainly rolled back
b) статус неизвестен, на первой реплике могут быть / status unknown, they may be on the first replica
c) точно записаны на две / certainly written to two

<details><summary>Ответ</summary>

**b.** Повтори тот же блок — дедупликация защитит.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему `SELECT` по `Distributed` внезапно стал возвращать числа вдвое меньше без ошибок?

<details><summary>Ответ</summary>

Вероятно включён `skip_unavailable_shards`, и один из двух шардов недоступен. Другие причины: очередь отправки не доставлена или вставки идут мимо `Distributed`. Проверь `system.clusters`, `system.distribution_queue` и счётчики по `_shard_num`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос: 20 ТБ событий, рост 100 ГБ в день, отчёты по клиентам, допустима потеря одного сервера. Опиши топологию.

<details><summary>Ключевые пункты ответа</summary>

- Оценить сжатый объём и нагрузку: сколько шардов действительно нужно.
- Минимум 2 реплики на шард, в разных зонах; 3 отдельных узла Keeper.
- Ключ шардирования — хеш клиента (проверить перекос), `ORDER BY` с клиентом в начале.
- Запись крупными блоками с повторами; `Distributed` только для чтения или с синхронной вставкой.
- Отдельно: резервные копии, TTL или холодное хранилище, мониторинг очередей и отставания.

→ [Экспертная теория](expert.ru.md)

</details>
