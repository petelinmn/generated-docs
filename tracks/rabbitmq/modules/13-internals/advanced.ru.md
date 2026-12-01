---
title: "Внутреннее устройство: продвинутый уровень"
lang: ru
track: rabbitmq
kind: module
doc: advanced
slug: 13-internals
part: 3
tags: [rabbitmq,erlang,khepri,quorum-queue,message-store,memory]
versions: "RabbitMQ 4.4.1; Erlang/OTP 29; AMQP 0-9-1; Python pika 1.5.0"
status: draft
updated: 2026-12-01
---

# Внутреннее устройство: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Где лежат сообщения

У classic-очередей два места хранения: небольшие сообщения пишутся в хранилище самой очереди, крупные — в общее хранилище виртуального хоста. Порог задаёт `queue_index_embed_msgs_below`, по умолчанию 4096 байт вместе со свойствами и заголовками.

Замер размеров каталогов (в КиБ):

| Что опубликовано | `queues` | `msg_store_persistent` | `quorum` |
|---|---|---|---|
| до публикации | 68 | 8 | 172 |
| 2000 × 1 КБ в classic | 2412 | 8 | 172 |
| ещё 100 × 100 КБ в classic | 2416 | 9788 | 172 |
| ещё 2000 × 1 КБ в quorum | 2416 | 9788 | 2612 |

Мелкие сообщения увеличили `queues`, крупные — общее хранилище, quorum-очередь писала в свой журнал.

## Перезапуск

В долговечную очередь опубликованы два сообщения: временное (`delivery_mode=1`) и постоянное (`delivery_mode=2`). После `docker restart` в очереди осталось только постоянное:
```text
b'persistent' False
```

`False` — это `redelivered`: сообщение не доставлялось до перезапуска.

## Имя узла и данные

Имя узла по умолчанию — `rabbit@<имя хоста>`, и каталог данных назван так же. Проверка с томом Docker:

1. узел с `--hostname one`, объявлена очередь `keep`;
2. новый контейнер на том же томе с `--hostname two` — список очередей **пуст**;
3. снова `--hostname one` — очередь `keep` на месте.

Данные не удалялись: узел с новым именем создал новый пустой каталог. Поэтому задавайте `--hostname` постоянным.

## Память

`rabbitmq-diagnostics memory_breakdown` разбивает память по категориям: `queue_procs`, `quorum_queue_procs`, `connection_channels`, `binary`, `metadata_store` и другие. Пороги тревог в 4.4.1 по умолчанию:
```bash
docker exec rabbit rabbitmqctl eval 'application:get_env(rabbit, vm_memory_high_watermark).'   # {ok,0.6}
docker exec rabbit rabbitmqctl eval 'application:get_env(rabbit, disk_free_limit).'            # {ok,50000000}
```

Что происходит при тревогах — в [модуле 10](../10-performance/advanced.ru.md).
