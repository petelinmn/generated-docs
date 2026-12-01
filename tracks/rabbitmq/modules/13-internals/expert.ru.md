---
title: "Внутреннее устройство: экспертный уровень"
lang: ru
track: rabbitmq
kind: module
doc: expert
slug: 13-internals
part: 3
tags: [rabbitmq,erlang,khepri,quorum-queue,message-store,memory]
versions: "RabbitMQ 4.4.1; Erlang/OTP 29; AMQP 0-9-1; Python pika 1.5.0"
status: draft
updated: 2026-12-01
---

# Внутреннее устройство: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Диагностика узла

| Команда | Что показывает |
|---|---|
| `rabbitmq-diagnostics status` | версии, память, диски, слушатели |
| `rabbitmq-diagnostics memory_breakdown` | память по категориям |
| `rabbitmq-diagnostics runtime_thread_stats` | загрузку потоков виртуальной машины |
| `rabbitmq-diagnostics observer` | интерактивный обзор процессов |
| `rabbitmq-diagnostics environment` | действующие настройки приложений |
| `rabbitmq-diagnostics consume_event_stream` | поток внутренних событий |
| `rabbitmq-diagnostics log_tail` | конец журнала |
| `rabbitmq-diagnostics metadata_store_status` | состояние Raft хранилища Khepri |
| `rabbitmq-diagnostics erlang_cookie_sources` | откуда берётся cookie |
| `rabbitmq-queues quorum_status <очередь>` | участников и индексы Raft quorum-очереди |
| `rabbitmqctl eval '<выражение Erlang>'` | результат произвольного кода на узле |

> `eval` выполняет код внутри брокера и может повредить его. Используйте только для чтения и понимая выражение.

## Подвохи

1. **Смена имени хоста «теряет» очереди** (проверено, см. [продвинутую теорию](advanced.ru.md#имя-узла-и-данные)).
2. **Cookie с чужими правами не даёт узлу стартовать.** Если выполнить CLI-команду через `docker exec` от root, пока узел ещё не создал cookie, файл может появиться с правами root. При проверке этого модуля так и случилось: узел завершился с `Error when reading /var/lib/rabbitmq/.erlang.cookie: eacces`. Дождитесь строки `Server startup complete` в `docker logs`.
3. **Временные неэксклюзивные очереди запрещены по умолчанию.** В 4.4.1 объявление с `durable=False` без `exclusive` закрыло всё соединение с кодом 541: ``Feature `transient_nonexcl_queues` is deprecated``.
4. **Лишние очереди стоят процессов**: 100 classic-очередей — 200 процессов в замере.
5. **Каталог `mnesia` не значит, что используется Mnesia.**
6. **Большая доля `reserved_unallocated`** в `memory_breakdown` — память, зарезервированная виртуальной машиной, но не занятая объектами (на почти пустом узле — 58%).

## Вопросы с собеседований

<details><summary>1. На чём написан RabbitMQ и что это даёт?</summary>

На Erlang: лёгкие изолированные процессы, обмен сообщениями, супервизоры и встроенное распределение между узлами.

</details>
<details><summary>2. Что такое Khepri?</summary>

Хранилище метаданных на основе Raft; с 4.3 единственное.

</details>
<details><summary>3. Что хранится в метаданных, а что нет?</summary>

Определения объектов — да; сами сообщения — нет, они в хранилищах очередей.

</details>
<details><summary>4. Почему нужны нечётные размеры кластера?</summary>

Raft требует большинства; чётный узел не добавляет устойчивости к отказам.

</details>
<details><summary>5. Переживёт ли временное сообщение в долговечной очереди перезапуск?</summary>

В проверке с classic-очередью — нет, осталось только постоянное.

</details>
<details><summary>6. Где лежат крупные сообщения classic-очереди?</summary>

В общем хранилище vhost; мелкие (ниже 4096 байт) — в хранилище очереди.

</details>
<details><summary>7. Почему после пересоздания контейнера пропали очереди, хотя том тот же?</summary>

Изменилось имя хоста, значит имя узла и каталог данных.

</details>
<details><summary>8. Зачем нужен Erlang cookie?</summary>

Общий секрет для узлов и CLI; без совпадения они не соединяются.

</details>
<details><summary>9. Как узнать, на что уходит память?</summary>

`rabbitmq-diagnostics memory_breakdown`.

</details>
<details><summary>10. Вопрос с подвохом: долговечная очередь делает сообщения долговечными?</summary>

Нет. Долговечность очереди и персистентность сообщения задаются отдельно.

</details>

## Связанные материалы

- [Хранилище метаданных и кластер](../08-clustering/expert.ru.md)

## Источники

- [Metadata store](https://www.rabbitmq.com/docs/metadata-store)
- [Persistence configuration](https://www.rabbitmq.com/docs/persistence-conf)
- [Clustering: node names](https://www.rabbitmq.com/docs/clustering)
