---
title: "Упражнения: репликация"
lang: ru
track: databases-internals
kind: module
doc: exercises
slug: 11-replication
part: 3
tags: [replication, streaming-replication, logical-replication, replication-lag, failover, synchronous-replication, replication-slot, read-your-writes, wal-shipping, logical-decoding]
status: draft
updated: 2026-12-28
---

# Упражнения: репликация

🌐 **Русский** · [English](exercises.en.md)

Задачи на разбор и проверку в СУБД; ответы — под спойлерами.

## 1. Монотонное чтение

Как направлять чтения клиента на реплики, чтобы время для него не шло назад? Объясните, почему способ работает.

<details><summary>Подсказка</summary>

Выбирайте реплику по хешу идентификатора клиента.

</details>

<details><summary>Решение</summary>

Один клиент всегда читает с одной реплики: её значение со временем только обновляется, поэтому он не увидит `v2`, а затем `v1`.

</details>

## 2. Кворум

Есть три реплики, и ведущий подтверждает запись после получения двумя из них. Найдите, сколько подтверждённых записей теряется при отказе ведущего и какая задержка записи.

<details><summary>Подсказка</summary>

Подтверждение приходит от второй по скорости реплики.

</details>

<details><summary>Решение</summary>

Подтверждение после 2 из 3 реплик: в любой выбранной «лучшей» реплике есть все подтверждённые записи; задержка равна второй по величине задержке доставки.

</details>

## 3. Мониторинг лага

Напишите запрос для реплики, показывающий отставание применения в байтах и признак паузы.

<details><summary>Подсказка</summary>

`pg_wal_lsn_diff`, `pg_last_wal_receive_lsn`, `pg_last_wal_replay_lsn`.

</details>

<details><summary>Решение</summary>

`SELECT pg_wal_lsn_diff(pg_last_wal_receive_lsn(), pg_last_wal_replay_lsn()) AS backlog_bytes, pg_is_wal_replay_paused() AS paused;`

</details>

## 4. Логическая подписка

Опишите шаги, чтобы реплицировать таблицу `orders` в другую базу, и что надо сделать с DDL при добавлении столбца.

<details><summary>Подсказка</summary>

`wal_level = logical`, публикация, таблица у подписчика, подписка.

</details>

<details><summary>Решение</summary>

`wal_level = logical`; `CREATE PUBLICATION … FOR TABLE orders`; создать такую же таблицу у подписчика; `CREATE SUBSCRIPTION …`. Новый столбец сначала добавляют у подписчика, затем у ведущего (DDL не реплицируется).

</details>
