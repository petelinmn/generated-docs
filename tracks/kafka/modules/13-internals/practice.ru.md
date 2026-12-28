---
title: "Практикум: как устроена Kafka"
lang: ru
track: kafka
kind: module
doc: practice
slug: 13-internals
part: 3
tags: [kafka, log-segment, kraft, page-cache, log-compaction]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-28
---

# Практикум: как устроена Kafka

🌐 **Русский** · [English](practice.en.md)

Сегменты и индексы на диске, поиск по смещению, служебный топик смещений и лог метаданных KRaft. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен Docker. Брокер запускается в своём контейнере `kafka-practice` без открытых портов, а все команды выполняются утилитами внутри него, поэтому устанавливать Kafka или библиотеки не нужно.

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

## Часть 1. Сегменты

```bash
k kafka-topics.sh $B --create --topic events --partitions 1 --config segment.bytes=1048576
k kafka-producer-perf-test.sh --topic events --num-records 4000 --record-size 500 --throughput -1 --command-property bootstrap.servers=localhost:9092 batch.size=5200 linger.ms=5 | tail -1 | cut -d, -f1
docker exec kafka-practice sh -c 'ls -l /tmp/kraft-combined-logs/events-0 | tail -n +2 | awk "{print \$5, \$NF}"'
k kafka-log-dirs.sh $B --describe --topic-list events | tail -1 | grep -oE '"size":[0-9]+'
```

```text
Created topic events.
4000 records sent
1616 00000000000000000000.index
1045653 00000000000000000000.log
456 00000000000000000000.timeindex
10485760 00000000000000002030.index
1014747 00000000000000002030.log
56 00000000000000002030.snapshot
10485756 00000000000000002030.timeindex
8 leader-epoch-checkpoint
43 partition.metadata
"size":2060400
```

## Часть 2. Содержимое сегмента и индексы

```bash
F=/tmp/kraft-combined-logs/events-0/00000000000000000000
k kafka-dump-log.sh --files $F.log | sed -n "1,4p" | cut -c1-150
k kafka-dump-log.sh --files $F.index | sed -n "1,5p"
k kafka-dump-log.sh --files $F.timeindex | sed -n "1,4p"
```

```text
Dumping /tmp/kraft-combined-logs/events-0/00000000000000000000.log
Log starting offset: 0
baseOffset: 0 lastOffset: 9 count: 10 baseSequence: 0 lastSequence: 9 producerId: 0 producerEpoch: 0 partitionLeaderEpoch: 0 isTransactional: false is
baseOffset: 10 lastOffset: 19 count: 10 baseSequence: 10 lastSequence: 19 producerId: 0 producerEpoch: 0 partitionLeaderEpoch: 0 isTransactional: fals
Dumping /tmp/kraft-combined-logs/events-0/00000000000000000000.index
offset: 19 position: 5151
offset: 29 position: 10302
offset: 39 position: 15453
...
timestamp: 1798483745403 offset: 19
timestamp: 1798483745405 offset: 29
timestamp: 1798483745406 offset: 39
```

## Часть 3. Чтение с середины

```bash
k kafka-console-consumer.sh $B --topic events --partition 0 --offset 3000 --max-messages 1 --timeout-ms 15000 2>/dev/null | wc -c
k kafka-get-offsets.sh $B --topic events --time earliest; k kafka-get-offsets.sh $B --topic events --time latest
```

```text
501
events:0:0
events:0:4000
```

## Часть 4. Служебный топик смещений

```bash
k kafka-console-consumer.sh $B --topic events --group readers --from-beginning --max-messages 10 --timeout-ms 15000 > /dev/null 2>&1
k kafka-topics.sh $B --describe --topic __consumer_offsets | sed -n "1,1p" | cut -c1-120
k kafka-console-consumer.sh $B --topic __consumer_offsets --from-beginning --timeout-ms 6000 --formatter org.apache.kafka.tools.consumer.OffsetsMessageFormatter 2>/dev/null | grep -m1 readers | cut -c1-200
```

```text
Topic: __consumer_offsets	TopicId: YNCJksarT82JhLavnqOhZQ	PartitionCount: 50	ReplicationFactor: 1	Configs: compression.t
{"key":{"type":1,"data":{"group":"readers","topic":"events","partition":0}},"value":{"version":4,"data":{"offset":10,"leaderEpoch":-1,"metadata":"","commitTi...
```

## Часть 5. Метаданные KRaft

```bash
docker exec kafka-practice sh -c 'ls /tmp/kraft-combined-logs/__cluster_metadata-0'
docker exec kafka-practice sh -c '/opt/kafka/bin/kafka-dump-log.sh --cluster-metadata-decoder --files /tmp/kraft-combined-logs/__cluster_metadata-0/00000000000000000000.log | grep -o "\"type\":\"TOPIC_RECORD\".*" | sed -n "1,2p"'
k kafka-metadata-quorum.sh $B describe --replication | cut -c1-100
```

```text
00000000000000000000.index
00000000000000000000.log
00000000000000000000.timeindex
leader-epoch-checkpoint
partition.metadata
quorum-state
"type":"TOPIC_RECORD","version":0,"data":{"name":"events","topicId":"1wnkym_sTWaZLw1HLhyT3g"}}
"type":"TOPIC_RECORD","version":0,"data":{"name":"__consumer_offsets","topicId":"YNCJksarT82JhLavnqOhZQ"}}
NodeId	DirectoryId           	LogEndOffset	Lag	LastFetchTimestamp	LastCaughtUpTimestamp	Status
1     	AAAAAAAAAAAAAAAAAAAAAA	178         	0  	1798483791264     	1798483791264        	Leader
```

## Убрать за собой

```bash
docker rm -f -v kafka-practice
```

```text
kafka-practice
```

## Связанные материалы

- [Обзор модуля](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Упражнения](exercises.ru.md)
