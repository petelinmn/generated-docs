---
title: "Federation и Shovel: основы"
lang: ru
track: rabbitmq
kind: module
doc: basics
slug: 12-federation-and-shovel
part: 3
tags: [rabbitmq, shovel, federation, multi-datacenter, upstream, downstream]
versions: "RabbitMQ 4.4.2; AMQP 0-9-1; Python pika 1.5.2; Docker Compose"
status: draft
updated: 2026-12-23
---

# Federation и Shovel: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [08 · Кластеризация](../08-clustering/basics.ru.md), [11 · Безопасность](../11-security/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Магазин вырос: у него два склада в разных городах и по брокеру в каждом. Заказы принимает главный брокер, а складской брокер должен получать свои заказы. Объединить два брокера в кластер ([модуль 08](../08-clustering/basics.ru.md)) нельзя: кластер рассчитан на быструю надёжную сеть внутри одного дата-центра, а между городами связь медленная и иногда рвётся. Нужен способ **передавать сообщения между независимыми брокерами**.

Модуль отвечает на вопросы:

1. **Зачем соединять брокеры**, если есть кластер?
2. **Как работает Shovel**: перекладывание из очереди одного брокера в очередь другого.
3. **Как работает Federation**: общий обменник, который получает чужие сообщения.
4. **Что выбрать** из двух плагинов.

После модуля вы сможете поднять два брокера, соединить их и объяснить, какая связь перемещает сообщения, а какая копирует. Следующий шаг — [внутреннее устройство](../13-internals/basics.ru.md).

## Как устроены связи между брокерами

Аналогия — почтовая связь между отделениями. Shovel — курьер, который постоянно забирает письма из ящика одного отделения и переносит в ящик другого: письма перемещаются, и в первом ящике их больше нет. Federation — подписка: отделение, которому нужны письма из другого города, оформляет подписку, и получает копии писем, которые там отправили в определённую рассылку; оригиналы остаются у отправителя.

```mermaid
flowchart LR
    subgraph RA[Брокер rmqa]
        QS[(q.src)]
        FA{{fed.ex}}
    end
    subgraph RB[Брокер rmqb]
        QD[(q.dst)]
        FB{{fed.ex}} --> FQ[(fed.q)]
    end
    QS -->|shovel: перемещает| QD
    FA -->|federation: копирует| FB
```

Оба плагина работают между **независимыми** брокерами: у каждого свои пользователи, vhost-ы и очереди. Термины federation: **upstream** (вышестоящий) — брокер-источник, **downstream** (нижестоящий) — брокер, который получает сообщения; настраивается связь на нижестоящем.

## Подготовка

