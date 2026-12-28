---
title: "Упражнения: партиционирование и шардирование"
lang: ru
track: databases-internals
kind: module
doc: exercises
slug: 12-partitioning-and-sharding
part: 3
tags: [partitioning, sharding, partition-pruning, consistent-hashing, hash-partitioning, range-partitioning, shard-key, scatter-gather, postgres-fdw, hotspot]
status: draft
updated: 2026-12-28
---

# Упражнения: партиционирование и шардирование

🌐 **Русский** · [English](exercises.en.md)

Задачи на проектирование и проверку в СУБД; ответы — под спойлерами.

## 1. Список партиций

Создайте таблицу, партиционированную по списку стран (`PARTITION BY LIST (country)`), с партицией по умолчанию. Покажите отсечение.

<details><summary>Подсказка</summary>

`FOR VALUES IN ('NL', 'DE')`.

</details>

<details><summary>Решение</summary>

`CREATE TABLE t (id int, country text) PARTITION BY LIST (country); CREATE TABLE t_eu PARTITION OF t FOR VALUES IN ('NL','DE'); CREATE TABLE t_other PARTITION OF t DEFAULT;` — `EXPLAIN … WHERE country = 'NL'` читает одну партицию.

</details>

## 2. Рандеву-хеширование

Как при рандеву-хешировании выбирается узел и какая доля ключей переедет при добавлении узла по сравнению с кольцом?

<details><summary>Подсказка</summary>

Узел для ключа — тот, у кого наибольшее значение `hash(key, node)`.

</details>

<details><summary>Решение</summary>

Переедет ≈ 1/(N+1) ключей, все — на новый узел; кольцо не нужно, но выбор узла стоит O(N).

</details>

## 3. Соль для горячей точки

Измените диапазонное шардирование так, чтобы новые записи с растущими ключами распределялись по 4 шардам, и объясните, что станет с чтением.

<details><summary>Подсказка</summary>

Добавьте к ключу префикс `hash(key) % 4`.

</details>

<details><summary>Решение</summary>

Составной ключ `(hash(key) % 4, key)` распределяет запись поровну; диапазонный запрос теперь идёт ко всем 4 шардам с последующим слиянием.

</details>

## 4. Свой каталог

Опишите схему шардирования на основе каталога «ключ → шард» и два её недостатка.

<details><summary>Подсказка</summary>

Что произойдёт при потере каталога?

</details>

<details><summary>Решение</summary>

Таблица соответствий хранится отдельно и кешируется клиентами; позволяет переносить отдельные ключи. Минусы: каталог — единая точка отказа и узкое место; его нужно реплицировать и согласовывать.

</details>
