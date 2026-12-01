---
title: "Exercises: rabbitmqctl"
lang: en
track: rabbitmq
kind: library
doc: exercises
slug: rabbitmqctl
part: 2
tags: [rabbitmq,rabbitmqctl,rabbitmq-diagnostics,rabbitmqadmin,policy,permissions]
versions: "RabbitMQ 4.4.1; rabbitmqadmin 2.35.0"
status: draft
updated: 2026-12-01
---

# Exercises: rabbitmqctl

🌐 [Русский](exercises.ru.md) · **English**

> Only on a disposable broker.

## 1. 🟢 An isolated application

**Task:** create a vhost and a user with access to `shop.*` objects only.

<details><summary>Solution</summary>

The commands from [basics](basics.en.md#virtual-host-user-permissions).

</details>

## 2. 🟡 TTL by policy

**Task:** give all `shop.*` queues a TTL without touching code.

<details><summary>Solution</summary>

`set_policy` from [advanced theory](advanced.en.md#policies).

</details>

## 3. 🟡 A check script

**Task:** a script that fails on an alarm or a stopped application.

<details><summary>Solution</summary>

```bash
#!/usr/bin/env bash
set -euo pipefail
rabbitmq-diagnostics -q check_running
rabbitmq-diagnostics -q check_local_alarms
```

</details>

## 4. 🔴 Publish only

**Task:** a user may publish to `shop.events` but neither consume nor declare.

<details><summary>Solution</summary>

`rabbitmqctl set_permissions -p shop publisher '^$' '^shop\.events$' '^$'`.

</details>
