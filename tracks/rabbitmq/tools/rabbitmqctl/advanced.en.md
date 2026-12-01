---
title: "rabbitmqctl: advanced"
lang: en
track: rabbitmq
kind: library
doc: advanced
slug: rabbitmqctl
part: 2
tags: [rabbitmq,rabbitmqctl,rabbitmq-diagnostics,rabbitmqadmin,policy,permissions]
versions: "RabbitMQ 4.4.1; rabbitmqadmin 2.35.0"
status: draft
updated: 2026-12-01
---

# rabbitmqctl: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Policies
```bash
rabbitmqctl set_policy -p shop ttl '^shop\.' '{"message-ttl":60000}' --apply-to queues
rabbitmqctl list_policies -p shop
```

```text
vhost	name	pattern	apply-to	definition	priority
shop	ttl	^shop\.	queues	{"message-ttl":60000}	0
```

An object gets one policy — the highest priority one among those that match; their definitions are not merged.

## Definitions

`rabbitmqctl export_definitions defs.json` dumps users, vhosts, permissions, queues, exchanges, bindings and policies — **without messages**. Loading is `import_definitions`. The file holds password hashes: treat it as a secret.

## Scripts and checks
```bash
rabbitmqctl -q list_queues name messages --formatter json
rabbitmq-diagnostics -q check_running
rabbitmq-diagnostics -q check_local_alarms
```

Exit codes observed: a wrong password in `authenticate_user` — 65, deleting a missing queue — 64, an unreachable node — 69, success — 0.

## rabbitmqadmin

The image ships `rabbitmqadmin` 2.x with grouped subcommands: `rabbitmqadmin queues list`, `rabbitmqadmin queues declare --name keep --durable true`, `rabbitmqadmin definitions export --stdout`. It works over the HTTP API, so it needs user credentials rather than the cookie.
