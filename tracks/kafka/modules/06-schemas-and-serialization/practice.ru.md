---
title: "Практикум: схемы и сериализация"
lang: ru
track: kafka
kind: module
doc: practice
slug: 06-schemas-and-serialization
part: 2
tags: [kafka, schema-registry, avro, serialization, schema-evolution, compatibility]
versions: "Apache Kafka 4.3.1; Confluent Schema Registry 8.4.1; Python confluent-kafka 2.16.2, fastavro 1.14.0"
status: draft
updated: 2026-12-28
---

# Практикум: схемы и сериализация

🌐 **Русский** · [English](practice.en.md)

Schema Registry, регистрация Avro-схем, совместимость версий и сообщения со схемой в консольных утилитах. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка: брокер и Schema Registry

```bash
export MSYS_NO_PATHCONV=1
docker network create kafka-practice-net > /dev/null
docker run -d --name kafka-practice --network kafka-practice-net -e KAFKA_NODE_ID=1 -e KAFKA_PROCESS_ROLES=broker,controller -e KAFKA_LISTENERS=PLAINTEXT://:9092,CONTROLLER://:9093 -e KAFKA_ADVERTISED_LISTENERS=PLAINTEXT://kafka-practice:9092 -e KAFKA_LISTENER_SECURITY_PROTOCOL_MAP=CONTROLLER:PLAINTEXT,PLAINTEXT:PLAINTEXT -e KAFKA_CONTROLLER_LISTENER_NAMES=CONTROLLER -e KAFKA_CONTROLLER_QUORUM_VOTERS=1@localhost:9093 -e KAFKA_OFFSETS_TOPIC_REPLICATION_FACTOR=1 apache/kafka:4.3.1 > /dev/null
docker run -d --name kafka-practice-sr --network kafka-practice-net -p 127.0.0.1:18081:8081 -e SCHEMA_REGISTRY_HOST_NAME=kafka-practice-sr -e SCHEMA_REGISTRY_KAFKASTORE_BOOTSTRAP_SERVERS=kafka-practice:9092 -e SCHEMA_REGISTRY_KAFKASTORE_TOPIC_REPLICATION_FACTOR=1 confluentinc/cp-schema-registry:8.4.1 > /dev/null          # the REST API is published on 127.0.0.1:18081
sr() { curl -s "$@"; echo; }
until curl -sf http://localhost:18081/subjects > /dev/null; do sleep 3; done; sr http://localhost:18081/subjects
```

```text
[]
```

## Часть 1. Регистрация схемы

```bash
V1='{"schema": "{\"type\":\"record\",\"name\":\"Order\",\"fields\":[{\"name\":\"id\",\"type\":\"int\"},{\"name\":\"customer\",\"type\":\"string\"}]}"}'
sr -X POST -H 'Content-Type: application/vnd.schemaregistry.v1+json' -d "$V1" http://localhost:18081/subjects/orders-value/versions
sr http://localhost:18081/subjects
sr http://localhost:18081/config
```

```text
{"id":1,"version":1,"guid":"bf101f7e-316c-b8e8-aba2-3dd2f0e8540b","schemaType":"AVRO","schema":"{\"type\":\"record\",\"name\":\"Order\",\"fields\":[{\"name\"...
["orders-value"]
{"compatibilityLevel":"BACKWARD"}
```

## Часть 2. Совместимые и несовместимые изменения

```bash
V2='{"schema": "{\"type\":\"record\",\"name\":\"Order\",\"fields\":[{\"name\":\"id\",\"type\":\"int\"},{\"name\":\"customer\",\"type\":\"string\"},{\"name\":\"note\",\"type\":\"string\",\"default\":\"\"}]}"}'
sr -X POST -H 'Content-Type: application/vnd.schemaregistry.v1+json' -d "$V2" http://localhost:18081/subjects/orders-value/versions
V3='{"schema": "{\"type\":\"record\",\"name\":\"Order\",\"fields\":[{\"name\":\"id\",\"type\":\"int\"},{\"name\":\"amount\",\"type\":\"double\"}]}"}'
sr -X POST -H 'Content-Type: application/vnd.schemaregistry.v1+json' -d "$V3" http://localhost:18081/subjects/orders-value/versions
sr http://localhost:18081/subjects/orders-value/versions
```

```text
{"id":2,"version":2,"guid":"ee981d70-87ef-7f97-e696-a0643f092f0f","schemaType":"AVRO","schema":"{\"type\":\"record\",\"name\":\"Order\",\"fields\":[{\"name\"...
{"error_code":40901,"message":"Schema being registered is incompatible with an earlier schema for subject \"orders-value\", details: [{errorType:\"READER_FIE...
[1,2]
```

**Проверка:** версия 2 (поле с `default`) принята, версия 3 отклонена с кодом 409.

## Часть 3. Сообщения со схемой

```bash
S='value.schema={"type":"record","name":"Order","fields":[{"name":"id","type":"int"},{"name":"customer","type":"string"}]}'
echo '{"id":1001,"customer":"alice"}' | docker exec -i kafka-practice-sr kafka-avro-console-producer --bootstrap-server kafka-practice:9092 --topic orders --property schema.registry.url=http://localhost:8081 --property "$S" > /dev/null 2>&1; echo "exit=$?"
docker exec kafka-practice-sr kafka-avro-console-consumer --bootstrap-server kafka-practice:9092 --topic orders --from-beginning --max-messages 1 --timeout-ms 15000 --property schema.registry.url=http://localhost:8081 2>/dev/null | grep '^{'
docker exec kafka-practice /opt/kafka/bin/kafka-console-consumer.sh --bootstrap-server kafka-practice:9092 --topic orders --from-beginning --max-messages 1 --timeout-ms 15000 2>/dev/null | od -An -tx1
```

```text
exit=0
{"id":1001,"customer":"alice"}
 00 00 00 00 01 d2 0f 0a 61 6c 69 63 65 0a
```

**Проверка:** перед данными Avro стоят нулевой байт и четыре байта с номером схемы.

## Убрать за собой

```bash
docker rm -f -v kafka-practice-sr kafka-practice
docker network rm kafka-practice-net
```

```text
kafka-practice-sr
kafka-practice
kafka-practice-net
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
