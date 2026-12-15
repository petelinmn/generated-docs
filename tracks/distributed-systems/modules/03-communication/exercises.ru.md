---
title: "Упражнения: коммуникация"
lang: ru
track: distributed-systems
kind: module
doc: exercises
slug: 03-communication
part: 1
tags: [rpc, timeout, retry, exponential-backoff, jitter, circuit-breaker, load-shedding, retry-storm, delivery-semantics, idempotency, deadline]
status: draft
updated: 2026-12-15
---

# Упражнения: коммуникация

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Бюджет повторов

Добавьте в клиент токен-бакет: повторы разрешены, пока их доля ≤ 10% от запросов. Проверьте на симуляции с всплеском.

<details><summary>Подсказка</summary>

Токен выдаётся за каждый успешный запрос.

</details>

<details><summary>Решение</summary>

За 10 успешных — 1 токен; при массовом отказе токены кончаются и повторы прекращаются, нагрузка не удваивается.

</details>

## 2. Сброс по дедлайну

Передавайте в запросе дедлайн и пропускайте устаревшие на сервере. Сравните число впустую потраченных слотов.

<details><summary>Подсказка</summary>

Сравните `now` с `deadline` при извлечении.

</details>

<details><summary>Решение</summary>

`if now > deadline: skip` без траты слота: впустую потраченная работа падает с 18 400 до сотен.

</details>

## 3. Выключатель с окном

Измените выключатель: размыкать при доле ошибок ≥ 50% за последние 20 вызовов, а не при 3 подряд.

<details><summary>Подсказка</summary>

`collections.deque(maxlen=20)`.

</details>

<details><summary>Решение</summary>

Хранить результаты в `deque(maxlen=20)`; после каждого вызова считать долю; ложные срабатывания реже, чем при «3 подряд».

</details>

## 4. Хедж-запрос

Смоделируйте две реплики с длинным хвостом задержек и хеджирование на p95: как изменился p99?

<details><summary>Подсказка</summary>

Результат — минимум из двух задержек.

</details>

<details><summary>Решение</summary>

p99 падает заметно, нагрузка растёт примерно на 5%.

</details>
