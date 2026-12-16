---
title: "RAC and availability: basics"
lang: en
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

# RAC and availability: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Oracle architecture](../01-architecture/basics.en.md), [Data Guard](../12-data-guard/basics.en.md) · **Time:** ~3 h

The module is about the cluster and how an application survives failures.

> ⚠️ Verify: Oracle Free has no RAC, so a cluster was **not deployed** here; its behaviour is described from the documentation. The examples were run on one instance: services and `GV$` views. The output is copied from a run in SQL\*Plus on Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) in a separate empty schema. The blocks run in order in one session: each one uses the objects of the previous ones.

## A cluster

```mermaid
flowchart TB
  C[Clients] --> S[SCAN listener]
  S --> A[Instance 1]
  S --> B[Instance 2]
  A <-->|interconnect: Cache Fusion| B
  A --> D[(Shared storage)]
  B --> D
```

One instance is a single node without a cluster:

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

`GV$` views show rows of all instances (`INST_ID`).

## Services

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

An application names a service, not a server: the administrator decides on which instances it runs.

## What to remember

- One database, many instances
- The application knows a service
- Cache Fusion passes blocks
- RAC does not replace Data Guard
- Hot blocks get expensive
- Failure is rehearsed

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Real Application Clusters Administration and Deployment Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/racad/index.html)
- [PL/SQL Packages: DBMS_SERVICE](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_SERVICE.html)
