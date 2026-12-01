---
title: "rabbitmqctl: basics"
lang: en
track: rabbitmq
kind: library
doc: basics
slug: rabbitmqctl
part: 2
tags: [rabbitmq,rabbitmqctl,rabbitmq-diagnostics,rabbitmqadmin,policy,permissions]
versions: "RabbitMQ 4.4.1; rabbitmqadmin 2.35.0"
status: draft
updated: 2026-12-01
---

# rabbitmqctl: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

In Docker all commands run inside the container: `docker exec rabbit rabbitmqctl …`.

## Virtual host, user, permissions
```bash
rabbitmqctl add_vhost shop
rabbitmqctl add_user app s3cret          # throwaway password for a local lab only
rabbitmqctl set_permissions -p shop app '^shop\.' '^shop\.' '^shop\.'
rabbitmqctl list_permissions -p shop
```

```text
Listing permissions for vhost "shop" ...
user	configure	write	read
app	^shop\.	^shop\.	^shop\.
```

The order of expressions: configure (declare and delete), write (publish), read (consume). A new user without permissions cannot access any vhost.

## Listings

`list_queues`, `list_exchanges`, `list_bindings`, `list_connections`, `list_channels`, `list_consumers`, `list_users`, `list_vhosts`. Columns follow the command, `-p <vhost>` picks the virtual host; `rabbitmqctl help list_queues` shows the available columns.

## Related materials

- [Permissions and TLS](../../modules/11-security/basics.en.md)
