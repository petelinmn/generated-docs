---
title: "Schemas and serialization: basic level"
lang: en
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

# Schemas and serialization: basic level

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [02 · Producers](../02-producers/basics.en.md), [03 · Consumers and groups](../03-consumers-and-groups/basics.en.md) · **Time:** ~2 h

## What this module is about

In the previous modules an order record was a set of bytes assembled from JSON. While the writer and the reader are one program, that is not a problem. In the shop there are many of them: the orders service writes, the warehouse, billing and analytics read, and each develops on its own. One day a field has to be added to an order or an existing one renamed. The questions:

1. **Who watches the record format**, if Kafka itself stores only bytes?
2. **How to change the format without breaking readers** that have not been updated yet?
3. **How to make records more compact** than text JSON?

After this module you will be able to describe a record with an Avro schema, write and read it through a schema registry (Schema Registry) and explain why the registry rejects incompatible format changes.

## Why schemas

Kafka stores and transfers **bytes**: it does not care what lies in them. The agreement about the record format rests entirely on producers and consumers. If it is not written down anywhere, one renamed field breaks the readers. Let us show it without a broker:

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

The old record reads fine, while the new one, where the field is now called `customer_name`, brings the consumer down. The producer did not notice: Kafka accepted the record because for it these are just bytes.

A **schema** is a formal description of a record's structure: which fields, of which type, which are mandatory. A **schema registry** (Schema Registry) is a separate service that stores schemas and checks that a new schema version does not break readers of old data. The record then carries not the schema itself but its number.

```mermaid
flowchart LR
    P[Producer] -->|1. registers the schema| R[(Schema Registry)]
    R -->|2. schema number| P
    P -->|3. record: schema number + data| K[(Kafka)]
    K -->|4. record| C[Consumer]
    C -->|5. asks for the schema by number| R
    R -->|6. schema| C
```

## Preparation

You need Kafka, Schema Registry and client packages. Schema Registry is a **separate service of the company Confluent, not part of Apache Kafka**. It does not use the broker from the previous modules: it needs an address reachable from a neighbouring container. So it is more convenient to bring up both services with one `compose.yaml`:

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

The broker gets a second address `INSIDE` (`kafka:19092`) for neighbouring containers, and Schema Registry keeps schemas in a service topic of Kafka and connects to exactly that address. If the broker from module 01 is still running, stop it: `docker rm -f kafka`. Then:

```bash
docker compose up -d
curl http://localhost:18081/subjects
```

```text
[]
```

An empty list means the registry works and has no schemas yet. Install the packages:

```bash
pip install "confluent-kafka[avro,schemaregistry]==2.16.2" fastavro
```

> ⚠️ Verify: the licensing terms of the Schema Registry image are in the Confluent documentation; they were not looked into here.

