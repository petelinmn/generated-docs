---
title: "Kafka Connect: базовый уровень"
lang: ru
track: kafka
kind: module
doc: basics
slug: 08-kafka-connect
part: 2
tags: [kafka-connect, connector, source-connector, sink-connector, rest-api, distributed-mode]
versions: "Apache Kafka 4.3.1 (Kafka Connect, режим distributed); Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-28
---

# Kafka Connect: базовый уровень

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Пререквизиты:** [01 · Основы Kafka](../01-kafka-basics/basics.ru.md), [07 · Репликация и доступность](../07-replication-and-availability/basics.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Заказы интернет-магазина попадают в Kafka от приложения, которое пишет производитель ([модуль 02](../02-producers/basics.ru.md)). Но часть данных появляется не в приложении: строки в файле журнала, записи в базе, выгрузки от партнёра. Их тоже нужно загрузить в Kafka, а обратно, из тем, выгрузить в хранилище или файлы. Писать для каждой такой связи собственный производитель или потребитель долго, и каждый придётся заново учить повторным попыткам, учёту позиции и отказам.

Этот модуль отвечает на вопросы:

1. **Что такое Kafka Connect** и чем он лучше собственного кода интеграции?
2. **Как устроены источники и приёмники** и из чего состоит коннектор?
3. **Как запустить, проверить, приостановить и удалить коннектор** через REST API?

Кластер из трёх брокеров взят из [модуля 07](../07-replication-and-availability/basics.ru.md#подготовка). После модуля вы сможете перенести строки файла в тему и обратно и управлять коннекторами.

## Что такое Kafka Connect

**Kafka Connect** — часть Apache Kafka: готовая среда для переноса данных между Kafka и внешними системами без написания кода. Работу выполняют **коннекторы** (connectors) — подключаемые модули для конкретной системы: базы данных, объектного хранилища, поисковой системы, файлов.

Аналогия — розетки и переходники. Kafka — единая шина, а коннектор — переходник под конкретное устройство. Производитель из модуля 02 — это провод, который вы паяете сами для каждого устройства; коннектор — готовая вилка.

Коннекторы бывают двух видов:

| Вид | Направление | Пример |
|---|---|---|
| **Source** (источник) | внешняя система → Kafka | `FileStreamSourceConnector`: строки файла → записи темы |
| **Sink** (приёмник) | Kafka → внешняя система | `FileStreamSinkConnector`: записи темы → строки файла |

```mermaid
flowchart LR
    F1[(Файл заказов)] -->|источник| C1[Воркер Connect]
    C1 --> T[Тема orders-raw]
    T --> C2[Воркер Connect]
    C2 -->|приёмник| F2[(Копия файла)]
    C1 -. состояние .-> I[(Внутренние темы<br/>connect-offsets, -configs, -status)]
    C2 -. состояние .-> I
```

Из чего состоит Connect:

- **Воркер** (worker) — процесс Connect. Он принимает команды по REST и выполняет коннекторы.
- **Коннектор** — настройка переноса: «какой файл читать, в какую тему писать».
- **Задача** (task) — единица работы коннектора. Коннектор делится на задачи, которые выполняются параллельно; число задач ограничивает `tasks.max`.
- **Конвертер** (converter) — превращает данные Connect в байты записи Kafka и обратно (как сериализатор из [модуля 06](../06-schemas-and-serialization/basics.ru.md)).
- В режиме **distributed** воркеры образуют группу: делят задачи между собой и хранят настройки, позиции и статусы **в темах Kafka** (`connect-configs`, `connect-offsets`, `connect-status`). Поэтому воркер без собственного состояния можно заменить, а при отказе его задачи перейдут к другому воркеру.

## Подготовка

Нужен кластер из трёх брокеров: файл `compose.yaml` из [модуля 07](../07-replication-and-availability/basics.ru.md#подготовка) и файл `cluster.py` оттуда же в той же папке. Добавьте файл настроек воркера `worker.properties`:

```properties
bootstrap.servers=kafka1:19092,kafka2:19092,kafka3:19092
group.id=connect-cluster
key.converter=org.apache.kafka.connect.json.JsonConverter
value.converter=org.apache.kafka.connect.json.JsonConverter
key.converter.schemas.enable=false
value.converter.schemas.enable=false
offset.storage.topic=connect-offsets
config.storage.topic=connect-configs
status.storage.topic=connect-status
offset.storage.replication.factor=3
config.storage.replication.factor=3
status.storage.replication.factor=3
plugin.path=/tmp/plugins
rest.port=8083
```

- `group.id` — группа воркеров; воркеры с одним `group.id` образуют один кластер Connect.
- `JsonConverter` без схем: значения записываются как JSON.
- Три темы `*.storage.topic` хранят состояние; RF=3 переживает отказ брокера ([модуль 07](../07-replication-and-availability/basics.ru.md#acks-и-mininsyncreplicas)).
- `plugin.path` — папка с коннекторами.

И `connect.yaml` — дополнительный сервис к кластеру:

```yaml
services:
  connect:
    image: apache/kafka:4.3.1
    container_name: connect
    ports: ["8083:8083"]
    volumes:
      - ./worker.properties:/etc/worker.properties:ro
    depends_on: [kafka1, kafka2, kafka3]
    command:
      - sh
      - -c
      - mkdir -p /tmp/plugins && cp /opt/kafka/libs/connect-file-*.jar /tmp/plugins/ && exec /opt/kafka/bin/connect-distributed.sh /etc/worker.properties
```

Команда копирует в `plugin.path` учебные файловые коннекторы, которые поставляются с Kafka, и запускает воркер. Запуск:

```bash
docker compose -f compose.yaml -f connect.yaml up -d
```

Через полминуты воркер отвечает на REST-запросы. Помощники для опытов, файл `connect_utils.py`:

```python
import json
import subprocess
import time
import urllib.error
import urllib.request

from confluent_kafka import Consumer, TopicPartition

from cluster import BOOTSTRAP

CONNECT = "http://localhost:8083"


def rest(method, path, body=None):
    """Call the Connect REST API; return (HTTP status, parsed JSON or None)."""
    data = json.dumps(body).encode() if body is not None else None
    request = urllib.request.Request(CONNECT + path, data=data, method=method,
                                     headers={"Content-Type": "application/json"})
    try:
        with urllib.request.urlopen(request) as response:
            text = response.read().decode()
            return response.status, (json.loads(text) if text else None)
    except urllib.error.HTTPError as e:
        return e.code, json.loads(e.read().decode())


def sh(command):
    """Run a shell command inside the connect container and return its output."""
    result = subprocess.run(["docker", "exec", "connect", "sh", "-c", command],
                            capture_output=True, text=True, check=True)
    return result.stdout


def wait_running(name, timeout=30):
    """Wait until the connector and all its tasks are RUNNING."""
    deadline = time.time() + timeout
    while time.time() < deadline:
        code, status = rest("GET", f"/connectors/{name}/status")
        if code == 200 and status["connector"]["state"] == "RUNNING" and status["tasks"] \
                and all(t["state"] == "RUNNING" for t in status["tasks"]):
            return status
        time.sleep(0.5)
    raise TimeoutError(name)


def read(topic, expected, timeout=20):
    """Read the topic from the beginning until `expected` records are seen."""
    consumer = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": f"reader-{time.time()}",
                         "auto.offset.reset": "earliest"})
    consumer.assign([TopicPartition(topic, 0, 0)])
    values = []
    deadline = time.time() + timeout
    while len(values) < expected and time.time() < deadline:
        msg = consumer.poll(0.5)
        if msg is not None and msg.error() is None:
            values.append(msg.value().decode())
    consumer.close()
    return values
```

- `rest` вызывает REST API и возвращает код ответа и JSON.
- `sh` выполняет команду внутри контейнера `connect` (в нём лежат файлы, которые читает и пишет коннектор).
- `wait_running` ждёт, пока коннектор и его задачи перейдут в состояние `RUNNING`.
- `read` читает тему с начала.

## REST API

Воркером управляют по HTTP на порту 8083. Основные запросы:

| Запрос | Что делает |
|---|---|
| `GET /` | версия воркера и идентификатор кластера |
| `GET /connector-plugins` | доступные классы коннекторов |
| `POST /connectors` | создать коннектор |
| `GET /connectors` | список коннекторов |
| `GET /connectors/<имя>/status` | состояние коннектора и задач |
| `PUT /connectors/<имя>/pause`, `/resume` | приостановить и продолжить |
| `DELETE /connectors/<имя>` | удалить коннектор |

Проверка воркера и плагинов:

```bash
curl -s localhost:8083/
curl -s localhost:8083/connector-plugins
```

```text
{"version":"4.3.1","commit":"26b251a451ce941d","kafka_cluster_id":"MkU3OEVBNTcwNTJENDM2Qk"}
[{"class":"org.apache.kafka.connect.file.FileStreamSinkConnector","type":"sink","version":"4.3.1"},{"class":"org.apache.kafka.connect.file.FileStreamSourceConnector","type":"source","version":"4.3.1"},{"class":"org.apache.kafka.connect.mirror.MirrorCheckpointConnector","type":"source","version":"4.3.1"},...]
```

`kafka_cluster_id` совпадает с `CLUSTER_ID` кластера: воркер подключён к нему. Среди плагинов — два файловых коннектора и три коннектора `Mirror*` (репликация между кластерами, встроены в Kafka). Файловые коннекторы — **учебные примеры из поставки Kafka**, а не решение для рабочих данных (по документации): для баз и хранилищ берут специализированные коннекторы.

## Источник: файл → тема

Источник читает файл `/tmp/orders.txt` внутри контейнера `connect` и пишет каждую строку в тему `orders-raw`. Файл — заказы в виде строк «номер покупатель сумма».

`source.py`:

```python
from cluster import fresh_topic
from connect_utils import read, rest, sh, wait_running

fresh_topic("orders-raw", partitions=1)
sh("printf 'order-1 alice 30\\norder-2 boris 12\\n' > /tmp/orders.txt")

code, created = rest("POST", "/connectors", {"name": "orders-source", "config": {
    "connector.class": "org.apache.kafka.connect.file.FileStreamSourceConnector",
    "tasks.max": "1",
    "file": "/tmp/orders.txt",
    "topic": "orders-raw",
}})
print("create:", code, created["name"], created["type"])
print("status:", wait_running("orders-source"))
print("topic:", read("orders-raw", 2))

sh("echo 'order-3 erin 7' >> /tmp/orders.txt")
print("after append:", read("orders-raw", 3))
```

```text
create: 201 orders-source source
status: {'name': 'orders-source', 'connector': {'state': 'RUNNING', 'worker_id': '172.20.0.5:8083', 'version': '4.3.1'}, 'tasks': [{'id': 0, 'state': 'RUNNING', 'worker_id': '172.20.0.5:8083', 'version': '4.3.1'}], 'type': 'source'}
topic: ['"order-1 alice 30"', '"order-2 boris 12"']
after append: ['"order-1 alice 30"', '"order-2 boris 12"', '"order-3 erin 7"']
```

Разбор:

- `create: 201` — коннектор создан. В настройках: класс коннектора, `tasks.max`, файл и тема. У источника параметр называется `topic`.
- В `status` и коннектор, и его задача (`id: 0`) в состоянии `RUNNING`; `worker_id` — воркер, который их выполняет.
- В теме две записи: строки файла. Значения в кавычках — это JSON-строки: `JsonConverter` записывает строку как JSON.
- После добавления в файл строки `order-3 erin 7` она появилась в теме сама: источник постоянно следит за файлом, а запомненная позиция в `connect-offsets` гарантирует, что старые строки не будут прочитаны повторно (первые две остались в единственном экземпляре).

## Приёмник: тема → файл

Приёмник читает тему и записывает значения в файл.

`sink.py`:

```python
import time

from connect_utils import rest, sh, wait_running

code, created = rest("POST", "/connectors", {"name": "orders-sink", "config": {
    "connector.class": "org.apache.kafka.connect.file.FileStreamSinkConnector",
    "tasks.max": "1",
    "file": "/tmp/orders-copy.txt",
    "topics": "orders-raw",
}})
print("create:", code, created["name"], created["type"])
wait_running("orders-sink")
time.sleep(3)
print("sink file:", sh("cat /tmp/orders-copy.txt").splitlines())
```

```text
create: 201 orders-sink sink
sink file: ['order-1 alice 30', 'order-2 boris 12', 'order-3 erin 7']
```

Файл-копия содержит все три строки, уже без кавычек: приёмник преобразовал JSON-строки обратно в текст. У приёмника параметр называется `topics` (список тем через запятую), у источника — `topic` (одна тема). Внутри приёмник работает как обычный потребитель в группе `connect-orders-sink`, поэтому читает тему своим темпом и помнит позицию.

## Управление коннекторами

`manage.py`:

```python
import time

from connect_utils import read, rest, sh

print("list:", rest("GET", "/connectors")[1])

print("pause:", rest("PUT", "/connectors/orders-sink/pause")[0])
time.sleep(2)
print("state:", rest("GET", "/connectors/orders-sink/status")[1]["connector"]["state"])
sh("echo 'order-4 alice 5' >> /tmp/orders.txt")
time.sleep(3)
print("file while paused:", sh("wc -l < /tmp/orders-copy.txt").strip(), "lines")
print("resume:", rest("PUT", "/connectors/orders-sink/resume")[0])
time.sleep(3)
print("file after resume:", sh("wc -l < /tmp/orders-copy.txt").strip(), "lines")

code, error = rest("POST", "/connectors", {"name": "bad", "config": {"connector.class": "no.such.Connector"}})
print("bad class:", code, error["message"][:90])

print("delete:", rest("DELETE", "/connectors/orders-source")[0])
print("list after delete:", rest("GET", "/connectors")[1])
print("topic still has:", len(read("orders-raw", 4)), "records")
```

```text
list: ['orders-sink', 'orders-source']
pause: 202
state: PAUSED
file while paused: 3 lines
resume: 202
file after resume: 4 lines
bad class: 400 Failed to find any class that implements Connector and which name matches no.such.Connecto
delete: 204
list after delete: ['orders-sink']
topic still has: 4 records
```

- `pause` и `resume` возвращают `202` (принято к исполнению); в состоянии `PAUSED` приёмник перестал писать (в файле осталось 3 строки, хотя в теме уже 4), после `resume` дописал недостающую — **ничего не потеряно**.
- Неверный класс коннектора отклонён сразу с кодом `400` и понятным сообщением, коннектор не создан.
- `delete` возвращает `204`; коннектор исчезает из списка, а **тема с данными остаётся** (4 записи): удаляется настройка переноса, не результат.

## Когда использовать

| Сценарий | Подходит ли Connect |
|---|---|
| Загрузить таблицы базы или изменения из неё в Kafka | да: готовые коннекторы баз данных |
| Выгрузить темы в объектное хранилище, поисковый индекс, хранилище данных | да: коннекторы-приёмники |
| Перенести данные между кластерами Kafka | да: встроенные `Mirror*` |
| Бизнес-логика над каждой записью (проверки, обогащение) | нет: пишите потребителя или [потоковую обработку](../12-stream-processing/overview.ru.md) |
| Нужной системы нет среди коннекторов, и перенос нетривиален | нет: пишите свой производитель или потребитель (или свой коннектор, если система нужна многим) |

| Критерий | Kafka Connect | Свой производитель/потребитель | Универсальные ETL-системы |
|---|---|---|---|
| Код | настройка, без кода | пишете и сопровождаете сами | настройка, часто визуальная |
| Позиция, повторы, отказы | встроены | реализуете сами | свои механизмы |
| Масштабирование | задачи и воркеры | сами | зависит от системы |
| Гибкость логики | ограниченная (простые преобразования) | любая | средняя |
| Привязка к Kafka | да, часть Kafka | да | не обязательна |

## Попробуйте сами

<details>
<summary>1. Создайте коннектор <code>orders-source</code> заново с <code>tasks.max=3</code>: сколько будет задач и дублируются ли записи в теме?</summary>

Задача одна (`tasks: 1`): источник читает один файл, делить нечего, и `tasks.max` — лишь верхний предел. Записей в теме по-прежнему 4, без дублей: позиция чтения сохранена в `connect-offsets` под именем коннектора, а новая версия настройки применяется поверх старой (`PUT /connectors/<имя>/config` вернул `201`).

</details>

<details>
<summary>2. Что остаётся после <code>DELETE</code> коннектора: тема, файл, позиция?</summary>

Тема и файлы остаются. Данные удаляются только вручную. Сохранённая позиция при повторном создании коннектора с тем же именем подхватывается (см. ответ 1).

</details>

<details>
<summary>3. Что произойдёт, если создать коннектор с несуществующим классом?</summary>

Воркер вернёт `400` с сообщением «Failed to find any class that implements Connector…», коннектор не создаётся. Список доступных классов — `GET /connector-plugins`.

</details>

## Типичные ошибки новичков

- ❌ Писать код ради простой интеграции → ✅ сначала проверьте, есть ли готовый коннектор.
- ❌ Использовать `FileStream*` в рабочей системе → ✅ это учебные примеры; для файлов и баз берут специализированные коннекторы.
- ❌ Путать `topic` у источника и `topics` у приёмника → ✅ разные параметры.
- ❌ Не следить за состоянием → ✅ `GET /connectors/<имя>/status`: коннектор может быть создан, а задача упасть (`FAILED`).
- ❌ Один воркер и RF=1 у внутренних тем в рабочей системе → ✅ несколько воркеров и RF=3.
- ❌ Ждать, что удаление коннектора удалит тему → ✅ тема остаётся.

## Итоги

- Kafka Connect переносит данные между Kafka и внешними системами с помощью коннекторов, без кода интеграции.
- Источник пишет данные в Kafka (параметр `topic`), приёмник читает из Kafka (параметр `topics`).
- Коннектор делится на задачи; воркеры в режиме distributed делят задачи и хранят состояние в темах `connect-*`.
- Позиция сохраняется: после паузы, перезапуска и пересоздания коннектора записи не теряются и не читаются повторно.
- Управление идёт через REST API: создать, посмотреть состояние, приостановить, удалить.
- Файловые коннекторы — учебные; в производстве берут коннекторы под свою систему.

**Дальше:** перенос работает, но как узнать, что он (и вся система) здоров: нет ли отставания, упавших задач, перегруженных брокеров? Ответ — в [модуле 09 · Мониторинг и эксплуатация](../09-monitoring/overview.ru.md). Жизненный цикл коннектора, преобразования и проверка настроек — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — жизненный цикл, преобразования, проверка конфигурации
- Раньше: [07 · Репликация и доступность](../07-replication-and-availability/basics.ru.md), [06 · Схемы и сериализация](../06-schemas-and-serialization/basics.ru.md)
- Следующий модуль: [09 · Мониторинг и эксплуатация](../09-monitoring/overview.ru.md)

## Источники

- [Apache Kafka: Kafka Connect](https://kafka.apache.org/documentation/#connect)
- [Apache Kafka: Connect REST API](https://kafka.apache.org/documentation/#connect_rest)
- [Apache Kafka: Connect configs](https://kafka.apache.org/documentation/#connectconfigs)
