---
title: "Схемы и сериализация: базовый уровень"
lang: ru
track: kafka
kind: module
doc: basics
slug: 06-schemas-and-serialization
part: 2
tags: [kafka, schema-registry, avro, serialization, schema-evolution, compatibility]
versions: "Apache Kafka 4.3.1; Confluent Schema Registry 8.4.1; Python confluent-kafka 2.16.2, fastavro 1.14.0"
status: draft
updated: 2026-12-28
---

# Схемы и сериализация: базовый уровень

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Пререквизиты:** [02 · Производители](../02-producers/basics.ru.md), [03 · Потребители и группы](../03-consumers-and-groups/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В прошлых модулях запись заказа была набором байтов, собранным из JSON. Пока писатель и читатель — одна программа, это не проблема. В магазине их много: сервис заказов пишет, склад, биллинг и аналитика читают, и каждый развивается сам. Однажды в заказ нужно добавить поле или переименовать существующее. Вопросы:

1. **Кто следит за форматом записи**, если сама Kafka хранит только байты?
2. **Как изменить формат, не сломав читателей**, которые ещё не обновились?
3. **Как сделать записи компактнее**, чем текстовый JSON?

После модуля вы сможете описать запись схемой Avro, записать и прочитать её через реестр схем (Schema Registry) и объяснить, почему реестр отвергает несовместимые изменения формата.

## Зачем схемы

Kafka хранит и передаёт **байты**: ей всё равно, что в них лежит. Договор о формате записи целиком на производителях и потребителях. Если он нигде не записан, одно переименованное поле ломает читателей. Покажем это без брокера:

`json_break.py`:

```python
import json

old_record = json.dumps({"id": 1001, "customer": "alice", "amount": 19.99}).encode()
new_record = json.dumps({"id": 1002, "customer_name": "boris", "amount": 5.0}).encode()  # field renamed

for raw in (old_record, new_record):
    order = json.loads(raw)
    try:
        print("customer:", order["customer"])
    except KeyError as e:
        print("consumer crashed: no field", e)
```

```text
customer: alice
consumer crashed: no field 'customer'
```

Старая запись читается, а новая, где поле стало называться `customer_name`, роняет потребителя. Производитель этого не заметил: Kafka приняла запись, потому что для неё это просто байты.

**Схема** (schema) — формальное описание структуры записи: какие поля, какого типа, какие обязательны. **Реестр схем** (Schema Registry) — отдельный сервис, который хранит схемы и проверяет, что новая версия схемы не ломает читателей старых данных. Запись при этом несёт не саму схему, а её номер.

```mermaid
flowchart LR
    P[Производитель] -->|1. регистрирует схему| R[(Schema Registry)]
    R -->|2. номер схемы| P
    P -->|3. запись: номер схемы + данные| K[(Kafka)]
    K -->|4. запись| C[Потребитель]
    C -->|5. запрашивает схему по номеру| R
    R -->|6. схема| C
```

## Подготовка

Нужны Kafka, Schema Registry и клиентские пакеты. Schema Registry — **отдельный сервис компании Confluent, а не часть Apache Kafka**. Брокера из прошлых модулей он не использует: ему нужен адрес, доступный из соседнего контейнера. Поэтому удобнее поднять оба сервиса одним `compose.yaml`:

```yaml
services:
  kafka:
    image: apache/kafka:4.3.1
    container_name: kafka
    ports: ["9092:9092"]
    environment:
      KAFKA_NODE_ID: 1
      KAFKA_PROCESS_ROLES: broker,controller
      KAFKA_LISTENERS: PLAINTEXT://:9092,INSIDE://:19092,CONTROLLER://:9093
      KAFKA_ADVERTISED_LISTENERS: PLAINTEXT://localhost:9092,INSIDE://kafka:19092
      KAFKA_LISTENER_SECURITY_PROTOCOL_MAP: CONTROLLER:PLAINTEXT,PLAINTEXT:PLAINTEXT,INSIDE:PLAINTEXT
      KAFKA_CONTROLLER_LISTENER_NAMES: CONTROLLER
      KAFKA_CONTROLLER_QUORUM_VOTERS: 1@localhost:9093
      KAFKA_OFFSETS_TOPIC_REPLICATION_FACTOR: 1
      KAFKA_TRANSACTION_STATE_LOG_REPLICATION_FACTOR: 1
      KAFKA_TRANSACTION_STATE_LOG_MIN_ISR: 1
      KAFKA_GROUP_INITIAL_REBALANCE_DELAY_MS: 0

  schema-registry:
    image: confluentinc/cp-schema-registry:8.4.1
    container_name: schema-registry
    depends_on: [kafka]
    ports: ["18081:8081"]
    environment:
      SCHEMA_REGISTRY_HOST_NAME: schema-registry
      SCHEMA_REGISTRY_KAFKASTORE_BOOTSTRAP_SERVERS: kafka:19092
      SCHEMA_REGISTRY_KAFKASTORE_TOPIC_REPLICATION_FACTOR: 1
```

Брокер получает второй адрес `INSIDE` (`kafka:19092`) для соседних контейнеров, а Schema Registry хранит схемы в служебной теме Kafka и подключается именно к нему. Если брокер из модуля 01 ещё запущен, остановите его: `docker rm -f kafka`. Затем:

```bash
docker compose up -d
curl http://localhost:18081/subjects
```

```text
[]
```

Пустой список означает, что реестр работает и схем в нём пока нет. Установите пакеты:

```bash
pip install "confluent-kafka[avro,schemaregistry]==2.16.2" fastavro
```

> ⚠️ Проверить: условия лицензирования образа Schema Registry — в документации Confluent; здесь они не выяснялись.

Файл `kafka_utils.py` из [модуля 02](../02-producers/basics.ru.md#подготовка) нужен для `fresh_topic`. Схема заказа и адрес реестра лежат в общем файле `schemas.py`:

```python
import json

# Order schema, version 1: Avro schemas are JSON documents
ORDER_V1 = json.dumps({
    "type": "record",
    "name": "Order",
    "fields": [
        {"name": "id", "type": "long"},
        {"name": "customer", "type": "string"},
        {"name": "amount", "type": "double"},
    ],
})
SCHEMA_REGISTRY_URL = "http://localhost:18081"
```

Схема Avro — JSON-документ: запись `Order` с тремя полями. Типы (`long`, `string`, `double`) заданы явно.

## JSON и Avro

JSON читается человеком, но тяжёл: имена полей повторяются в каждой записи. **Apache Avro** — бинарный формат: схема лежит отдельно, а в самой записи только значения.

`sizes.py`:

```python
import io
import json

import fastavro

from schemas import ORDER_V1

order = {"id": 1001, "customer": "alice", "amount": 19.99}

as_json = json.dumps(order).encode()

buffer = io.BytesIO()
fastavro.schemaless_writer(buffer, fastavro.parse_schema(json.loads(ORDER_V1)), order)
as_avro = buffer.getvalue()

print("JSON bytes:", len(as_json))
print("Avro bytes (no schema):", len(as_avro))
print("Avro bytes in hex:", as_avro.hex(" "))
```

```text
JSON bytes: 50
Avro bytes (no schema): 16
Avro bytes in hex: d2 0f 0a 61 6c 69 63 65 3d 0a d7 a3 70 fd 33 40
```

Одна и та же запись занимает 50 байт в JSON и 16 в Avro. Разберём шестнадцать байт по схеме:

- `d2 0f` — число 1001 (поле `id`, 2 байта: целые числа кодируются переменной длиной);
- `0a 61 6c 69 63 65` — длина строки 5 и сами символы `alice` (поле `customer`, 6 байт);
- `3d 0a d7 a3 70 fd 33 40` — число 19.99 в виде 8 байт (поле `amount`).

Имён полей в записи нет, поэтому её невозможно прочитать без схемы: по этим байтам не понять, где что. Отсюда и реестр: схема должна быть доступна читателю.

## Формат записи с реестром

Сериализатор Avro из `confluent-kafka` регистрирует схему в реестре (если её там нет) и пишет в начало значения **идентификатор схемы**.

`wire.py`:

```python
import struct

from confluent_kafka.schema_registry import SchemaRegistryClient
from confluent_kafka.schema_registry.avro import AvroSerializer
from confluent_kafka.serialization import MessageField, SerializationContext

from schemas import ORDER_V1, SCHEMA_REGISTRY_URL

registry = SchemaRegistryClient({"url": SCHEMA_REGISTRY_URL})
serializer = AvroSerializer(registry, ORDER_V1)

order = {"id": 1001, "customer": "alice", "amount": 19.99}
payload = serializer(order, SerializationContext("orders-avro", MessageField.VALUE))

magic, schema_id = struct.unpack(">bI", payload[:5])
print(f"magic byte = {magic} | schema id = {schema_id} | total bytes = {len(payload)}")
print("subjects:", registry.get_subjects())
print("versions of orders-avro-value:", registry.get_versions("orders-avro-value"))
```

```text
magic byte = 0 | schema id = 1 | total bytes = 21
subjects: ['orders-avro-value']
versions of orders-avro-value: [1]
```

- Первый байт — «магический» нуль, признак формата Confluent. Следующие четыре байта — номер схемы в реестре (здесь 1). Дальше идут 16 байт данных Avro. Всего 21 байт: пять служебных и шестнадцать полезных.
- Схема зарегистрирована под **субъектом** (subject) `orders-avro-value`. По умолчанию имя субъекта строится как `<тема>-value` (для ключа записи — `<тема>-key`). Субъект хранит историю версий схемы для одной темы; пока версия одна.

## Круговой путь через Kafka

`roundtrip.py`:

```python
from confluent_kafka import Consumer, Producer, TopicPartition
from confluent_kafka.schema_registry import SchemaRegistryClient
from confluent_kafka.schema_registry.avro import AvroDeserializer, AvroSerializer
from confluent_kafka.serialization import MessageField, SerializationContext

from kafka_utils import BOOTSTRAP, fresh_topic
from schemas import ORDER_V1, SCHEMA_REGISTRY_URL

TOPIC = "orders-avro"
fresh_topic(TOPIC, partitions=1)

registry = SchemaRegistryClient({"url": SCHEMA_REGISTRY_URL})
serializer = AvroSerializer(registry, ORDER_V1)

producer = Producer({"bootstrap.servers": BOOTSTRAP})
order = {"id": 1001, "customer": "alice", "amount": 19.99}
producer.produce(TOPIC, value=serializer(order, SerializationContext(TOPIC, MessageField.VALUE)))
producer.flush()

# The consumer knows nothing about the schema in advance: the id inside the record is enough
deserializer = AvroDeserializer(registry)
consumer = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": "avro-reader"})
consumer.assign([TopicPartition(TOPIC, 0, 0)])
msg = consumer.poll(10.0)
print("raw bytes in Kafka:", len(msg.value()))
print("decoded:", deserializer(msg.value(), SerializationContext(TOPIC, MessageField.VALUE)))
consumer.close()
```

```text
raw bytes in Kafka: 21
decoded: {'id': 1001, 'customer': 'alice', 'amount': 19.99}
```

В Kafka лежат те же 21 байт, а читатель получил полноценный объект. Десериализатор прочитал номер схемы из начала записи, запросил схему у реестра (и запомнил её) и разобрал данные. Потребителю не нужно заранее знать схему производителя: достаточно адреса реестра. Это и есть ответ на вопрос «как читать Avro без схемы».

## Реестр защищает от несовместимых изменений

Теперь вернёмся к переименованному полю. Попробуем зарегистрировать две новые версии схемы под тем же субъектом.

`evolve.py`:

```python
import json

from confluent_kafka.schema_registry import Schema, SchemaRegistryClient
from confluent_kafka.schema_registry.error import SchemaRegistryError

from schemas import ORDER_V1, SCHEMA_REGISTRY_URL

registry = SchemaRegistryClient({"url": SCHEMA_REGISTRY_URL})
SUBJECT = "orders-avro-value"

v1 = json.loads(ORDER_V1)

# V2: a new field WITH a default value: old data can still be read
v2 = {**v1, "fields": v1["fields"] + [{"name": "currency", "type": "string", "default": "USD"}]}

# V3: the field `customer` is renamed: readers of the old data would break
v3 = {**v1, "fields": [{**f, "name": "customer_name"} if f["name"] == "customer" else f for f in v1["fields"]]}

schema_id = registry.register_schema(SUBJECT, Schema(json.dumps(v2), "AVRO"))
print("v2 registered, schema id:", schema_id)

try:
    registry.register_schema(SUBJECT, Schema(json.dumps(v3), "AVRO"))
except SchemaRegistryError as e:
    print("v3 rejected:", e.http_status_code, e.error_code)
    print(e.error_message[:90])

print("versions:", registry.get_versions(SUBJECT))
```

```text
v2 registered, schema id: 2
v3 rejected: 409 40901
Schema being registered is incompatible with an earlier schema for subject "orders-avro-va
versions: [1, 2]
```

- **Версия 2** добавляет поле `currency` со значением по умолчанию `USD`. Реестр её принял (схема получила номер 2, у субъекта две версии). Это безопасное изменение: данные старой версии можно прочитать новой схемой, подставив значение по умолчанию.
- **Версия 3** переименовывает поле. Реестр отвечает ошибкой 409: схема несовместима с предыдущей. В ней появилось обязательное поле `customer_name`, которого нет в старых данных, а `customer` пропало.
- В списке версий осталось `[1, 2]`: несовместимая схема не попала в реестр, а значит, ни один производитель не сможет записать данные в этом формате через сериализатор с реестром.

Так реестр переносит проверку формата из момента аварии в момент разработки: ошибка появляется у того, кто пытается изменить схему, а не у читателя в производстве. По умолчанию реестр применяет режим совместимости `BACKWARD`: читатели **новой** схемы должны читать данные, записанные по предыдущей. Другие режимы и правила безопасной эволюции схем разобраны в [продвинутой теории](advanced.ru.md).

## Когда использовать

**Схемы с реестром нужны, когда:**

- записи читают несколько сервисов, которые обновляются независимо;
- формат живёт годами и меняется: добавляются поля, меняются типы;
- записей много, и размер имеет значение (компактный бинарный формат вместо текста);
- нужно проверять формат до записи, а не ловить ошибки у читателей.

**Можно обойтись JSON без реестра, когда** писатель и читатель — одна команда и один релиз, записей немного, а формат можно читать глазами (отладка, прототип). Тогда цена реестра (ещё один сервис, зависимость доступности) не оправдана.

**Сравнение форматов:**

| Критерий | JSON без схемы | JSON Schema | Avro | Protobuf |
|---|---|---|---|---|
| Читается человеком | да | да | нет (бинарный) | нет (бинарный) |
| Размер записи | большой (имена полей в каждой) | большой | компактный (в опыте 16 байт против 50) | компактный |
| Схема нужна для чтения | нет | нет | да | да (описание сообщений) |
| Проверка формата сериализатором | нет | да | да | да |
| Эволюция схемы | вручную | правила реестра | правила реестра | правила реестра, номера полей |
| Типичная связка | прототипы, логи | события с читаемым форматом | Kafka и данные для аналитики | gRPC и Kafka, см. [gRPC и Protobuf](../../../grpc-and-protobuf/overview.ru.md) |

Выбор между Avro и Protobuf чаще определяется экосистемой: Avro привычен вокруг Kafka и аналитики, Protobuf — там, где уже есть [gRPC](../../../grpc-and-protobuf/overview.ru.md).

Реестр — зависимость по доступности. Клиенты кэшируют схемы, поэтому уже известные схемы читаются и при недоступном реестре. Но первая запись или чтение с новой схемой обращаются к нему: недоступный реестр может помешать запуску новых производителей и потребителей.

## Попробуйте сами

<details>
<summary>1. Что вернёт registry.get_latest_version("orders-avro-value") после evolve.py?</summary>

Версию 2 со схемой, где есть поле `currency`. Неудачная попытка зарегистрировать V3 версию не создаёт, поэтому последней остаётся V2.

</details>

<details>
<summary>2. Запишите заказ сериализатором со схемой V1 и прочитайте десериализатором. Изменится ли результат после регистрации V2?</summary>

Нет. В записи лежит номер схемы 1, и десериализатор читает её по той схеме, под которой она записана. Старые данные остаются валидными после выхода новых версий схемы: в этом смысл совместимости.

</details>

<details>
<summary>3. В evolve.py уберите `"default": "USD"` из V2. Что ответит реестр?</summary>

Он отвергнет и V2: новое обязательное поле без значения по умолчанию несовместимо с данными, записанными по V1 (в них этого поля нет, и подставить нечего).

</details>

<details>
<summary>4. Как посмотреть содержимое реестра без Python?</summary>

Через HTTP: `curl http://localhost:18081/subjects` — список субъектов, `curl http://localhost:18081/subjects/orders-avro-value/versions` — их версии, `curl http://localhost:18081/schemas/ids/1` — схема по номеру.

</details>

## Типичные ошибки новичков

- ❌ Считать, что Kafka проверяет формат записи → ✅ она хранит байты; проверку обеспечивают реестр и клиенты.
- ❌ Менять формат JSON «по договорённости» без схемы → ✅ схема и проверка совместимости.
- ❌ Читать Avro без схемы или без номера схемы в записи → ✅ записывать в формате с реестром.
- ❌ Добавлять обязательное поле без значения по умолчанию → ✅ у нового поля задавать `default`, иначе реестр отвергнет схему.
- ❌ Путать Schema Registry с частью Kafka → ✅ это отдельный сервис со своей эксплуатацией.
- ❌ Забывать, что реестр — зависимость доступности → ✅ клиенты кэшируют схемы, но первое обращение идёт к реестру.

## Итоги

- Kafka хранит байты; договор о формате записи нужно зафиксировать схемой.
- Avro — компактный бинарный формат: имена полей лежат в схеме, а не в каждой записи (в опыте 16 байт против 50 в JSON).
- Запись с реестром начинается с нулевого байта и номера схемы, затем идут данные; читатель берёт схему из реестра по номеру.
- Схемы регистрируются под субъектом, обычно `<тема>-value`, и образуют историю версий.
- Реестр отвергает несовместимые изменения (по умолчанию `BACKWARD`): переименование поля не пройдёт, новое поле со значением по умолчанию пройдёт.
- Реестр — отдельный сервис и зависимость по доступности.

**Дальше:** формат записей под контролем, но все опыты шли на одном брокере: если он откажет, пропадёт и доступность, и данные. [Модуль 07 · Репликация и доступность](../07-replication-and-availability/overview.ru.md) показывает, как Kafka хранит копии партиций на нескольких брокерах и что происходит при отказе. Режимы совместимости и правила эволюции схем разобраны в [продвинутой теории](advanced.ru.md) этого модуля.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — совместимость и эволюция схем
- Раньше: [05 · Семантика доставки](../05-delivery-semantics/basics.ru.md)
- Следующий модуль: [07 · Репликация и доступность](../07-replication-and-availability/overview.ru.md)
- Аналог в другом треке: [gRPC и Protocol Buffers](../../../grpc-and-protobuf/overview.ru.md)

## Источники

- [Apache Avro: specification](https://avro.apache.org/docs/current/specification/)
- [Confluent Schema Registry: documentation](https://docs.confluent.io/platform/current/schema-registry/index.html)
- [Confluent: wire format](https://docs.confluent.io/platform/current/schema-registry/fundamentals/serdes-develop/index.html#wire-format)
- [Confluent: schema evolution and compatibility](https://docs.confluent.io/platform/current/schema-registry/fundamentals/schema-evolution.html)
