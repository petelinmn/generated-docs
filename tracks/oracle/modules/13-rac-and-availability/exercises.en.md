---
title: "Exercises: rAC and availability"
lang: en
track: oracle
kind: module
doc: exercises
slug: 13-rac-and-availability
part: 3
tags: [oracle, rac, cache-fusion, service, high-availability, application-continuity]
status: draft
updated: 2026-12-16
---

# Exercises: rAC and availability

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A service

Create and start a service.

<details><summary>Hint</summary>

`DBMS_SERVICE`.

</details>

<details><summary>Solution</summary>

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

</details>

## 2. Connect

Connect through it and check the name.

<details><summary>Hint</summary>

`SYS_CONTEXT`.

</details>

<details><summary>Solution</summary>

```sql
CONNECT system/<password>@//localhost:1521/learn_reports
SELECT SYS_CONTEXT('USERENV', 'SERVICE_NAME') AS service FROM dual;
```

</details>

## 3. Clean up

Stop and delete the service.

<details><summary>Hint</summary>

`STOP_SERVICE`.

</details>

<details><summary>Solution</summary>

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

</details>
