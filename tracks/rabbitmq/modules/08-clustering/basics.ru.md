---
title: "Кластеризация и высокая доступность: основы"
lang: ru
track: rabbitmq
kind: module
doc: basics
slug: 08-clustering
part: 2
tags: [rabbitmq, cluster, high-availability, quorum-queue, raft, node-failure]
versions: "RabbitMQ 4.4.2 (Erlang 29.2); AMQP 0-9-1; Python pika 1.5.2; Docker Compose"
status: draft
updated: 2026-12-23
---

# Кластеризация и высокая доступность: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [07 · Типы очередей](../07-queue-types/basics.ru.md) · **Время:** ~2,5 ч

## О чём этот модуль

В [модуле 07](../07-queue-types/basics.ru.md) появились quorum-очереди, которые хранят данные на нескольких узлах, но опыты шли на одном брокере. Один узел — единая точка отказа: перезагрузка сервера, обновление или поломка диска останавливают обмен заказами магазина целиком. Брокер, которому доверяют платежи, запускают несколькими узлами, и тогда отказ одного не должен останавливать работу.

Модуль отвечает на вопросы:

1. **Что такое кластер RabbitMQ** и как узлы объединяются?
2. **Где физически живёт очередь**, если метаданные общие?
3. **Что происходит при отказе узла** для classic- и quorum-очередей?
4. **Почему нужно большинство узлов** и сколько узлов нужно для отказоустойчивости?

После модуля вы поднимете кластер из трёх узлов, остановите узлы и объясните по поведению очередей, что осталось доступным и почему. Следующий шаг — [мониторинг и эксплуатация](../09-monitoring/basics.ru.md): как узнать о проблеме до отказа.

## Что такое кластер

Аналогия — сеть пунктов выдачи заказов одной компании. Клиент приходит в любой пункт и видит одинаковый каталог (метаданные общие), но конкретная посылка лежит на складе одного пункта. Если пункт закрыт, то посылки, которые хранились только там, недоступны, а посылки, продублированные в нескольких пунктах, выдают соседи.

**Кластер** — несколько узлов RabbitMQ, объединённых в одну логическую систему. Общие у них **метаданные**: пользователи, виртуальные хосты, обменники, очереди (их описания), привязки. Клиент подключается к любому узлу и работает с кластером как с единым брокером. Сами **сообщения** очереди хранятся не везде: это зависит от типа очереди.

```mermaid
flowchart TB
    CL[Клиент] --> N2
    subgraph K[Кластер]
        N1[rmq1<br/>classic cl<br/>quorum qu: лидер]
        N2[rmq2<br/>quorum qu: реплика]
        N3[rmq3<br/>quorum qu: реплика]
    end
    N2 -. пересылает операции на узел с очередью .-> N1
```

Узлы кластера должны использовать один **Erlang-cookie** — общий секрет, по которому узлы доверяют друг другу: кто его знает, тот может управлять узлом, поэтому в реальной системе он секретный, а в этом учебном стенде значение условное.

## Подготовка

