---
title: "Kafka CLI"
lang: en
track: kafka
kind: library
doc: overview
slug: kafka-cli
part: 1
levels: [1, 2, 3, 4]
tags: [kafka, kafka-cli, kafka-topics, consumer-groups, administration]
versions: "Apache Kafka 4.3.1"
status: draft
updated: 2026-12-07
---

# Kafka CLI

🌐 [Русский](overview.ru.md) · **English**

> The command line tools shipped with Kafka: topics, producing and consuming, consumer groups, configuration and diagnostics.

## In short

The `kafka-*.sh` scripts live in the distribution's `bin/` directory (`/opt/kafka/bin` in the Docker image) and connect to a broker with `--bootstrap-server`. They are handy for seeing what happens in a cluster without writing code. All commands and output come from Kafka 4.3.1.

## Key ideas

- `--bootstrap-server` is required almost everywhere.
- Security settings are passed in a `--command-config` file.
- Check an offset reset with `--dry-run` first.
- The partition count can only grow.
- Modifying commands need care on a production cluster.

## Minimal example

```bash
docker run -d --name learn-kafka apache/kafka:4.3.1
docker exec -it learn-kafka /opt/kafka/bin/kafka-topics.sh --bootstrap-server localhost:9092 --list
```

## When to use and when not

| Task | Tool |
|---|---|
| One-off checks and debugging | the CLI |
| Repeatable topic management | declarative: Terraform, operators, scripts in git |
| Browsing by eye | web UIs for Kafka |
| Actions from an application | the library's admin client |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | topics, producing and consuming from the console, groups |
| [2. Advanced theory](advanced.en.md) | offsets and resetting them, configuration, deleting records, load tests |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn kafka kafka-cli level 5` |
| 6. Tests | not created yet — `/learn kafka kafka-cli level 6` |

## Related materials

- [01 · Kafka basics](../../modules/01-kafka-basics/overview.en.md)
- [03 · Consumers and groups](../../modules/03-consumers-and-groups/overview.en.md)
- [09 · Monitoring](../../modules/09-monitoring/overview.en.md)
- [confluent-kafka](../../libraries/confluent-kafka/overview.en.md)
- [Linux: text processing and pipes](../../../linux/modules/05-text-processing/overview.en.md)
Counterpart in another track: [redis-cli](../../../redis/tools/redis-cli/overview.en.md).
