---
title: "RAC and availability: advanced theory"
lang: en
track: oracle
kind: module
doc: advanced
slug: 13-rac-and-availability
part: 3
tags: [oracle, rac, cache-fusion, service, high-availability, application-continuity]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# RAC and availability: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Services at work

Creating and starting:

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

```sql
CONNECT system/<password>@//localhost:1521/learn_reports
SELECT SYS_CONTEXT('USERENV', 'SERVICE_NAME') AS service FROM dual;
```

```sql
SELECT service_name, COUNT(*) AS sessions FROM v$session
WHERE service_name = 'learn_reports' GROUP BY service_name;
```

```text
SERVICE_NAME    SESSIONS
------------- ----------
learn_reports          1
```

Services separate workloads (reports apart from payments) and carry statistics.

```sql
CONNECT / AS SYSDBA
ALTER SESSION SET CONTAINER = FREEPDB1;
BEGIN
  DBMS_SERVICE.STOP_SERVICE('learn_reports');
  DBMS_SERVICE.DELETE_SERVICE('learn_reports');
END;
/
SELECT COUNT(*) AS services_left FROM v$active_services WHERE name = 'learn_reports';
```

```text
Session altered.

PL/SQL procedure successfully completed.

SERVICES_LEFT
-------------
            0
```

## What happens when a node fails

1. The cluster software (Grid Infrastructure) detects the failure and fences the node.
2. Surviving instances recover blocks from the redo of the failed one.
3. Services and virtual addresses move.
4. Clients reconnect; uncommitted transactions are rolled back.

## The application

A connection pool with FAN support learns about a failure at once, not by a timeout. Application Continuity and Transparent Application Continuity replay an interrupted request unnoticed by the user.

## Common mistakes

- Connecting to a particular node past SCAN.
- A hot block (a monotonic index key) that keeps travelling between nodes.
- Expecting RAC to speed up any workload.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Real Application Clusters Administration and Deployment Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/racad/index.html)
- [PL/SQL Packages: DBMS_SERVICE](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_SERVICE.html)
