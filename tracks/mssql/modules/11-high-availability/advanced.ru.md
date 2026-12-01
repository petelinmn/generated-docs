---
title: "Высокая доступность: продвинутая теория"
lang: ru
track: mssql
kind: module
doc: advanced
slug: 11-high-availability
part: 3
tags: [mssql,high-availability,always-on,replication,log-shipping,failover]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Высокая доступность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Группы доступности

Одна **первичная** реплика принимает запись, **вторичные** получают журнал и применяют его.

| Режим фиксации | Поведение | Риск |
|---|---|---|
| синхронный | первичная ждёт, пока вторичная запишет журнал | выше задержка |
| асинхронный | не ждёт | возможна потеря данных |

Автоматическое переключение возможно только когда и первичная, и целевая реплика в синхронном режиме с `FAILOVER_MODE = AUTOMATIC`. Для асинхронной реплики доступно лишь принудительное переключение с возможной потерей.

| Тип кластера | Когда |
|---|---|
| `WSFC` | кластер Windows Server |
| `EXTERNAL` | другой менеджер, например Pacemaker на Linux |
| `NONE` | без менеджера: масштабирование чтения, автопереключения нет |

Приложение подключается через **listener** — сетевое имя группы; в строке подключения задают `ApplicationIntent=ReadOnly` для маршрутизации чтения, если она настроена.

## Мониторинг

```sql
SELECT SERVERPROPERTY('IsHadrEnabled');   -- 0 on the learning container

SELECT ar.replica_server_name, rs.synchronization_state_desc, rs.log_send_queue_size, rs.redo_queue_size
FROM sys.dm_hadr_database_replica_states rs
JOIN sys.availability_replicas ar ON ar.replica_id = rs.replica_id;   -- no rows without an AG
```

`log_send_queue_size` — журнал, ещё не отправленный (возможная потеря), `redo_queue_size` — не применённый (задержка переключения и отставание чтения).

## Log shipping

Задания **копируют журнал**: backup на первичном, copy и restore на вторичном; есть задание оповещений и необязательный сервер мониторинга. Переключение — вручную.

## Репликация

Основные виды: транзакционная, снимочная, слиянием (merge); есть также peer-to-peer, двунаправленная и с обновляемыми подписками. Нужна для переноса данных, а не как замена HA.

## Источники

- [Availability modes](https://learn.microsoft.com/sql/database-engine/availability-groups/windows/availability-modes-always-on-availability-groups?view=sql-server-ver16)
- [Log shipping](https://learn.microsoft.com/sql/database-engine/log-shipping/about-log-shipping-sql-server?view=sql-server-ver16)
- [Types of replication](https://learn.microsoft.com/sql/relational-databases/replication/types-of-replication?view=sql-server-ver16)

## Связанные материалы

- [Эксплуатация](../14-operations/overview.ru.md)
