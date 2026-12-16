---
title: "RAC and availability"
lang: en
track: oracle
kind: module
doc: overview
slug: 13-rac-and-availability
part: 3
levels: [1, 2, 3, 4]
tags: [oracle, rac, cache-fusion, service, high-availability, application-continuity]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# RAC and availability

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

**RAC** (Real Application Clusters) is several instances on different servers working with **one** database on shared storage. A server failure does not stop the database, and blocks move between caches over a private network (**Cache Fusion**). Applications connect to a **service**, not to a server. RAC does not protect against losing the storage: Data Guard is needed for that.

## Key ideas

- One database, many instances
- The application knows a service
- Cache Fusion passes blocks
- RAC does not replace Data Guard
- Hot blocks get expensive
- Failure is rehearsed

## Minimal example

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

## When you need this

- **Needed:** high availability within a site and scaling out a suitable load.
- **Not needed:** if a restart or a standby is enough.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | cluster structure, services |
| [2. Advanced](advanced.en.md) | services at work, node failure, the application |
| [3. Expert](expert.en.md) | Cache Fusion, availability levels, maintenance |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: Data Guard](../12-data-guard/overview.en.md)
- [Next module: security](../14-security/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)
- [System design](../../../system-design/overview.en.md)
- [Track glossary](../../glossary.en.md)
