---
title: "Внутреннее устройство: основы"
lang: ru
track: rabbitmq
kind: module
doc: basics
slug: 13-internals
part: 3
tags: [rabbitmq, erlang, khepri, raft, message-store, data-directory]
versions: "RabbitMQ 4.4.2 (Erlang 29.2); Python pika 1.5.2"
status: draft
updated: 2026-12-23
---

# Внутреннее устройство: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [07 · Типы очередей](../07-queue-types/basics.ru.md), [08 · Кластеризация](../08-clustering/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Магазин растёт, и вопросы меняются: «сколько очередей можно создать, не нагрузив брокер?», «что случится, если сервер потеряет питание?», «где лежат сообщения и куда пропали данные после переезда контейнера?». На такие вопросы нельзя ответить, не зная, как RabbitMQ устроен внутри: где хранится описание очередей, где сообщения, и во что обходится каждая очередь.

Модуль отвечает на вопросы:

1. **Из чего собран брокер**: процессы Erlang, хранилище метаданных, хранилище сообщений?
2. **Сколько стоит очередь** и почему тысячи очередей — это нагрузка?
3. **Где на диске лежат метаданные и сообщения** и как их найти?

После модуля вы сможете измерить цену очереди, найти данные брокера на диске и объяснить, что остаётся после перезапуска. Следующий шаг — [RabbitMQ в Kubernetes](../14-kubernetes/basics.ru.md), где эти знания нужны для выбора хранилища.

## Как устроен брокер внутри

Аналогия — большой склад с картотекой. В картотеке (метаданные) записано, какие есть стеллажи (очереди), кто имеет право входить (пользователи) и как стеллажи связаны с воротами (привязки). Сами коробки (сообщения) лежат на стеллажах. На каждом стеллаже дежурит свой кладовщик (процесс очереди), а у каждых ворот — свой привратник (процесс канала). Кладовщики работают независимо: если один ошибся, остальные продолжают.

```mermaid
flowchart LR
    CL[Клиент] --> CN[Процесс соединения]
    CN --> CH[Процесс канала]
    CH --> Q[Процесс очереди]
    Q --> MS[(Хранилище сообщений на диске)]
    CH -.-> MD[(Метаданные: Khepri, Raft)]
```

Основные понятия:

