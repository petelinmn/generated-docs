---
title: "Внутреннее устройство: основы"
lang: ru
track: rabbitmq
kind: module
doc: basics
slug: 13-internals
part: 3
tags: [rabbitmq,erlang,khepri,quorum-queue,message-store,memory]
versions: "RabbitMQ 4.4.1; Erlang/OTP 29; AMQP 0-9-1; Python pika 1.5.0"
status: draft
updated: 2026-12-01
---

# Внутреннее устройство: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Выводы получены на одном узле `rabbitmq:4-management` (RabbitMQ 4.4.1) в Docker.

## Процессы Erlang

RabbitMQ работает в виртуальной машине Erlang. Её процессы — не процессы ОС: они лёгкие, не делят память и обмениваются сообщениями. Это даёт изоляцию: сбой при обслуживании одного канала не задевает остальные.

Объявление 100 classic-очередей увеличило число процессов узла на 200:
```bash
docker exec rabbit rabbitmqctl -q eval 'erlang:system_info(process_count).'
```

То есть очередь стоит памяти и процессов даже пустой.

## Хранилище метаданных

Описания виртуальных хостов, пользователей, обменников, очередей, привязок и политик хранятся в **Khepri** — древовидном хранилище, реплицируемом по Raft. Начиная с 4.3 это единственное хранилище метаданных; раньше использовалась Mnesia. Для изменения метаданных в кластере нужно большинство узлов.
```bash
docker exec rabbit rabbitmq-diagnostics metadata_store_status
```

На одном узле команда показывает состояние `leader`, членство `voter` и индексы журнала Raft.

## Каталог данных

В образе Docker данные лежат в `/var/lib/rabbitmq/mnesia/rabbit@<хост>/` (имя каталога `mnesia` историческое):

| Каталог | Что внутри |
|---|---|
| `coordination` | журналы Raft служебных систем |
| `rabbitmq_metadata` | данные Khepri |
| `msg_stores/vhosts/<id>` | сообщения classic-очередей, отдельно по каждому vhost |
| `quorum` | журналы quorum-очередей |

## Связанные материалы

- [Кластеризация](../08-clustering/basics.ru.md)
