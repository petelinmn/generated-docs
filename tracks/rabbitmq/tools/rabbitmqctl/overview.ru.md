---
title: "rabbitmqctl: управление брокером"
lang: ru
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

# rabbitmqctl: управление брокером

🌐 **Русский** · [English](overview.en.md)

> Командные инструменты узла: `rabbitmqctl` управляет, `rabbitmq-diagnostics` диагностирует, `rabbitmqadmin` работает через HTTP API.

## Ключевые идеи

- `rabbitmqctl` обращается к узлу по протоколу распределения Erlang и требует общий cookie.
- Права задаются тремя регулярными выражениями: configure, write, read.
- Политики меняют настройки существующих очередей без переобъявления.
- Для скриптов берите `-q` и `--formatter json`.

## Минимальный пример
```bash
docker exec rabbit rabbitmqctl -q list_queues name type messages consumers
```

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | пользователи, vhost, права, списки |
| [2. Продвинутая теория](advanced.ru.md) | политики, определения, проверки здоровья, скрипты |
| [3. Экспертная теория](expert.ru.md) | справочник команд, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rabbitmq rabbitmqctl level 5` |
| 6. Тесты | пока не созданы — `/learn rabbitmq rabbitmqctl level 6` |

## Связанные материалы

- [09 · Мониторинг](../../modules/09-monitoring/overview.ru.md), [11 · Безопасность](../../modules/11-security/overview.ru.md), [13 · Внутреннее устройство](../../modules/13-internals/overview.ru.md)
