---
title: "Practicum: Kafka Connect"
lang: en
track: kafka
kind: module
doc: practice
slug: 08-kafka-connect
part: 2
tags: [kafka-connect, connector, source-connector, sink-connector, rest-api, distributed-mode]
versions: "Apache Kafka 4.3.1 (Kafka Connect, distributed mode); Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-28
---

# Practicum: Kafka Connect

🌐 [Русский](practice.ru.md) · **English**

The built-in file connectors: moving lines from a file to a topic and from a topic to a file, the REST API, pausing and deleting. Connect runs in the same container as the broker. The theory is in the [basics](basics.en.md), [advanced](advanced.en.md) and [expert](expert.en.md) parts, the tasks are in [exercises](exercises.en.md).

> Run the blocks from top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments, do not type them. Output is trimmed; identifiers, times and addresses will differ on another machine.

## Part 0. Preparation

Docker is required. The broker runs in its own container `kafka-practice` with no published ports, and all commands use the tools inside it, so neither Kafka nor any library has to be installed.

```bash
export MSYS_NO_PATHCONV=1      # Git Bash on Windows: do not rewrite paths inside containers
docker run -d --name kafka-practice apache/kafka:4.3.1 > /dev/null
k() { docker exec -i kafka-practice /opt/kafka/bin/"$@"; }      # run a Kafka tool inside the container
B='--bootstrap-server localhost:9092'
until k kafka-topics.sh $B --list > /dev/null 2>&1; do sleep 2; done; echo "broker is ready" 
```

```text
broker is ready
```

## Part 1. Starting a worker

```bash
docker exec -i kafka-practice sh -c 'mkdir -p /tmp/plugins && cp /opt/kafka/libs/connect-file-*.jar /tmp/plugins/ && cat > /tmp/worker.properties' <<'EOF'
bootstrap.servers=localhost:9092
group.id=connect-practice
key.converter=org.apache.kafka.connect.storage.StringConverter
value.converter=org.apache.kafka.connect.storage.StringConverter
offset.storage.topic=connect-offsets
config.storage.topic=connect-configs
status.storage.topic=connect-status
offset.storage.replication.factor=1
config.storage.replication.factor=1
status.storage.replication.factor=1
plugin.path=/tmp/plugins
listeners=http://localhost:8083
EOF
docker exec -d kafka-practice /opt/kafka/bin/connect-distributed.sh /tmp/worker.properties
api() { docker exec -i kafka-practice wget -qO- "$@"; echo; }
until docker exec kafka-practice wget -qO- http://127.0.0.1:8083/connectors > /dev/null 2>&1; do sleep 3; done
api http://127.0.0.1:8083/connector-plugins
```

```text
[{"class":"org.apache.kafka.connect.file.FileStreamSinkConnector","type":"sink","version":"4.3.1"},{"class":"org.apache.kafka.connect.file.FileStreamSourceCo...
```

## Part 2. From a file to a topic

```bash
docker exec kafka-practice sh -c 'printf "order-1 alice 30\norder-2 boris 12\n" > /tmp/orders.txt'
api --header 'Content-Type: application/json' --post-data '{"name":"orders-source","config":{"connector.class":"org.apache.kafka.connect.file.FileStreamSourceConnector","file":"/tmp/orders.txt","topic":"orders"}}' http://127.0.0.1:8083/connectors
sleep 8; api http://127.0.0.1:8083/connectors/orders-source/status
docker exec kafka-practice sh -c 'echo "order-3 erin 7" >> /tmp/orders.txt'; sleep 5
k kafka-console-consumer.sh $B --topic orders --from-beginning --max-messages 3 --timeout-ms 15000
```

```text
{"name":"orders-source","config":{"connector.class":"org.apache.kafka.connect.file.FileStreamSourceConnector","file":"/tmp/orders.txt","topic":"orders","name...
{"name":"orders-source","connector":{"state":"RUNNING","worker_id":"localhost:8083","version":"4.3.1"},"tasks":[{"id":0,"state":"RUNNING","worker_id":"localh...
The consumer rebalance protocol (KIP-848) is production-ready! Set group.protocol=consumer to try it out. See https://kafka.apache.org/documentation/#consume...
order-1 alice 30
order-2 boris 12
order-3 erin 7
Processed a total of 3 messages
```

## Part 3. From a topic to a file

```bash
api --header 'Content-Type: application/json' --post-data '{"name":"orders-sink","config":{"connector.class":"org.apache.kafka.connect.file.FileStreamSinkConnector","file":"/tmp/copy.txt","topics":"orders"}}' http://127.0.0.1:8083/connectors
sleep 10; docker exec kafka-practice cat /tmp/copy.txt
api http://127.0.0.1:8083/connectors
```

```text
{"name":"orders-sink","config":{"connector.class":"org.apache.kafka.connect.file.FileStreamSinkConnector","file":"/tmp/copy.txt","topics":"orders","name":"or...
order-1 alice 30
order-2 boris 12
order-3 erin 7
["orders-sink","orders-source"]
```

## Part 4. Pause, resume, delete

The `wget` in the image cannot do `PUT` or `DELETE`, so the request is sent with `nc`; the HTTP status line is printed.

```bash
rest() { docker exec kafka-practice sh -c "printf '$1 $2 HTTP/1.1\r\nHost: localhost\r\nConnection: close\r\n\r\n' | nc 127.0.0.1 8083 | head -1" | tr -d '\r'; }
rest PUT /connectors/orders-sink/pause; sleep 5
api http://127.0.0.1:8083/connectors/orders-sink/status
docker exec kafka-practice sh -c 'echo "order-4 olga 5" >> /tmp/orders.txt'; sleep 5
docker exec kafka-practice sh -c 'wc -l < /tmp/copy.txt'          # paused: still 3
rest PUT /connectors/orders-sink/resume; sleep 8
docker exec kafka-practice sh -c 'wc -l < /tmp/copy.txt'
rest DELETE /connectors/orders-sink
api http://127.0.0.1:8083/connectors
```

```text
HTTP/1.1 202 Accepted
{"name":"orders-sink","connector":{"state":"PAUSED","worker_id":"localhost:8083","version":"4.3.1"},"tasks":[{"id":0,"state":"PAUSED","worker_id":"localhost:...
3
HTTP/1.1 202 Accepted
4
HTTP/1.1 204 No Content
["orders-source"]
```

**Check:** while the sink is paused the file does not grow; after resuming the backlog is written.

## Cleaning up

```bash
docker rm -f -v kafka-practice
```

```text
kafka-practice
```

## Related materials

- [Module overview](overview.en.md)
- [Basics](basics.en.md)
- [Exercises](exercises.en.md)
