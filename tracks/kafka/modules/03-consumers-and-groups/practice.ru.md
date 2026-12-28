---
title: "Практикум: потребители и группы"
lang: ru
track: kafka
kind: module
doc: practice
slug: 03-consumers-and-groups
part: 1
tags: [kafka, consumer, consumer-group, offset-commit, rebalance, poll]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Практикум: потребители и группы

🌐 **Русский** · [English](practice.en.md)

Распределение разделов между участниками группы, ребалансировка, смещения и их сброс. Теория — в [базовой](basics.ru.md), [продвинутой](advanced.ru.md) и [экспертной](expert.ru.md) частях, задания — в [упражнениях](exercises.ru.md).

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

## Часть 1. Подготовка топика

```bash
k kafka-topics.sh $B --create --topic group-demo --partitions 3
for i in $(seq 1 9); do echo "key$i:$i"; done | k kafka-console-producer.sh $B --topic group-demo --reader-property parse.key=true --reader-property key.separator=:
members() { k kafka-consumer-groups.sh $B --describe --group warehouse --members 2>/dev/null | awk 'NF && $1=="warehouse" {print "member", ++n, "partitions:", $(NF)}'; }
join() { docker exec -d kafka-practice /opt/kafka/bin/kafka-console-consumer.sh $B --topic group-demo --group warehouse; }
```

```text
Created topic group-demo.
```

## Часть 2. Один, два и четыре участника

```bash
join; sleep 8; members
join; sleep 10; members
join; join; sleep 12; members
```

```text
member 1 partitions: 3
member 1 partitions: 2
member 2 partitions: 1
member 1 partitions: 1
member 2 partitions: 1
member 3 partitions: 1
member 4 partitions: 0
```

**Проверка:** участников больше, чем разделов, — четвёртый получает 0 разделов и простаивает.

## Часть 3. Участники ушли

```bash
docker exec kafka-practice sh -c 'pkill -f ConsoleConsumer'; sleep 8
k kafka-consumer-groups.sh $B --describe --group warehouse --state
```

```text
Consumer group 'warehouse' has no active members.

GROUP           COORDINATOR (ID)          ASSIGNMENT-STRATEGY  STATE                #MEMBERS
warehouse       localhost:9092  (1)       -                    Empty                0
```

## Часть 4. Смещения

```bash
k kafka-consumer-groups.sh $B --describe --group warehouse | awk '{print $2, $3, $4, $5, $6}'
k kafka-consumer-groups.sh $B --group warehouse --topic group-demo --reset-offsets --shift-by -2 --execute
k kafka-console-consumer.sh $B --topic group-demo --group warehouse --timeout-ms 8000 2>&1 | grep -E '^[0-9]+$|Processed' 
```

```text
Consumer group 'warehouse' has no active members.

TOPIC PARTITION CURRENT-OFFSET LOG-END-OFFSET LAG
group-demo 0 3 3 0
group-demo 1 3 3 0
group-demo 2 3 3 0

GROUP           TOPIC           PARTITION  NEW-OFFSET
warehouse       group-demo      1          1
warehouse       group-demo      2          1
...
6
7
Processed a total of 6 messages
```

## Часть 5. Чтение с заданного места

```bash
k kafka-console-consumer.sh $B --topic group-demo --partition 0 --offset 1 --max-messages 2 --timeout-ms 8000 --formatter-property print.offset=true 2>&1
k kafka-get-offsets.sh $B --topic group-demo
```

```text
Offset:1	6
Offset:2	7
Processed a total of 2 messages
group-demo:0:3
group-demo:1:3
group-demo:2:3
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