- **Erlang** — язык и виртуальная машина, на которых написан RabbitMQ. Её **процессы** — не процессы ОС: они очень лёгкие, не делят память и обмениваются сообщениями. Сбой в одном процессе (например, при обслуживании одного канала) не затрагивает остальные.
- **Метаданные** — описания виртуальных хостов, пользователей, обменников, очередей, привязок и политик. Они хранятся в **Khepri** — древовидном хранилище, реплицируемом по алгоритму Raft ([модуль 08](../08-clustering/basics.ru.md#большинство-и-кворум)). Начиная с 4.3 это единственное хранилище метаданных (раньше использовалась Mnesia). Чтобы изменить метаданные в кластере, нужно большинство узлов.
- **Хранилище сообщений** — файлы на диске, куда брокер записывает persistent-сообщения classic-очередей; у quorum-очередей и stream свои журналы ([модуль 07](../07-queue-types/basics.ru.md)).

## Подготовка

Нужны брокер в контейнере `learn-rabbit` и `pika` из [модуля 01](../01-messaging-basics/basics.ru.md#подготовка). Общий файл `internals_utils.py`:

```python
import json
import subprocess

import pika

CONTAINER = "learn-rabbit"


def run(*command):
    """Run a command inside the broker container and return its output."""
    result = subprocess.run(["docker", "exec", CONTAINER, *command], capture_output=True, text=True)
    return (result.stdout + result.stderr).strip()


def process_count():
    """Number of Erlang processes on the node."""
    return int(run("rabbitmqctl", "-q", "eval", "erlang:system_info(process_count)."))


def metadata_log_index():
    """Last Raft log index of the metadata store (it grows with every metadata change)."""
    status = json.loads(run("rabbitmq-diagnostics", "-q", "--formatter", "json", "metadata_store_status"))
    return status[0]["Last Log Index"]


connection = pika.Connection(pika.ConnectionParameters("localhost"))
channel = connection.channel()
```

- `run` выполняет команду внутри контейнера брокера.
- `process_count` возвращает число процессов Erlang на узле.
- `metadata_log_index` читает индекс последней записи журнала Raft хранилища метаданных: он растёт с каждым изменением метаданных.

## Процессы Erlang

`cost_of_queues.py` объявляет 100 durable-очередей и показывает, как изменились число процессов и журнал метаданных, а затем удаляет очереди.

```python
from internals_utils import channel, metadata_log_index, process_count, run

before = process_count(), metadata_log_index()
for i in range(100):
    channel.queue_declare(f"cost.{i}", durable=True)
after = process_count(), metadata_log_index()
print("Erlang processes:", before[0], "->", after[0], f"(+{after[0] - before[0]})")
print("metadata log index:", before[1], "->", after[1], f"(+{after[1] - before[1]})")
for i in range(100):
    channel.queue_delete(f"cost.{i}")
print("after deleting:", process_count(), metadata_log_index())
```

```text
Erlang processes: 457 -> 657 (+200)
metadata log index: 805 -> 905 (+100)
after deleting: 457 1005
```

Разбор:

- Сто очередей добавили 200 процессов: по два на каждую. Очередь стоит процессов и памяти даже пустой.
- Индекс журнала метаданных вырос на 100: каждое объявление очереди — запись в журнал Raft, которую подтверждает большинство узлов. В кластере это сетевой обмен, поэтому массовое создание очередей относительно медленно.
- Удаление вернуло число процессов к исходному, а индекс журнала **не уменьшился**, а вырос ещё на 100: журнал только добавляет записи, а очищается при создании снимков.
- Отсюда практический вывод: очереди — не бесплатные объекты. Десятки тысяч очередей (например, по очереди на пользователя) нагружают память и метаданные; для таких задач обычно подходят общие очереди с маршрутизацией или stream.

## Хранилище метаданных

Состояние хранилища метаданных показывает `rabbitmq-diagnostics metadata_store_status`:

```bash
docker exec learn-rabbit rabbitmq-diagnostics -q --formatter json metadata_store_status
```

```text
[
{"Node Name":"rabbit@learn-rabbit","Raft State":"leader","Membership":"voter","Last Log Index":805,"Last Written":805,"Last Applied":805,"Commit Index":805,"Snapshot Index":-1,"Term":2,"Machine Version":4}
]
```

На одном узле узел — единственный участник и лидер (`leader`, `voter`). В кластере здесь были бы строки всех узлов, а `Last Log Index` у отставших узлов отличался бы. Индекс совпадает с `Last Applied` и `Commit Index`: все записи подтверждены и применены. Значения индексов у вас будут другими.

## Каталог данных

Данные узла лежат в каталоге, имя которого содержит **имя узла**: `/var/lib/rabbitmq/mnesia/rabbit@<хост>/` (имя родителя `mnesia` историческое). `data_dir.py` показывает его содержимое.

```python
from internals_utils import run

DATA = "/var/lib/rabbitmq/mnesia/rabbit@learn-rabbit"  # the node name is part of the path


def shell(command):
    return run("sh", "-c", f"cd {DATA} && {command}")


print("top level:\n" + shell("ls"))
print("classic message stores:\n" + shell("ls msg_stores/vhosts/*"))
print("quorum queues:\n" + shell("ls quorum/*"))
print("Raft servers in coordination:\n" + shell("cd coordination/* && grep -h '^#{id' R*/config"))
```

```text
top level:
coordination
msg_stores
quorum
rabbit_serial
rabbitmq_metadata
stream
classic message stores:
msg_store_persistent
msg_store_transient
queues
recovery.dets
quorum queues:
0000000000000002.wal
meta.dets
names.dets
segment_name_upgrade_marker
writers.snapshot
Raft servers in coordination:
#{id => {rabbitmq_metadata,'rabbit@learn-rabbit'},
#{id => {rabbit_stream_coordinator,'rabbit@learn-rabbit'},
```

| Каталог | Что внутри |
|---|---|
| `coordination` | журналы Raft служебных систем: здесь лежат данные хранилища метаданных (`rabbitmq_metadata`) и координатора stream |
| `msg_stores/vhosts/<id>` | сообщения classic-очередей, отдельно по каждому vhost |
| `quorum` | журналы quorum-очередей (файл `.wal` — общий журнал упреждающей записи) |
| `stream` | данные stream-очередей |
| `rabbitmq_metadata` | в этой версии пуст: данные метаданных лежат в `coordination` |

Так как имя каталога включает имя узла, при переезде контейнера под другим именем хоста брокер не найдёт прежние данные и начнёт с пустого каталога: имя узла должно быть стабильным (в Kubernetes это стабильные имена подов). Подробности — в [продвинутой теории](advanced.ru.md#имя-узла-и-данные).

## Где лежат сообщения

`storage.py` публикует по 5000 persistent-сообщений по 1000 байт в classic- и quorum-очередь и сравнивает размеры каталогов и память очередей.

```python
import time

import pika

from internals_utils import channel, run

DATA = "/var/lib/rabbitmq/mnesia/rabbit@learn-rabbit"
persistent = pika.BasicProperties(delivery_mode=pika.DeliveryMode.Persistent)


def sizes():
    """Disk usage in KB of the classic message stores, the quorum and the stream directories."""
    out = run("sh", "-c", f"cd {DATA} && mkdir -p stream && du -sk msg_stores quorum stream")
    return {line.split()[1]: int(line.split()[0]) for line in out.splitlines()}


def queue_info(name):
    out = run("rabbitmqctl", "-q", "list_queues", "name", "messages", "memory", "--formatter", "json")
    import json
    return next(q for q in json.loads(out) if q["name"] == name)


channel.queue_declare("store-classic", durable=True)
channel.queue_declare("store-quorum", durable=True, arguments={"x-queue-type": "quorum"})
before = sizes()
body = b"x" * 1000
for _ in range(5000):
    channel.basic_publish("", "store-classic", body, persistent)
    channel.basic_publish("", "store-quorum", body, persistent)
time.sleep(3)
after = sizes()
print("disk KB before:", before)
print("disk KB after: ", after)
print("classic:", queue_info("store-classic"))
print("quorum: ", queue_info("store-quorum"))
channel.queue_delete("store-classic")
channel.queue_delete("store-quorum")
```

```text
disk KB before: {'msg_stores': 11108, 'quorum': 56, 'stream': 4}
disk KB after:  {'msg_stores': 16992, 'quorum': 6196, 'stream': 4}
classic: {'memory': 690120, 'messages': 5000, 'name': 'store-classic'}
quorum:  {'memory': 689988, 'messages': 5000, 'name': 'store-quorum'}
```

Разбор:

- 5000 сообщений по 1000 байт — это около 5 МБ. Каталог `msg_stores` вырос примерно на 5,9 МБ (classic), `quorum` — на 6,1 МБ: оба типа записали сообщения на диск. Исходные 11 МБ в `msg_stores` — данные предыдущих опытов этого брокера.
- Память очереди (`memory`, около 0,7 МБ на 5000 сообщений) заметно меньше объёма данных: в процессе очереди хранится служебная информация, а тела сообщений лежат на диске.
- `stream` не изменился: stream-очередей в опыте не было.
- Persistent и transient различаются не тем, пишутся ли сообщения на диск, а тем, что останется после перезапуска: проверка с transient-сообщениями (ниже, «Попробуйте сами») дала такой же рост каталога, но при перезапуске брокера уцелеют только persistent-сообщения в durable-очередях ([модуль 03](../03-queues-and-delivery/basics.ru.md#durable-и-persistent)).

## Когда использовать

Эти знания пригодятся в таких ситуациях:

| Ситуация | Что из внутреннего устройства важно |
|---|---|
| Планируется много очередей | у каждой два процесса и запись в журнал метаданных: создавайте общие очереди, а не по одной на сущность |
| Брокер в контейнере | примонтируйте каталог данных как том и сохраняйте имя узла стабильным |
| Нужна резервная копия | копируются метаданные и сообщения; полезнее выгрузка определений ([продвинутая теория](advanced.ru.md)) |
| Диск заполняется | смотреть `msg_stores`, `quorum` и размер журнала Raft |
| Нужно понять, что пропало после сбоя | durable + persistent — на диске, остальное — в памяти |

| Критерий | RabbitMQ | [Kafka](../../../kafka/modules/13-internals/basics.ru.md) | База данных |
|---|---|---|---|
| Единица хранения | очередь (процесс + файлы) | партиция (каталог сегментов) | таблица |
| Метаданные | Khepri (Raft) | KRaft-контроллер | системный каталог |
| Цена «ещё одной» единицы | два процесса и запись в журнал | файлы и дескрипторы | схема |
| Журнал записи | WAL у quorum, файлы store у classic | сегменты журнала партиции | WAL |

## Попробуйте сами

<details>
<summary>1. Объявите 200 очередей вместо 100. Что будет с числом процессов и индексом журнала?</summary>

Процессов станет примерно на 400 больше (по два на очередь), индекс журнала вырастет на 200. Стоимость растёт линейно с числом очередей.

</details>

<details>
<summary>2. Опубликуйте в classic-очередь transient-сообщения (без <code>delivery_mode=2</code>) и сравните рост <code>msg_stores</code> с persistent-опытом. Что покажет <code>du</code>?</summary>

Каталог вырастет так же: в проверочном запуске `msg_stores` вырос с 11108 до 17032 КБ (+5,9 МБ), как и с persistent-сообщениями. Classic-очередь пишет на диск и transient-сообщения, но при перезапуске брокера удаляет их; восстановятся только persistent-сообщения в durable-очереди.

</details>

<details>
<summary>3. Почему после удаления 100 очередей число процессов вернулось, а индекс журнала метаданных — нет?</summary>

Процессы существуют, пока жива очередь, а журнал Raft только дописывается: удаление очереди — ещё одна запись. Журнал сокращается при создании снимка (snapshot), а не при удалении.

</details>

## Типичные ошибки новичков

- ❌ Создавать очередь на каждого пользователя или запрос → ✅ общие очереди с маршрутизацией.
- ❌ Запускать контейнер без тома для данных → ✅ том и стабильное имя узла.
- ❌ Менять имя хоста у узла с данными → ✅ имя узла входит в путь к данным.
- ❌ Считать, что transient-сообщения переживут перезапуск → ✅ durable-очередь и persistent-сообщения.
- ❌ Искать метаданные в каталоге `rabbitmq_metadata` → ✅ в 4.4 они лежат в `coordination`.

## Итоги

- Брокер написан на Erlang: каналы и очереди — лёгкие изолированные процессы; на очередь приходится два процесса.
- Метаданные хранятся в Khepri и реплицируются по Raft; каждое объявление очереди — запись в журнал, которую подтверждает большинство узлов.
- Данные узла лежат в каталоге с именем узла: метаданные и служебные Raft-серверы — в `coordination`, сообщения classic — в `msg_stores`, quorum — в `quorum`.
- Сообщения classic- и quorum-очередей пишутся на диск, а память очереди занимают служебные данные; persistent и durable определяют, что переживёт перезапуск.
- Очереди стоят ресурсов даже пустыми: «очередь на всё» — плохая идея.

**Дальше:** в Kubernetes имя узла и тома — вопрос жизни и смерти данных. Как запустить RabbitMQ там, где поды перезапускаются и меняют адреса, — [модуль 14 · RabbitMQ в Kubernetes](../14-kubernetes/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — где лежат сообщения, перезапуск, память
- Раньше: [08 · Кластеризация](../08-clustering/basics.ru.md), [07 · Типы очередей](../07-queue-types/basics.ru.md)
- Следующий модуль: [14 · RabbitMQ в Kubernetes](../14-kubernetes/basics.ru.md)
- Аналог: [Kafka: внутреннее устройство](../../../kafka/modules/13-internals/basics.ru.md)

## Источники

- [Clustering Guide](https://www.rabbitmq.com/docs/clustering)
- [Quorum Queues](https://www.rabbitmq.com/docs/quorum-queues)
- [Production Checklist](https://www.rabbitmq.com/docs/production-checklist)
