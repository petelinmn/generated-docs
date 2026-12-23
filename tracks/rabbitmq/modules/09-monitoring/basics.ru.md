---
title: "Мониторинг и эксплуатация: основы"
lang: ru
track: rabbitmq
kind: module
doc: basics
slug: 09-monitoring
part: 2
tags: [rabbitmq, monitoring, management-api, rabbitmqctl, health-check, queue-depth]
versions: "RabbitMQ 4.4.2 (management plugin); Python pika 1.5.2"
status: draft
updated: 2026-12-23
---

# Мониторинг и эксплуатация: основы

🌐 **Русский** · [English](basics.ru.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [03 · Очереди и доставка](../03-queues-and-delivery/basics.ru.md), [08 · Кластеризация](../08-clustering/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Брокер заказов настроен, подтверждения включены, узлы в кластере. Но однажды склад жалуется, что накладные приходят с опозданием на час. Что случилось: потребители отстали, один из них завис, очередь растёт, или кончилась память на узле? Не посмотрев на брокер, этого не понять. Мониторинг отвечает на два вопроса: **здоров ли брокер** и **успевают ли потребители за издателями**.

Модуль отвечает на вопросы:

1. **Что смотреть в первую очередь**: какие числа очередей, соединений и узлов говорят о проблеме?
2. **Чем смотреть**: HTTP API управления, командная строка `rabbitmqctl`, проверки здоровья.
3. **Как по числам отличить** медленного потребителя, зависшего и отсутствующего.

После модуля вы сможете по состоянию очереди сказать, что с ней не так, и написать проверку здоровья для автоматического мониторинга. Следующий шаг — [управление потоком и производительность](../10-performance/basics.ru.md).

## Как устроен мониторинг

Аналогия — приборная панель автомобиля: скорость, обороты, температура. Один прибор мало что говорит, зато по их сочетанию видно, что происходит. У RabbitMQ несколько способов считать приборы: плагин управления (management) отдаёт числа по HTTP и показывает их в веб-интерфейсе, `rabbitmqctl` и `rabbitmq-diagnostics` читают состояние узла из командной строки, а плагин `rabbitmq_prometheus` публикует метрики для Prometheus (его настраивают в [продвинутой теории](advanced.ru.md)).

```mermaid
flowchart LR
    B[Брокер RabbitMQ] -->|HTTP :15672| API[API и веб-интерфейс<br/>management]
    B -->|CLI на узле| CLI[rabbitmqctl<br/>rabbitmq-diagnostics]
    B -->|HTTP :15692| PR[rabbitmq_prometheus]
    API --> H[Проверки здоровья<br/>скрипты, оркестратор]
    PR --> G[Prometheus и Grafana]
```

## Подготовка

Нужны брокер с плагином управления (образ `rabbitmq:4-management`: веб-интерфейс на порту 15672) и `pika` из [модуля 01](../01-messaging-basics/basics.ru.md#подготовка). Учётная запись `guest`/`guest` годится только для учебного образа ([модуль 11](../11-security/basics.ru.md)). Общий файл `monitor_utils.py`:

```python
import base64
import json
import urllib.error
import urllib.request

import pika

AUTH = {"Authorization": "Basic " + base64.b64encode(b"guest:guest").decode()}  # lab image only


def http_get(url):
    """Return (status, body) of an HTTP GET with the lab credentials."""
    try:
        request = urllib.request.Request(url, headers=AUTH)
        with urllib.request.urlopen(request, timeout=10) as response:
            return response.status, response.read().decode()
    except urllib.error.HTTPError as error:
        return error.code, error.read().decode()


def api(path):
    """Call the management HTTP API and parse the JSON answer."""
    return json.loads(http_get("http://localhost:15672/api" + path)[1])


def connect(name):
    """Open a connection that carries a readable name in the management UI."""
    return pika.Connection(pika.ConnectionParameters(
        "localhost", client_properties={"connection_name": name}))
```

- `api` вызывает HTTP API управления и разбирает JSON; `http_get` возвращает код ответа и тело.
- `connect(name)` открывает соединение с читаемым именем: оно появится в интерфейсе и поможет найти приложение.
- В пути API vhost `/` записывается как `%2F` (URL-кодирование).

Для опытов нужна очередь, у которой есть что показать. `stuck_consumer.py` публикует в очередь `mon` десять сообщений и запускает потребителя с `prefetch_count=3`, который берёт три сообщения и никогда не подтверждает. Запустите его в отдельном терминале и оставьте работать (остановка — `Ctrl+C`), а примеры ниже выполняйте в другом.

```python
import time

from monitor_utils import connect

connection = connect("monitor-demo")
channel = connection.channel()
channel.queue_declare("mon", durable=True)
channel.queue_purge("mon")
for i in range(10):
    channel.basic_publish("", "mon", f"m{i}".encode())

worker = connection.channel()  # takes 3 messages and never acknowledges them
worker.basic_qos(prefetch_count=3)
worker.basic_consume("mon", lambda *args: None)
print("holding the consumer open; press Ctrl+C to stop")
while True:
    time.sleep(1)
```

Подождите несколько секунд: статистика в management обновляется с задержкой, и числа API не совпадают с только что выполненными действиями мгновенно.

## Что смотреть в первую очередь

| Что | Зачем |
|---|---|
| глубина очереди (`messages_ready`) | копится ли работа |
| неподтверждённые (`messages_unacknowledged`) | сколько сообщений «в работе» и не завис ли потребитель |
| потребители (`consumers`) | кто-то вообще читает очередь |
| соединения и каналы | утечки, кто подключён |
| оповещения (alarms) | память и диск узла |

Из первых двух строк складывается общая глубина: `messages = messages_ready + messages_unacknowledged`.

Тревожит не само число, а его динамика. Нулевая глубина — норма для быстрого потребителя; тысяча сообщений, которая за час не изменилась, может быть обычным накоплением перед пакетной обработкой; а сотня, которая растёт каждую минуту, означает, что потребители не успевают. Поэтому числа сохраняют во времени (графики, история) и сравнивают с обычным уровнем, а не с «магическим» порогом.

## HTTP API управления

Плагин управления даёт веб-интерфейс на порту 15672 и HTTP API по тому же адресу. `api_queue.py`:

```python
from monitor_utils import api

queue = api("/queues/%2F/mon")  # %2F is the default virtual host "/"
print({key: queue.get(key) for key in
       ("messages", "messages_ready", "messages_unacknowledged", "consumers", "state", "type")})

totals = api("/vhosts/%2F")
print("vhost totals:", {key: totals[key] for key in ("messages", "messages_ready", "messages_unacknowledged")})
```

```text
{'messages': 10, 'messages_ready': 7, 'messages_unacknowledged': 3, 'consumers': 1, 'state': 'running', 'type': 'classic'}
vhost totals: {'messages': 10, 'messages_ready': 7, 'messages_unacknowledged': 3}
```

Разбор:

- В очереди 10 сообщений: 7 готовы к выдаче и 3 — у потребителя, который их не подтвердил (`messages_ready + messages_unacknowledged`).
- `consumers: 1` — очередь читают; `state: running` — очередь работает.
- Те же числа на уровне vhost: сумма по всем очередям. В `message_stats` очереди лежат счётчики и скорости (`ack`, `deliver_get`, `publish` и другие).

## Соединения, каналы, потребители

`api_clients.py`:

```python
from monitor_utils import api

print("connections:", [c["client_properties"].get("connection_name") for c in api("/connections")])
print("channels:", sorted((c["number"], c["prefetch_count"], c["messages_unacknowledged"])
                          for c in api("/channels")))
print("consumers:", [(c["queue"]["name"], c["prefetch_count"], c["ack_required"])
                     for c in api("/consumers")])
```

```text
connections: ['monitor-demo']
channels: [(1, 0, 0), (2, 3, 3)]
consumers: [('mon', 3, True)]
```

- Соединение найдено по заданному имени `monitor-demo`: с читаемыми именами видно, какое приложение подключено.
- Каналов два: первый (номер 1) без prefetch и неподтверждённых, второй (номер 2) с `prefetch_count` 3 и тремя неподтверждёнными сообщениями: потребитель держит три сообщения.
- Единственный потребитель — очередь `mon`, prefetch 3, `ack_required=True`.

## Командная строка

Те же сведения без HTTP дают `rabbitmqctl` и `rabbitmq-diagnostics` внутри контейнера:

```bash
docker exec learn-rabbit rabbitmqctl list_queues name messages_ready messages_unacknowledged consumers
docker exec learn-rabbit rabbitmq-diagnostics check_running
docker exec learn-rabbit rabbitmqctl list_consumers
```

```text
name	messages_ready	messages_unacknowledged	consumers
mon	7	3	1
RabbitMQ on node rabbit@learn-rabbit is fully booted and running
queue_name	channel_pid	consumer_tag	ack_required	prefetch_count	active	arguments
mon	<rabbit@learn-rabbit.1798036980.7483.0>	ctag2.2b802085a36a476aa5ce0ce988663d82	true	3	true	[]
```

`list_queues` показывает ту же глубину (7 и 3), а `check_running` отвечает, что узел полностью запущен. Для соединений и каналов есть `list_connections` и `list_channels`. Значения вроде `<rabbit@learn-rabbit.…>` и `ctag…` у вас будут другими. CLI удобна на самом сервере, когда HTTP API недоступен.

## Проверка здоровья

Для автоматического мониторинга нужен простой ответ «в порядке или нет». `health.py`:

```python
import json

from monitor_utils import http_get

status, body = http_get("http://localhost:15672/api/health/checks/alarms")
print("health check:", status, json.loads(body)["status"])
```

```text
health check: 200 ok
```

`GET /api/health/checks/alarms` отвечает `200` и `ok`, пока на узлах нет оповещений (alarms) о нехватке памяти или диска; при тревоге он возвращает код 503 ([продвинутая теория](advanced.ru.md#оповещения-памяти-и-диска)). Эту проверку используют оркестраторы и системы мониторинга: код ответа проще разбирать, чем JSON.

## Что делать, когда очередь растёт

По глубине очереди можно отличить три типичные ситуации.

| Что видно | Диагноз | Что делать |
|---|---|---|
| `consumers: 0`, `messages_ready` растёт | потребителей нет | запустить или перезапустить потребителей, проверить подключения |
| `messages_ready` растёт, `messages_unacknowledged` на уровне prefetch | потребители работают, но не успевают | добавить потребителей, ускорить обработку |
| `messages_unacknowledged` не уменьшается, подтверждений нет | потребитель завис | найти и перезапустить зависшего ([модуль 03](../03-queues-and-delivery/basics.ru.md#ack-nack-reject)) |

`growing.py` воспроизводит вторую ситуацию: издатель отправляет около 50 сообщений в секунду, а потребитель с `prefetch_count=5` обрабатывает около 10.

```python
import threading
import time

from monitor_utils import api, connect

publisher = connect("shop-publisher")
pub_channel = publisher.channel()
pub_channel.queue_declare("growing", durable=True)
pub_channel.queue_purge("growing")

consumer = connect("slow-consumer")
con_channel = consumer.channel()
con_channel.basic_qos(prefetch_count=5)


def on_message(ch, method, properties, body):
    time.sleep(0.1)  # about 10 messages per second
    ch.basic_ack(method.delivery_tag)


con_channel.basic_consume("growing", on_message)

for second in range(1, 21):  # about 50 messages per second
    for _ in range(50):
        pub_channel.basic_publish("", "growing", b"order")
    time.sleep(1)
    if second in (10, 20):  # read while the load is still running
        queue = api("/queues/%2F/growing")
        print(f"after {second:>2} s: ready={queue['messages_ready']:>4}, "
              f"unacked={queue['messages_unacknowledged']}, consumers={queue['consumers']}")

pub_channel.queue_delete("growing")
publisher.close()
consumer.close()
```

```text
after 10 s: ready= 196, unacked=5, consumers=1
after 20 s: ready= 696, unacked=5, consumers=1
```

Очередь за 10 секунд выросла на 500 сообщений, неподтверждённых всё время столько, сколько разрешает prefetch (5), потребитель на месте (`consumers=1`): потребителю не хватает скорости, и для него нужна подмога. Числа отстают от реальности на несколько секунд из-за задержки статистики, но тенденция видна. Если бы потребителей не было, было бы `consumers=0`, а если бы потребитель завис, `unacked` остановился бы без движения при том, что подтверждений нет.

## Когда использовать

| Задача | Чем смотреть |
|---|---|
| Посмотреть состояние, разобраться руками | веб-интерфейс management |
| Скрипт или автоматическая проверка | HTTP API или `health/checks` |
| Доступ только на сервер, HTTP закрыт | `rabbitmqctl`, `rabbitmq-diagnostics` |
| Графики, история, алерты | Prometheus + Grafana ([продвинутая теория](advanced.ru.md)) |
| Проверка узла оркестратором (Kubernetes) | `rabbitmq-diagnostics check_running` и подобные |

| Критерий | RabbitMQ: глубина очереди | [Kafka](../../../kafka/modules/09-monitoring/basics.ru.md): lag | HTTP-сервис: очередь запросов |
|---|---|---|---|
| Что показывает отставание | `messages_ready` | lag = конец журнала − позиция группы | длина очереди в пуле потоков |
| Сколько в работе | `messages_unacknowledged` | нет (позиция сдвигается подтверждением) | активные запросы |
| Источник | management API, CLI, Prometheus | `kafka-consumer-groups`, JMX | метрики приложения |
| Тревога | рост `messages_ready` | рост lag | рост задержки ответа |

## Попробуйте сами

<details>
<summary>1. Остановите <code>stuck_consumer.py</code> и сразу выполните <code>api_queue.py</code>. Что станет с неподтверждёнными сообщениями?</summary>

Брокер вернёт три неподтверждённых сообщения в очередь: через несколько секунд (когда обновится статистика) будет `messages_ready: 10`, `messages_unacknowledged: 0`, `consumers: 0` (проверено запуском). Это та же логика, что в [модуле 03](../03-queues-and-delivery/basics.ru.md): неподтверждённое возвращается при разрыве соединения.

</details>

<details>
<summary>2. Назовите соединение иначе, не передавая <code>connection_name</code>. Что покажет <code>api_clients.py</code>?</summary>

В списке соединений будет `None` вместо имени (проверено: `['None', 'monitor-demo']`): `client_properties` без `connection_name` не содержит такого поля, и найти приложение придётся по адресу и порту. Именованные соединения избавляют от этого.

</details>

<details>
<summary>3. В какой момент <code>health.py</code> вернёт не <code>200</code>?</summary>

Когда на узле сработает оповещение (alarm): память превысила порог или свободное место на диске упало ниже допустимого. В этот момент брокер блокирует издателей, а проверка отвечает `503` ([продвинутая теория](advanced.ru.md#оповещения-памяти-и-диска)).

</details>

## Типичные ошибки новичков

- ❌ Смотреть только `messages` → ✅ отдельно `messages_ready` и `messages_unacknowledged`.
- ❌ Не называть соединения → ✅ `connection_name` в `client_properties`.
- ❌ Считать числа API мгновенными → ✅ статистика обновляется с задержкой.
- ❌ Оставить `guest`/`guest` → ✅ отдельный пользователь с минимальными правами ([модуль 11](../11-security/basics.ru.md)).
- ❌ Мониторить только очереди → ✅ ещё и узлы: память, диск, оповещения.
- ❌ Опрашивать API слишком часто → ✅ интервал в пределах периода обновления статистики.

## Итоги

- Первое, что смотрят: глубина очереди (`messages_ready`), неподтверждённые, число потребителей, оповещения.
- Эти числа дают HTTP API управления, командная строка `rabbitmqctl` и метрики Prometheus.
- По сочетанию чисел различают отсутствие потребителей, медленного и зависшего потребителя.
- Проверка `health/checks/alarms` — простой ответ «в порядке или нет» для автоматики.
- Статистика management отстаёт на несколько секунд; соединениям нужны читаемые имена.

**Дальше:** мониторинг показал, что очередь растёт и потребитель не успевает. Что делать, чтобы брокер и приложения работали быстрее и устойчивее под нагрузкой — [модуль 10 · Управление потоком и производительность](../10-performance/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — Prometheus, оповещения
- Раньше: [08 · Кластеризация](../08-clustering/basics.ru.md), [03 · Очереди и доставка](../03-queues-and-delivery/basics.ru.md)
- Следующий модуль: [10 · Управление потоком и производительность](../10-performance/basics.ru.md)
- Аналог: [Kafka: мониторинг](../../../kafka/modules/09-monitoring/basics.ru.md), [наблюдаемость](../../../observability/overview.ru.md)

## Источники

- [Management Plugin](https://www.rabbitmq.com/docs/management)
- [Monitoring](https://www.rabbitmq.com/docs/monitoring)
- [rabbitmqctl](https://www.rabbitmq.com/docs/man/rabbitmqctl.8)