Нужны Docker с Compose, Python с `pika` из [модуля 01](../01-messaging-basics/basics.ru.md#подготовка) и свободные порты 5691 и 5692. Два **независимых** (не объединённых в кластер) брокера описаны в `compose.yaml`; плагины Shovel и Federation включаются при запуске. Опыты идут на одной машине: реальная глобальная сеть с задержками и разрывами здесь не воспроизводится.

```yaml
# Two independent brokers (NOT a cluster) with the shovel and federation plugins enabled
x-broker: &broker
  image: rabbitmq:4-management
  command: >
    bash -c "rabbitmq-plugins enable --offline rabbitmq_shovel rabbitmq_shovel_management
    rabbitmq_federation rabbitmq_federation_management && exec docker-entrypoint.sh rabbitmq-server"

services:
  rmqa:
    <<: *broker
    container_name: rmqa
    hostname: rmqa
    ports: ["5691:5672"]
  rmqb:
    <<: *broker
    container_name: rmqb
    hostname: rmqb
    ports: ["5692:5672"]
```

Запустите брокеры и дождитесь готовности (первый запуск скачивает образ):

```bash
docker compose -p learn-links up -d
docker exec rmqa rabbitmq-diagnostics -q check_running   # повторяйте, пока не завершится без ошибки; то же для rmqb
```

Если контейнер сразу вышел (`docker ps -a` показывает `Exited`, а в логе `eacces` на `.erlang.cookie`), запустите его ещё раз: `docker start rmqa`.

В адресах связей (URI) учётные данные указаны явно: URI без них использует `guest`, а он по умолчанию разрешён только с `localhost`. В образе `guest` доступен по сети, но в рабочей системе заведите отдельного пользователя с минимальными правами и TLS ([модуль 11](../11-security/basics.ru.md)). Общий файл `link_utils.py`:

```python
import subprocess
import time

import pika

A, B = 5691, 5692  # rmqa and rmqb are independent brokers, NOT a cluster


def run(node, *command):
    """Run a command inside a broker container and return its output."""
    result = subprocess.run(["docker", "exec", node, *command], capture_output=True, text=True)
    return (result.stdout + result.stderr).strip()


def connect(port):
    return pika.Connection(pika.ConnectionParameters("localhost", port))


def depth(port, queue):
    connection = connect(port)
    try:
        return connection.channel().queue_declare(queue, passive=True).method.message_count
    finally:
        connection.close()


def drain(port, queue):
    """Read all messages from a queue and return their bodies."""
    connection = connect(port)
    channel = connection.channel()
    bodies = []
    while True:
        method, _, body = channel.basic_get(queue, auto_ack=True)
        if method is None:
            break
        bodies.append(body.decode())
    connection.close()
    return bodies


def publish(port, exchange, key, *bodies):
    connection = connect(port)
    channel = connection.channel()
    for body in bodies:
        channel.basic_publish(exchange, key, body.encode(), pika.BasicProperties(delivery_mode=2))
    time.sleep(0.3)
    connection.close()
```

- `run` выполняет команду внутри контейнера брокера, `connect` открывает соединение к брокеру по порту.
- `depth`, `drain`, `publish` считают, читают и публикуют сообщения.
- `A` и `B` — порты брокеров `rmqa` и `rmqb`.

## Зачем соединять брокеры

Кластер ([модуль 08](../08-clustering/basics.ru.md)) рассчитан на быструю надёжную сеть внутри одного дата-центра. Когда брокеры стоят в разных дата-центрах, принадлежат разным командам или нужно перенести сообщения между системами, их связывают плагинами:

| Плагин | Что делает |
|---|---|
| **Shovel** | «лопата»: читает сообщения из источника (очередь или обменник) и записывает в приёмник на другом брокере |
| **Federation** | «федерация»: нижестоящий (downstream) обменник или очередь получает копии сообщений вышестоящего (upstream) брокера |

## Shovel: из очереди в очередь

Динамический shovel задаётся параметром среды выполнения на брокере `rmqb`: он перекладывает сообщения из очереди `q.src` брокера `rmqa` в очередь `q.dst` брокера `rmqb`. `shovel.py`:

```python
import json
import time

from link_utils import A, B, connect, depth, drain, publish, run

for port in (A, B):  # the topology exists on both sides in advance
    channel = connect(port).channel()
    channel.queue_declare("q.src", durable=True)
    channel.queue_declare("q.dst", durable=True)
publish(A, "", "q.src", *[f"m{i}" for i in range(5)])  # five messages wait before the shovel exists

shovel = {"src-protocol": "amqp091", "src-uri": "amqp://guest:guest@rmqa", "src-queue": "q.src",
          "dest-protocol": "amqp091", "dest-uri": "amqp://guest:guest@rmqb", "dest-queue": "q.dst"}
run("rmqb", "rabbitmqctl", "set_parameter", "shovel", "s1", json.dumps(shovel))
time.sleep(5)
print("rmqa q.src:", depth(A, "q.src"), "| rmqb q.dst:", depth(B, "q.dst"))
status = run("rmqb", "rabbitmqctl", "shovel_status", "--formatter", "json")
print({key: json.loads(status)[0][key] for key in ("name", "type", "state", "forwarded")})

publish(A, "", "q.src", "m5", "m6", "m7")  # new messages move continuously
time.sleep(2)
print("after 3 more: rmqa q.src:", depth(A, "q.src"), "| rmqb q.dst:", depth(B, "q.dst"))
print("rmqb received in order:", drain(B, "q.dst"))
```

```text
rmqa q.src: 0 | rmqb q.dst: 5
{'name': 's1', 'type': 'dynamic', 'state': 'running', 'forwarded': 5}
after 3 more: rmqa q.src: 0 | rmqb q.dst: 8
rmqb received in order: ['m0', 'm1', 'm2', 'm3', 'm4', 'm5', 'm6', 'm7']
```

Разбор:

- Пять сообщений ждали в `q.src` до создания shovel. После его создания они ушли в `q.dst` (`rmqa q.src: 0`, `rmqb q.dst: 5`), а состояние связи — `running`, `forwarded: 5`.
- Новые сообщения переносятся непрерывно: ещё три тоже оказались на `rmqb`.
- Порядок сохранён (`m0` … `m7`).
- Сообщения **перемещаются**, а не копируются: из источника они удаляются после подтверждения приёмником (`q.src: 0`).
- Состояние связи показывает `rabbitmqctl shovel_status`; в выводе брокера учётные данные из URI скрыты.

## Federation: общий обменник

Федерация делает так, чтобы нижестоящий обменник получал сообщения, опубликованные в вышестоящем. На нижестоящем брокере `rmqb` задают две вещи: **upstream** (откуда брать) и **политику**, которая применяет федерацию к обменникам по шаблону имени. `federation.py`: обменник `fed.ex` объявлен на обоих брокерах, на `rmqb` к нему привязана очередь `fed.q`.

```python
import json
import time

from link_utils import A, B, connect, depth, publish, run

for port in (A, B):
    connect(port).channel().exchange_declare("fed.ex", "fanout", durable=True)
channel = connect(B).channel()
channel.queue_declare("fed.q", durable=True)
channel.queue_bind("fed.q", "fed.ex")

# on the downstream broker: where to take messages from, and which exchanges are federated
run("rmqb", "rabbitmqctl", "set_parameter", "federation-upstream", "up-a",
    json.dumps({"uri": "amqp://guest:guest@rmqa"}))
run("rmqb", "rabbitmqctl", "set_policy", "fed", r"^fed\.",
    json.dumps({"federation-upstream-set": "all"}), "--apply-to", "exchanges")
time.sleep(5)

publish(A, "fed.ex", "", "from-a")  # published on rmqa ...
time.sleep(2)
print("rmqb fed.q after publishing on rmqa:", depth(B, "fed.q"))  # ... arrives on rmqb
status = run("rmqb", "rabbitmqctl", "federation_status", "--formatter", "json")
link = json.loads(status)[0]
print({key: link[key] for key in ("type", "exchange", "upstream", "status")})
```

```text
rmqb fed.q after publishing on rmqa: 1
{'type': 'exchange', 'exchange': 'fed.ex', 'upstream': 'up-a', 'status': 'running'}
```

Разбор:

- Сообщение, опубликованное в `fed.ex` на `rmqa`, оказалось в очереди `fed.q` на `rmqb`: федерация переслала его.
- Связь видна в `federation_status`: тип `exchange`, обменник `fed.ex`, upstream `up-a`, состояние `running`.
- Политика `^fed\.` применяет федерацию ко всем обменникам, чьи имена начинаются на `fed.`; остальные обменники остаются обычными.
- Для сравнения: Shovel работает с очередью целиком и забирает **все** её сообщения, а Federation подключается к обменнику и передаёт только то, что в него опубликовано после создания связи.
- Федерация **копирует** сообщения: оригинал остаётся у издателя на `rmqa` (его очереди получают сообщение как обычно).

## Shovel или federation

| Нужно | Выбор |
|---|---|
| Перекладывать сообщения из очереди в очередь (в том числе между разными системами или протоколами) | Shovel |
| Распространять опубликованные сообщения между брокерами по обменнику | Federation |
| Одна логическая система внутри дата-центра | кластер ([модуль 08](../08-clustering/basics.ru.md)) |

Убрать стенд:

```bash
docker compose -p learn-links down -v
```

## Когда использовать

| Сценарий | Решение |
|---|---|
| Данные главного брокера нужны региональному (события, справочники) | Federation обменника |
| Очередь задач нужно перенести на другой брокер (миграция, слияние систем) | Shovel |
| Мост между разными протоколами (AMQP 0-9-1 ↔ AMQP 1.0) | Shovel |
| Все узлы в одной сети, нужна отказоустойчивость | кластер, а не плагины |
| Одно направление, много получателей | Federation по каждому нижестоящему брокеру |

| Критерий | Shovel | Federation | Кластер | [Kafka](../../../kafka/modules/08-kafka-connect/basics.ru.md) MirrorMaker |
|---|---|---|---|---|
| Сообщения | перемещаются | копируются | реплицируются (quorum) | копируются |
| Единица связи | очередь или обменник | обменник или очередь | вся система | тема |
| Брокеры | независимые | независимые | один кластер | независимые кластеры |
| Устойчивость к обрыву связи | переподключение | переподключение | требует быстрой сети | переподключение |
| Настройка | на любом из двух | на нижестоящем | присоединение узлов | на стороне MirrorMaker |

## Попробуйте сами

<details>
<summary>1. Опубликуйте в <code>fed.ex</code> на <code>rmqb</code>. Попадёт ли сообщение в очередь, привязанную к <code>fed.ex</code> на <code>rmqa</code>?</summary>

Нет: связь односторонняя, от upstream к downstream. В проверочном запуске очередь `fed.qa` на `rmqa` осталась пустой (0). Чтобы сообщения шли в обе стороны, настраивают federation на обоих брокерах.

</details>

<details>
<summary>2. Что станет с сообщениями в <code>q.src</code>, если shovel удалить?</summary>

Сообщения, которые shovel уже перенёс, остаются в `q.dst`; новые остаются в `q.src` на `rmqa`. Shovel — это только процесс переноса, он не хранит данных.

</details>

<details>
<summary>3. Почему в <code>shovel.py</code> URI содержат <code>guest:guest@</code>?</summary>

Без явных данных брокер использует `guest`, а по умолчанию он разрешён только с `localhost`, и связь двух контейнеров была бы отклонена. В рабочей системе заводят отдельного пользователя на связь с минимальными правами ([модуль 11](../11-security/basics.ru.md)).

</details>

## Типичные ошибки новичков

- ❌ Растягивать кластер между дата-центрами → ✅ отдельные брокеры и Shovel/Federation.
- ❌ Хранить учётные данные связи в открытом виде и использовать `guest` → ✅ отдельный пользователь, TLS.
- ❌ Ждать, что Shovel скопирует сообщения → ✅ он переносит: из источника они удаляются.
- ❌ Забыть объявить обменник или очередь на обоих концах → ✅ топологию создают заранее.
- ❌ Не следить за состоянием связи → ✅ `shovel_status`, `federation_status`.
- ❌ Ждать двусторонней федерации от одной настройки → ✅ связь односторонняя, нужна пара настроек.

## Итоги

- Кластер рассчитан на один дата-центр; между дата-центрами брокеры остаются независимыми и связываются плагинами.
- Shovel перекладывает сообщения из источника в приёмник: они перемещаются, порядок сохраняется.
- Federation копирует сообщения вышестоящего обменника на нижестоящий; связь односторонняя и настраивается на нижестоящем брокере.
- Состояние связи смотрят в `shovel_status` и `federation_status`.
- Учётные данные связи — отдельный пользователь с минимальными правами и TLS.

**Дальше:** все эти возможности опираются на то, как брокер устроен внутри: как хранится очередь, как работает память и диск, что такое Erlang и Mnesia. Об этом — [модуль 13 · Внутреннее устройство](../13-internals/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — сбой связи, политика и ограничения
- Раньше: [11 · Безопасность](../11-security/basics.ru.md), [08 · Кластеризация](../08-clustering/basics.ru.md)
- Следующий модуль: [13 · Внутреннее устройство](../13-internals/basics.ru.md)
- Аналог: [Kafka Connect](../../../kafka/modules/08-kafka-connect/basics.ru.md)

## Источники

- [Shovel Plugin](https://www.rabbitmq.com/docs/shovel)
- [Federation Plugin](https://www.rabbitmq.com/docs/federation)
- [Dynamic Shovels](https://www.rabbitmq.com/docs/shovel-dynamic)
