---
title: "Упражнения: внутреннее устройство"
lang: ru
track: rabbitmq
kind: module
doc: exercises
slug: 13-internals
part: 3
tags: [rabbitmq,erlang,khepri,quorum-queue,message-store,memory]
versions: "RabbitMQ 4.4.1; Erlang/OTP 29; AMQP 0-9-1; Python pika 1.5.0"
status: draft
updated: 2026-12-01
---

# Упражнения: внутреннее устройство

🌐 **Русский** · [English](exercises.en.md)

> Только на одноразовом брокере.

## 1. 🟢 Найдите каталог данных

**Задача:** выведите содержимое каталога данных узла.

<details><summary>Решение</summary>

`docker exec learn-rabbit sh -c 'ls /var/lib/rabbitmq/mnesia/rabbit@$(hostname)'` — каталоги из таблицы в [основах](basics.ru.md#каталог-данных).

</details>

## 2. 🟡 Влияние имени хоста

**Задача:** повторите опыт с томом и двумя значениями `--hostname`.

<details><summary>Решение</summary>

`docker volume create rmqvol`, затем `docker run -d --name r --hostname one -v rmqvol:/var/lib/rabbitmq rabbitmq:4-management`, объявите долговечную очередь, удалите контейнер и запустите с `--hostname two`. В конце `docker rm -f r; docker volume rm rmqvol`.

</details>

## 3. 🟡 Постоянные и временные сообщения

**Задача:** опубликуйте по одному, перезапустите брокер и прочитайте очередь.

<details><summary>Решение</summary>

Останется только сообщение с `delivery_mode=2`, `redelivered=False`.

</details>

## 4. 🔴 Стоимость очереди

**Задача:** измерьте число процессов до и после объявления 100 очередей, затем удалите их.

<details><summary>Решение</summary>

`rabbitmqctl -q eval 'erlang:system_info(process_count).'` до и после; в замере разница 200.

</details>