The `kafka_utils.py` file from [module 02](../02-producers/basics.en.md#preparation) is needed for `fresh_topic`. The order schema and the registry address live in the shared file `schemas.py`:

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

An Avro schema is a JSON document: an `Order` record with three fields. The types (`long`, `string`, `double`) are given explicitly.

## JSON and Avro

JSON is readable by humans but heavy: field names are repeated in every record. **Apache Avro** is a binary format: the schema lies separately, and the record itself holds only the values.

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

The same record takes 50 bytes in JSON and 16 in Avro. Let us go through the sixteen bytes by the schema:

- `d2 0f` — the number 1001 (the `id` field, 2 bytes: integers are encoded with a variable length);
- `0a 61 6c 69 63 65` — the string length 5 and the characters `alice` themselves (the `customer` field, 6 bytes);
- `3d 0a d7 a3 70 fd 33 40` — the number 19.99 as 8 bytes (the `amount` field).

There are no field names in the record, so it is impossible to read without the schema: from these bytes you cannot tell what is where. That is why the registry exists: the schema must be available to the reader.

## The record format with a registry

The Avro serializer from `confluent-kafka` registers the schema in the registry (if it is not there) and writes the **schema identifier** at the beginning of the value.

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

- The first byte is the "magic" zero, the sign of the Confluent format. The next four bytes are the schema number in the registry (here 1). Then come 16 bytes of Avro data. 21 bytes in total: five service and sixteen useful.
- The schema is registered under a **subject** `orders-avro-value`. By default the subject name is built as `<topic>-value` (for a record key — `<topic>-key`). A subject holds the history of schema versions for one topic; for now there is one version.

## A round trip through Kafka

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

The same 21 bytes lie in Kafka, and the reader got a full object. The deserializer read the schema number from the beginning of the record, asked the registry for the schema (and remembered it) and parsed the data. The consumer does not need to know the producer's schema in advance: the registry address is enough. This is the answer to "how to read Avro without a schema".

## The registry protects against incompatible changes

Now back to the renamed field. Let us try to register two new schema versions under the same subject.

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

- **Version 2** adds the field `currency` with the default value `USD`. The registry accepted it (the schema got number 2, the subject has two versions). This is a safe change: data of the old version can be read with the new schema by substituting the default value.
- **Version 3** renames a field. The registry answers with error 409: the schema is incompatible with the previous one. It has a mandatory field `customer_name` that does not exist in old data, and `customer` is gone.
- The list of versions stayed `[1, 2]`: the incompatible schema did not get into the registry, which means no producer can write data in this format through a serializer with the registry.

This is how the registry moves the format check from the moment of an accident to the moment of development: the error appears for the one who tries to change the schema, not for a reader in production. By default the registry applies the compatibility mode `BACKWARD`: readers of the **new** schema must be able to read data written by the previous one. Other modes and the rules of safe schema evolution are covered in the [advanced theory](advanced.en.md).

## When to use

**Schemas with a registry are needed when:**

- records are read by several services that are updated independently;
- the format lives for years and changes: fields are added, types change;
- there are many records, and size matters (a compact binary format instead of text);
- the format must be checked before writing, not caught as errors at readers.

**JSON without a registry is enough when** the writer and the reader are one team and one release, there are few records, and the format can be read by eye (debugging, a prototype). Then the price of a registry (one more service, an availability dependency) is not justified.

**Comparison of formats:**

| Criterion | JSON without a schema | JSON Schema | Avro | Protobuf |
|---|---|---|---|---|
| Readable by humans | yes | yes | no (binary) | no (binary) |
| Record size | large (field names in each) | large | compact (16 bytes against 50 in the experiment) | compact |
| The schema is needed to read | no | no | yes | yes (message definitions) |
| Format check by the serializer | no | yes | yes | yes |
| Schema evolution | by hand | registry rules | registry rules | registry rules, field numbers |
| Typical pairing | prototypes, logs | events with a readable format | Kafka and data for analytics | gRPC and Kafka, see [gRPC and Protobuf](../../../grpc-and-protobuf/overview.en.md) |

The choice between Avro and Protobuf is more often decided by the ecosystem: Avro is customary around Kafka and analytics, Protobuf where [gRPC](../../../grpc-and-protobuf/overview.en.md) already exists.

The registry is an availability dependency. Clients cache schemas, so already known schemas are read even when the registry is unavailable. But the first write or read with a new schema goes to it: an unavailable registry can prevent new producers and consumers from starting.

## Try it yourself

<details>
<summary>1. What will registry.get_latest_version("orders-avro-value") return after evolve.py?</summary>

Version 2 with a schema that has the field `currency`. A failed attempt to register V3 does not create a version, so V2 stays the latest.

</details>

<details>
<summary>2. Write an order with the V1 schema serializer and read it with a deserializer. Will the result change after V2 is registered?</summary>

No. The record holds schema number 1, and the deserializer reads it by the schema under which it was written. Old data stays valid after new schema versions come out: this is the point of compatibility.

</details>

<details>
<summary>3. In evolve.py remove `"default": "USD"` from V2. What will the registry answer?</summary>

It will reject V2 as well: a new mandatory field without a default value is incompatible with data written by V1 (they do not have this field, and there is nothing to substitute).

</details>

<details>
<summary>4. How to look at the registry content without Python?</summary>

Through HTTP: `curl http://localhost:18081/subjects` — the list of subjects, `curl http://localhost:18081/subjects/orders-avro-value/versions` — their versions, `curl http://localhost:18081/schemas/ids/1` — a schema by number.

</details>

## Common beginner mistakes

- ❌ Thinking Kafka checks the record format → ✅ it stores bytes; the check is provided by the registry and the clients.
- ❌ Changing a JSON format "by agreement" without a schema → ✅ a schema and a compatibility check.
- ❌ Reading Avro without a schema or without the schema number in the record → ✅ write in the format with a registry.
- ❌ Adding a mandatory field without a default value → ✅ give the new field a `default`, otherwise the registry rejects the schema.
- ❌ Confusing Schema Registry with a part of Kafka → ✅ it is a separate service with its own operations.
- ❌ Forgetting that the registry is an availability dependency → ✅ clients cache schemas, but the first access goes to the registry.

## Summary

- Kafka stores bytes; the agreement about the record format has to be fixed by a schema.
- Avro is a compact binary format: field names lie in the schema, not in every record (16 bytes against 50 in JSON in the experiment).
- A record with a registry starts with a zero byte and a schema number, then comes the data; the reader takes the schema from the registry by number.
- Schemas are registered under a subject, usually `<topic>-value`, and form a history of versions.
- The registry rejects incompatible changes (`BACKWARD` by default): a renamed field does not pass, a new field with a default value does.
- The registry is a separate service and an availability dependency.

**Next:** the record format is under control, but all the experiments ran on one broker: if it fails, both availability and data are gone. [Module 07 · Replication and availability](../07-replication-and-availability/overview.en.md) shows how Kafka keeps copies of partitions on several brokers and what happens on a failure. Compatibility modes and schema evolution rules are covered in the [advanced theory](advanced.en.md) of this module.

## Related materials

- Next: [advanced theory](advanced.en.md) — compatibility and schema evolution
- Earlier: [05 · Delivery semantics](../05-delivery-semantics/basics.en.md)
- Next module: [07 · Replication and availability](../07-replication-and-availability/overview.en.md)
- Analog in another track: [gRPC and Protocol Buffers](../../../grpc-and-protobuf/overview.en.md)

## Sources

- [Apache Avro: specification](https://avro.apache.org/docs/current/specification/)
- [Confluent Schema Registry: documentation](https://docs.confluent.io/platform/current/schema-registry/index.html)
- [Confluent: wire format](https://docs.confluent.io/platform/current/schema-registry/fundamentals/serdes-develop/index.html#wire-format)
- [Confluent: schema evolution and compatibility](https://docs.confluent.io/platform/current/schema-registry/fundamentals/schema-evolution.html)
