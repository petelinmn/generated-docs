---
title: "Упражнения: rabbitmqctl"
lang: ru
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

# Упражнения: rabbitmqctl

🌐 **Русский** · [English](exercises.en.md)

> Только на одноразовом брокере.

## 1. 🟢 Изолированное приложение

**Задача:** создайте vhost и пользователя с доступом только к объектам `shop.*`.

<details><summary>Решение</summary>

Команды из [основ](basics.ru.md#виртуальный-хост-пользователь-права).

</details>

## 2. 🟡 TTL политикой

**Задача:** задайте TTL всем очередям `shop.*`, не меняя код.

<details><summary>Решение</summary>

`set_policy` из [продвинутой теории](advanced.ru.md#политики).

</details>

## 3. 🟡 Скрипт проверки

**Задача:** скрипт, завершающийся ошибкой при тревоге или остановленном приложении.

<details><summary>Решение</summary>

```bash
#!/usr/bin/env bash
set -euo pipefail
rabbitmq-diagnostics -q check_running
rabbitmq-diagnostics -q check_local_alarms
```

</details>

## 4. 🔴 Только публикация

**Задача:** пользователь может публиковать в `shop.events`, но не читать и не объявлять.

<details><summary>Решение</summary>

`rabbitmqctl set_permissions -p shop publisher '^$' '^shop\.events$' '^$'`.

</details>
