---
title: "Упражнения: rAC и доступность"
lang: ru
track: oracle
kind: module
doc: exercises
slug: 13-rac-and-availability
part: 3
tags: [oracle, rac, cache-fusion, service, high-availability, application-continuity]
status: draft
updated: 2026-12-16
---

# Упражнения: rAC и доступность

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Сервис

Создайте и запустите сервис.

<details><summary>Подсказка</summary>

`DBMS_SERVICE`.

</details>

<details><summary>Решение</summary>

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

## 2. Подключение

Подключитесь через него и проверьте имя.

<details><summary>Подсказка</summary>

`SYS_CONTEXT`.

</details>

<details><summary>Решение</summary>

```sql
CONNECT system/<password>@//localhost:1521/learn_reports
SELECT SYS_CONTEXT('USERENV', 'SERVICE_NAME') AS service FROM dual;
```

</details>

## 3. Уборка

Остановите и удалите сервис.

<details><summary>Подсказка</summary>

`STOP_SERVICE`.

</details>

<details><summary>Решение</summary>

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