Нужны Docker с Compose, Python с `pika` из [модуля 01](../01-messaging-basics/basics.ru.md#подготовка) и свободные порты 5681–5683. Опыты идут на учебном стенде на одной машине: он показывает логику отказов, но не настоящие сетевые сбои между машинами. Три узла описаны в `compose.yaml`:

```yaml
services:
  rmq1:
    image: rabbitmq:4-management
    container_name: rmq1
    hostname: rmq1
    environment:
      RABBITMQ_ERLANG_COOKIE: learn-cookie   # all nodes of a cluster must share it
      RABBITMQ_NODENAME: rabbit@rmq1
    ports: ["5681:5672"]
  rmq2:
    image: rabbitmq:4-management
    container_name: rmq2
    hostname: rmq2
    environment:
      RABBITMQ_ERLANG_COOKIE: learn-cookie
      RABBITMQ_NODENAME: rabbit@rmq2
    ports: ["5682:5672"]
  rmq3:
    image: rabbitmq:4-management
    container_name: rmq3
    hostname: rmq3
    environment:
      RABBITMQ_ERLANG_COOKIE: learn-cookie
      RABBITMQ_NODENAME: rabbit@rmq3
    ports: ["5683:5672"]
```

Запустите узлы и дождитесь готовности (первый запуск скачивает образ):

```bash
docker compose -p learn-cluster up -d
docker exec rmq1 rabbitmq-diagnostics -q check_running   # повторяйте, пока не завершится без ошибки; то же для rmq2 и rmq3
```

Если узел сразу выходит (`docker ps -a` показывает `Exited`), а в логах `eacces` на `.erlang.cookie`, остались данные прошлого запуска: выполните `docker compose -p learn-cluster down -v` и начните заново.

Общий файл `cluster_utils.py` для сценариев:

```python
import subprocess
import threading
import time

import pika

PORTS = {"rmq1": 5681, "rmq2": 5682, "rmq3": 5683}


def docker(*args):
    """Run a docker command and return its output; fail loudly on errors."""
    return subprocess.run(["docker", *args], check=True, capture_output=True, text=True).stdout


def wait_ready(node):
    """Wait until RabbitMQ inside the container answers the health check."""
    for _ in range(40):
        if subprocess.run(["docker", "exec", node, "rabbitmq-diagnostics", "-q", "check_running"],
                          capture_output=True).returncode == 0:
            return
        time.sleep(2)
    raise TimeoutError(node)


def connect(node):
    return pika.Connection(pika.ConnectionParameters("localhost", PORTS[node]))


def publish(node, queue, body, timeout=6):
    """Publish a persistent message through `node` and return the broker's verdict."""
    connection = connect(node)
    try:
        channel = connection.channel()
        verdict, done = [], threading.Event()
        channel.confirm_delivery(lambda frame: (verdict.append(type(frame.method).__name__.lower()),
                                                done.set()))
        channel.basic_publish("", queue, body, pika.BasicProperties(delivery_mode=2))
        return verdict[0] if done.wait(timeout) else "timeout"
    finally:
        connection.close()


def depth(node, queue):
    """Number of ready messages, or the broker's error text if the queue is unavailable."""
    connection = connect(node)
    try:
        return connection.channel().queue_declare(queue, passive=True).method.message_count
    except Exception as error:
        return f"{type(error).__name__} {error}"
    finally:
        if connection.is_open:
            connection.close()
```

- `docker` запускает команду Docker (остановка и запуск узлов), `wait_ready` ждёт готовности узла.
- `publish` публикует persistent-сообщение через указанный узел и возвращает вердикт брокера (`ack` или `timeout`) — так же, как подтверждения издателя из [модуля 05](../05-reliability/basics.ru.md).
- `depth` возвращает число готовых сообщений очереди или текст ошибки, если очередь недоступна.

## Что такое кластер на деле

Узлы объединяются командой `join_cluster`: второй и третий присоединяются к первому.

```bash
docker exec rmq2 rabbitmqctl join_cluster rabbit@rmq1
docker exec rmq3 rabbitmqctl join_cluster rabbit@rmq1
```

```text
Clustering node rabbit@rmq2 with rabbit@rmq1
Clustering node rabbit@rmq3 with rabbit@rmq1
```

Начиная с RabbitMQ 4.1 останавливать приложение (`stop_app`) перед присоединением не нужно: команда делает подготовку сама. **Присоединение уничтожает прежние данные узла.** Ручное присоединение подходит для разработки и восстановления; в промышленной эксплуатации узлы находят друг друга автоматически (peer discovery).

Состав кластера показывает `rabbitmqctl cluster_status`:

```bash
docker exec rmq1 rabbitmqctl cluster_status
```

```text
Disk Nodes

rabbit@rmq1
rabbit@rmq2
rabbit@rmq3

Running Nodes

rabbit@rmq1
rabbit@rmq2
rabbit@rmq3
```

(в выводе есть и другие разделы; показаны два нужных). «Disk Nodes» — узлы, входящие в кластер, «Running Nodes» — те, что сейчас работают: если остановить узел, он остаётся в первом списке и пропадает из второго (проверено остановкой `rmq3`).

## Где живёт очередь

Метаданные общие, но **сама очередь** живёт на конкретных узлах. Classic-очередь — на одном, где она объявлена; quorum-очередь — на нескольких (в этом стенде — на всех трёх узлах), с одним **лидером**, который принимает запись, и репликами. `queues.py` объявляет по очереди каждого типа через `rmq1` и показывает, где они живут.

```python
from cluster_utils import connect, depth, docker, publish

connection = connect("rmq1")
channel = connection.channel()
channel.queue_declare("cl", durable=True)  # classic: lives only on the node that declared it
channel.queue_declare("qu", durable=True, arguments={"x-queue-type": "quorum"})
connection.close()

publish("rmq1", "cl", b"c1")
publish("rmq1", "qu", b"q1")
publish("rmq1", "qu", b"q2")
print(docker("exec", "rmq1", "rabbitmqctl", "list_queues", "name", "type", "leader", "members"))
print("classic depth seen through rmq2:", depth("rmq2", "cl"))
```

```text
Timeout: 60.0 seconds ...
Listing queues for vhost / ...
name	type	leader	members
cl	classic	rabbit@rmq1	[rabbit@rmq1]
qu	quorum	rabbit@rmq1	[rabbit@rmq1, rabbit@rmq2, rabbit@rmq3]

classic depth seen through rmq2: 1
```

Разбор:

- `cl` (classic) — только на `rmq1`; `qu` (quorum) — на всех трёх, лидер `rmq1`.
- Клиент, подключённый к `rmq2`, увидел одно сообщение в `cl` (`depth: 1`): узел-посредник пересылает операции на узел, где живёт очередь.
- Подключение к любому узлу даёт доступ ко всем очередям, но не означает, что очередь хранится на этом узле.

## Отказ узла

Остановим `rmq1` — узел, где живёт classic-очередь и лидер quorum-очереди. `node_failure.py`:

```python
import time

from cluster_utils import connect, depth, docker, publish

docker("stop", "rmq1")  # the node where the classic queue lives
time.sleep(5)
print("classic with rmq1 down:", depth("rmq3", "cl"))
print("quorum depth with rmq1 down:", depth("rmq3", "qu"))
print("publish to quorum with rmq1 down:", publish("rmq3", "qu", b"q3"))

connection = connect("rmq3")
channel = connection.channel()
consumed = []
while (message := channel.basic_get("qu", auto_ack=True))[0]:
    consumed.append(message[2].decode())
print("consumed from quorum:", consumed)
connection.close()
```

```text
classic with rmq1 down: ChannelClosedByBroker (404, "NOT_FOUND - queue 'cl' in vhost '/' process is stopped by supervisor")
quorum depth with rmq1 down: 2
publish to quorum with rmq1 down: ack
consumed from quorum: ['q1', 'q2', 'q3']
```

Разбор:

- **Classic:** очередь `cl` недоступна, пока её узел остановлен: `404`. Persistent-сообщение не потеряно, оно вернётся после запуска `rmq1` (ниже: `classic message back: 1`).
- **Quorum:** очередь продолжила работать на двух оставшихся узлах: глубина видна (2), публикация подтверждена (`ack`), прочитаны `q1`, `q2` и новое `q3`. Потерянных сообщений нет.
- Это и есть смысл quorum-очередей: они переживают отказ узла, а обычная очередь — нет.

## Большинство и кворум

Quorum-очередь работает, пока доступно **большинство** реплик: 2 из 3 (3 из 5, 4 из 7). Алгоритм консенсуса (Raft) принимает запись, когда её подтвердило большинство; без большинства он не может безопасно выбрать лидера или принять запись, потому что иначе две части разорванного кластера принимали бы разные записи. `majority.py` останавливает ещё и `rmq2` (одна `rmq1` уже остановлена), оставляя один узел из трёх, затем запускает остановленные узлы.

```python
import time

from cluster_utils import depth, docker, publish, wait_ready

docker("stop", "rmq2")  # rmq1 is already stopped: one node of three is left
time.sleep(5)
print("publish with 1 of 3 nodes:", publish("rmq3", "qu", b"q4"))

docker("start", "rmq1", "rmq2")
for node in ("rmq1", "rmq2"):
    wait_ready(node)
time.sleep(10)  # let the quorum queue elect a leader
print("publish after recovery:", publish("rmq3", "qu", b"q5"))
print("classic message back:", depth("rmq3", "cl"))
```

```text
publish with 1 of 3 nodes: timeout
publish after recovery: ack
classic message back: 1
```

Разбор:

- С одним узлом из трёх подтверждения нет (`timeout`): без большинства очередь не принимает запись, чтобы не нарушить согласованность.
- После запуска узлов и выбора лидера публикация снова подтверждается, а persistent-сообщение в `cl` вернулось.
- Поэтому кластер из **двух** узлов не даёт отказоустойчивости для quorum-очередей: при отказе любого из двух большинства нет. Нужны три узла и более (нечётное число).

Убрать стенд:

```bash
docker compose -p learn-cluster down -v
```

## Когда использовать

| Ситуация | Решение |
|---|---|
| Данные нельзя терять, брокер должен переживать отказ узла | кластер из 3 узлов и quorum-очереди |
| Допустима недоступность очереди на время отказа | один узел и classic |
| Нужен журнал для многих читателей | stream (реплицируется между узлами) |
| Два узла «для надёжности» | не помогает: нужны три |
| Несколько дата-центров | не растягивать кластер: [federation и shovel](../12-federation-and-shovel/basics.ru.md) |

| Критерий | Кластер RabbitMQ + quorum | Один узел RabbitMQ | [Kafka](../../../kafka/modules/07-replication-and-availability/basics.ru.md) |
|---|---|---|---|
| Отказ одного узла | работа продолжается (3 узла) | остановка | работа продолжается (RF=3) |
| Модель репликации | Raft, большинство реплик | нет | ISR, лидер партиции |
| Что реплицируется | quorum и stream очереди | ничего | все партиции |
| Минимум узлов | 3 | 1 | 3 (RF=3) |
| Метаданные | общие для всего кластера | локальные | в контроллере (KRaft) |

## Попробуйте сами

<details>
<summary>1. Остановите только <code>rmq3</code> и выполните <code>cluster_status</code> на <code>rmq1</code>. Что изменится?</summary>

`rmq3` останется в списке «Disk Nodes» (он по-прежнему член кластера), но исчезнет из «Running Nodes». После `docker start rmq3` он вернётся в оба списка без повторного присоединения.

</details>

<details>
<summary>2. Остановите <code>rmq2</code> и <code>rmq3</code>, оставив только <code>rmq1</code>. Будет ли работать classic-очередь <code>cl</code> на <code>rmq1</code>?</summary>

Да: classic-очередь не зависит от других узлов, она живёт на `rmq1` (в проверочном запуске глубина 1 и публикация подтверждена). Quorum-очередь при этом остановится: публикация в `qu` вернула `timeout` (один узел из трёх — нет большинства). Классическая очередь недоступна только вместе со своим узлом.

</details>

<details>
<summary>3. Сколько узлов может отказать в кластере из пяти, чтобы quorum-очередь продолжала принимать записи?</summary>

Два: для работы нужно большинство, то есть три узла из пяти. Если откажут три, запись остановится.

</details>

## Типичные ошибки новичков

- ❌ Считать, что кластер автоматически реплицирует все очереди → ✅ classic остаётся на одном узле, реплицируются quorum и stream.
- ❌ Кластер из двух узлов «для надёжности» → ✅ при отказе одного из двух большинства нет; нужны три и более.
- ❌ Подключать клиентов только к одному узлу → ✅ список узлов или балансировщик, реконнект.
- ❌ Оставлять учебный Erlang-cookie → ✅ секрет, одинаковый на узлах кластера.
- ❌ Считать, что кластер защищает от потери данных, если сообщения не persistent → ✅ durable + persistent + quorum.
- ❌ Растягивать кластер между удалёнными дата-центрами → ✅ federation или shovel.

## Итоги

- Кластер объединяет узлы: метаданные общие, клиент подключается к любому узлу.
- Сообщения хранятся на узлах очереди: classic — на одном, quorum — на нескольких с лидером.
- При отказе узла classic-очередь недоступна, а quorum продолжает работу, пока есть большинство реплик.
- Без большинства quorum-очередь не принимает записи: для отказоустойчивости нужны три узла и более.
- Присоединение к кластеру стирает данные присоединяемого узла.

**Дальше:** кластер работает, но как узнать, что один узел перегружен, а очередь растёт? Что мерить и когда реагировать — [модуль 09 · Мониторинг и эксплуатация](../09-monitoring/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — обслуживание узлов, критичность кворума
- Раньше: [07 · Типы очередей](../07-queue-types/basics.ru.md)
- Следующий модуль: [09 · Мониторинг и эксплуатация](../09-monitoring/basics.ru.md)
- Аналог в другом треке: [Kafka: репликация и доступность](../../../kafka/modules/07-replication-and-availability/basics.ru.md), [Kubernetes](../../../kubernetes/overview.ru.md)

## Источники

- [Clustering Guide](https://www.rabbitmq.com/docs/clustering)
- [Quorum Queues](https://www.rabbitmq.com/docs/quorum-queues)
- [Reliability Guide](https://www.rabbitmq.com/docs/reliability)
