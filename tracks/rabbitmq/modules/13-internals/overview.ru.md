---
title: "Внутреннее устройство RabbitMQ"
lang: ru
track: rabbitmq
kind: module
doc: overview
slug: 13-internals
part: 3
levels: [1, 2, 3, 4]
tags: [rabbitmq,erlang,khepri,quorum-queue,message-store,memory]
versions: "RabbitMQ 4.4.1; Erlang/OTP 29; AMQP 0-9-1; Python pika 1.5.0"
status: draft
updated: 2026-12-30
---

# Внутреннее устройство RabbitMQ

🌐 **Русский** · [English](overview.en.md)

> Из чего состоит узел: процессы Erlang, хранилище метаданных Khepri, хранилища сообщений на диске и память.

## Ключевые идеи

- Брокер — приложение на Erlang; соединения, каналы и очереди обслуживаются отдельными лёгкими процессами.
- Метаданные (обменники, очереди, пользователи, политики) хранятся в Khepri, реплицируемом по Raft.
- Сообщения classic-очередей и quorum-очередей лежат на диске по-разному.
- Каталог данных привязан к имени узла, а имя узла — к имени хоста.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | процессы, Khepri, каталог данных |
| [2. Продвинутая теория](advanced.ru.md) | хранение сообщений, перезапуск, память |
| [3. Экспертная теория](expert.ru.md) | команды диагностики, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rabbitmq 13-internals level 5` |
| 6. Тесты | пока не созданы — `/learn rabbitmq 13-internals level 6` |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [07 · Типы очередей](../07-queue-types/overview.ru.md), [08 · Кластеризация](../08-clustering/overview.ru.md)
- Дальше: [14 · RabbitMQ в Kubernetes](../14-kubernetes/overview.ru.md)
- [10 · Производительность](../10-performance/overview.ru.md)
- [rabbitmqctl](../../tools/rabbitmqctl/overview.ru.md)
