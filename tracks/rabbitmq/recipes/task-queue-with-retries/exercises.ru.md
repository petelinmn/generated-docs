---
title: "Упражнения: повторы"
lang: ru
track: rabbitmq
kind: recipe
doc: exercises
slug: task-queue-with-retries
part: 2
tags: [rabbitmq,work-queue,retry,dead-letter-exchange,quorum-queue,backoff]
versions: "RabbitMQ 4.4.1; pika 1.5.0"
status: draft
updated: 2026-12-01
---

# Упражнения: повторы

🌐 **Русский** · [English](exercises.en.md)

## 1. 🟢 Запустите решение

**Задача:** запустите пример и посмотрите parking-очередь.

<details><summary>Решение</summary>

`rabbitmqctl list_queues name messages` показывает 1 сообщение в `tasks.parking`.

</details>

## 2. 🟡 Растущая пауза

**Задача:** повторы через 1, 10 и 60 секунд.

<details><summary>Решение</summary>

Три retry-очереди с разными `x-message-ttl`; в `on_message` выбирайте имя по номеру попытки: `("tasks.retry.1s", "tasks.retry.10s", "tasks.retry.60s")[attempt - 1]`.

</details>

## 3. 🟡 Постоянные ошибки

**Задача:** `ValueError` отправлять сразу в parking.

<details><summary>Решение</summary>

Отдельная ветка `except ValueError:` с `target = "tasks.parking"` перед общим `except Exception`.

</details>

## 4. 🔴 Встроенный повтор с DLX

**Задача:** настройте отложенный повтор так, чтобы после лимита сообщение попадало в parking.

<details><summary>Решение</summary>

К аргументам из [продвинутой теории](advanced.ru.md#встроенный-отложенный-повтор-43) добавьте `"x-dead-letter-exchange": ""` и `"x-dead-letter-routing-key": "tasks.parking"`.

</details>
