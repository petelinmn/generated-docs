---
title: "rabbitmqctl: продвинутый уровень"
lang: ru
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

# rabbitmqctl: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Политики
```bash
rabbitmqctl set_policy -p shop ttl '^shop\.' '{"message-ttl":60000}' --apply-to queues
rabbitmqctl list_policies -p shop
```

```text
vhost	name	pattern	apply-to	definition	priority
shop	ttl	^shop\.	queues	{"message-ttl":60000}	0
```

К объекту применяется одна политика — с наибольшим приоритетом среди подходящих; их определения не объединяются.

## Определения

`rabbitmqctl export_definitions defs.json` выгружает пользователей, vhost, права, очереди, обменники, привязки и политики — **без сообщений**. Загрузка — `import_definitions`. Файл содержит хеши паролей: храните его как секрет.

## Скрипты и проверки
```bash
rabbitmqctl -q list_queues name messages --formatter json
rabbitmq-diagnostics -q check_running
rabbitmq-diagnostics -q check_local_alarms
```

Коды выхода из опыта: неверный пароль в `authenticate_user` — 65, удаление несуществующей очереди — 64, недоступный узел — 69, успех — 0.

## rabbitmqadmin

В образе есть `rabbitmqadmin` 2.x с группами подкоманд: `rabbitmqadmin queues list`, `rabbitmqadmin queues declare --name keep --durable true`, `rabbitmqadmin definitions export --stdout`. Он работает через HTTP API, поэтому cookie не нужен, а нужны учётные данные пользователя.
