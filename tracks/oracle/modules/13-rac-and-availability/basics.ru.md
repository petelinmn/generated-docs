---
title: "RAC и доступность: базовая теория"
lang: ru
track: oracle
kind: module
doc: basics
slug: 13-rac-and-availability
part: 3
tags: [oracle, rac, cache-fusion, service, high-availability, application-continuity]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# RAC и доступность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Архитектура Oracle](../01-architecture/basics.ru.md), [Data Guard](../12-data-guard/basics.ru.md) · **Время:** ~3 ч

Модуль о кластере и о том, как приложение переживает отказы.

> ⚠️ Проверить: в Oracle Free нет RAC, поэтому кластер здесь **не разворачивался**; его поведение описано по документации. Примеры запускались на одном экземпляре: сервисы и представления `GV$`. Вывод скопирован из запуска в SQL\*Plus на Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) в отдельной пустой схеме. Блоки выполняются по порядку в одной сессии: следующий использует объекты предыдущих.

## Кластер

```mermaid
flowchart TB
  C[Клиенты] --> S[SCAN listener]
  S --> A[Экземпляр 1]
  S --> B[Экземпляр 2]
  A <-->|interconnect: Cache Fusion| B
  A --> D[(Общее хранилище)]
  B --> D
```

Один экземпляр — это кластер из одного узла без кластера:

```sql
ALTER SESSION SET CONTAINER = FREEPDB1;
SELECT instance_name, host_name IS NOT NULL AS has_host, parallel FROM v$instance;
SELECT parameter, value FROM v$option WHERE parameter = 'Real Application Clusters';
SELECT inst_id, instance_name, status FROM gv$instance;
```

```text
Session altered.

INSTANCE_NAME    HAS_HOST    PAR
---------------- ----------- ---
FREE             TRUE        NO

PARAMETER                                                        VALUE
---------------------------------------------------------------- --------------------
Real Application Clusters                                        FALSE

   INST_ID INSTANCE_NAME    STATUS
---------- ---------------- ----------
         1 FREE             OPEN
```

`GV$`-представления показывают строки всех экземпляров (`INST_ID`).

## Сервисы

```sql
BEGIN
  DBMS_SERVICE.CREATE_SERVICE(service_name => 'learn_reports', network_name => 'learn_reports');
  DBMS_SERVICE.START_SERVICE('learn_reports');
END;
/
ALTER SESSION SET CONTAINER = CDB$ROOT;
ALTER SYSTEM REGISTER;
ALTER SESSION SET CONTAINER = FREEPDB1;
EXEC DBMS_SESSION.SLEEP(10)
SELECT name, network_name FROM v$active_services WHERE name = 'learn_reports';
```

```text
PL/SQL procedure successfully completed.

Session altered.

System altered.

Session altered.

PL/SQL procedure successfully completed.

NAME                                          NETWORK_NAME
--------------------------------------------- ----------------
learn_reports                                 learn_reports
```

```sql
CONNECT system/<password>@//localhost:1521/learn_reports
SELECT SYS_CONTEXT('USERENV', 'SERVICE_NAME') AS service FROM dual;
```

```text
SERVICE
----------------
learn_reports
```

Приложение называет сервис, а не сервер: администратор решает, на каких экземплярах он работает.

## Что запомнить

- Одна база, много экземпляров
- Приложение знает сервис
- Cache Fusion передаёт блоки
- RAC не заменяет Data Guard
- Горячие блоки дорожают
- Отказ репетируют

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Real Application Clusters Administration and Deployment Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/racad/index.html)
- [PL/SQL Packages: DBMS_SERVICE](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_SERVICE.html)
