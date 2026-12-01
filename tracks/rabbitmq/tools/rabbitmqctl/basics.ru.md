---
title: "rabbitmqctl: основы"
lang: ru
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

# rabbitmqctl: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

В Docker все команды выполняются внутри контейнера: `docker exec rabbit rabbitmqctl …`.

## Виртуальный хост, пользователь, права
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

Порядок выражений: configure (объявлять и удалять), write (публиковать), read (читать). Новый пользователь без прав никуда не может подключиться.

## Списки

`list_queues`, `list_exchanges`, `list_bindings`, `list_connections`, `list_channels`, `list_consumers`, `list_users`, `list_vhosts`. Колонки перечисляются после команды, `-p <vhost>` выбирает виртуальный хост; `rabbitmqctl help list_queues` показывает доступные колонки.

## Связанные материалы

- [Права и TLS](../../modules/11-security/basics.ru.md)
