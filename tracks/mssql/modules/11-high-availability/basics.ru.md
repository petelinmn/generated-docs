---
title: "Высокая доступность: базовая теория"
lang: ru
track: mssql
kind: module
doc: basics
slug: 11-high-availability
part: 3
tags: [mssql,high-availability,always-on,replication,log-shipping,failover]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Высокая доступность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [резервные копии](../12-backups-and-recovery/basics.ru.md) · **Время:** ~2 ч

> Этот модуль описывает топологии по документации: на одном учебном контейнере кластер не развернуть, поэтому примеры с несколькими узлами здесь не запускались.

## Два показателя

- **RPO** — сколько данных допустимо потерять.
- **RTO** — за сколько нужно восстановиться.

Сначала договоритесь о них, потом выбирайте технологию.

## Четыре подхода

| Технология | Что защищает | Копий данных | Автопереключение |
|---|---|---|---|
| Failover Cluster Instance (FCI) | экземпляр целиком | одна, на общем хранилище | да, средствами кластера |
| Availability Group (AG) | набор баз | у каждой реплики своя | возможно |
| Log shipping | базу, через копии журнала | своя на вторичном | нет |
| Replication | выбранные объекты | у подписчика | это не средство failover |

HA не заменяет [резервные копии](../12-backups-and-recovery/overview.ru.md): ошибочный `DELETE` повторится на всех репликах.

## Ошибки новичка

- ❌ «У нас AG, бэкапы не нужны».
- ❌ Ни разу не проверенное переключение.

## Источники

- [Always On availability groups](https://learn.microsoft.com/sql/database-engine/availability-groups/windows/overview-of-always-on-availability-groups-sql-server?view=sql-server-ver16)
- [Failover cluster instances](https://learn.microsoft.com/sql/sql-server/failover-clusters/windows/always-on-failover-cluster-instances-sql-server?view=sql-server-ver16)

## Связанные материалы

- [Репликация и надёжность в проектировании](../../../system-design/modules/06-replication-and-partitioning/overview.ru.md)
