---
title: "rabbitmqctl: managing the broker"
lang: en
track: rabbitmq
kind: library
doc: overview
slug: rabbitmqctl
part: 2
levels: [1, 2, 3, 4]
tags: [rabbitmq,rabbitmqctl,rabbitmq-diagnostics,rabbitmqadmin,policy,permissions]
versions: "RabbitMQ 4.4.1; rabbitmqadmin 2.35.0"
status: draft
updated: 2026-12-01
---

# rabbitmqctl: managing the broker

🌐 [Русский](overview.ru.md) · **English**

> The node's command line tools: `rabbitmqctl` manages, `rabbitmq-diagnostics` diagnoses, `rabbitmqadmin` works over the HTTP API.

## Key ideas

- `rabbitmqctl` talks to a node over Erlang distribution and needs the shared cookie.
- Permissions are three regular expressions: configure, write, read.
- Policies change settings of existing queues without redeclaring them.
- For scripts use `-q` and `--formatter json`.

## Minimal example
```bash
docker exec rabbit rabbitmqctl -q list_queues name type messages consumers
```

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | users, vhosts, permissions, listings |
| [2. Advanced theory](advanced.en.md) | policies, definitions, health checks, scripts |
| [3. Expert theory](expert.en.md) | command reference, pitfalls, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn rabbitmq rabbitmqctl level 5` |
| 6. Tests | not created yet — `/learn rabbitmq rabbitmqctl level 6` |

## Related materials

- [09 · Monitoring](../../modules/09-monitoring/overview.en.md), [11 · Security](../../modules/11-security/overview.en.md), [13 · Internals](../../modules/13-internals/overview.en.md)
