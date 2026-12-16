---
title: "Безопасность: экспертная теория"
lang: ru
track: oracle
kind: module
doc: expert
slug: 14-security
part: 3
tags: [oracle, security, privilege, role, vpd, audit, encryption, least-privilege, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Безопасность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Аудит

Пользователь и таблица из примеров выше:

```sql
CREATE USER app_owner NO AUTHENTICATION DEFAULT TABLESPACE users QUOTA 50M ON users;
CREATE TABLE app_owner.orders (id NUMBER PRIMARY KEY, manager VARCHAR2(30), total NUMBER);
INSERT INTO app_owner.orders VALUES (1, 'APP_ANNA', 100);
INSERT INTO app_owner.orders VALUES (2, 'APP_ANNA', 250);
INSERT INTO app_owner.orders VALUES (3, 'BORIS', 900);
COMMIT;
CREATE ROLE app_read_role;
GRANT SELECT ON app_owner.orders TO app_read_role;
CREATE USER app_reader IDENTIFIED BY <password>;
GRANT CREATE SESSION, app_read_role TO app_reader;
```

```sql
CONNECT / AS SYSDBA
ALTER SESSION SET CONTAINER = FREEPDB1;
CREATE AUDIT POLICY orders_delete_audit ACTIONS DELETE ON app_owner.orders;
AUDIT POLICY orders_delete_audit;
GRANT DELETE ON app_owner.orders TO app_anna;
CONNECT app_anna/<password>@//localhost:1521/FREEPDB1
DELETE FROM app_owner.orders WHERE id = 1;
ROLLBACK;
CONNECT / AS SYSDBA
ALTER SESSION SET CONTAINER = FREEPDB1;
SELECT dbusername, action_name, object_name, return_code
FROM unified_audit_trail
WHERE unified_audit_policies LIKE '%ORDERS_DELETE_AUDIT%' AND event_timestamp > SYSTIMESTAMP - INTERVAL '1' MINUTE;
```

```text
Session altered.

Audit policy created.

Audit succeeded.

Grant succeeded.

1 row deleted.

Rollback complete.

Session altered.

DBUSERNAME   ACTION_NAME  OBJECT_NAME    RETURN_CODE
------------ ------------ -------------- -----------
APP_ANNA     DELETE       ORDERS                   0
```

Политика пишет в `UNIFIED_AUDIT_TRAIL` даже откатанное действие. `RETURN_CODE = 0` — успех; неудачные попытки видны с кодом ошибки.

## Шифрование и хеши

```sql
SELECT SUBSTR(STANDARD_HASH('secret', 'SHA256'), 1, 32) AS sha256_start FROM dual;
SELECT name, value FROM v$parameter WHERE name IN ('tablespace_encryption', 'wallet_root');
```

```text
SHA256_START
--------------------------------
2BB80D537B1DA3E38BD30361AA855686

NAME                                          VALUE
--------------------------------------------- --------------------
tablespace_encryption                         MANUAL_ENABLE
wallet_root
```

TDE шифрует табличные пространства и столбцы; ключ хранится в wallet или внешнем хранилище. Для пустого `wallet_root` TDE не настроен. Пароли пользователей приложения храните не `STANDARD_HASH`, а медленной функцией с солью в приложении.

> ⚠️ Проверить: настройка TDE и wallet здесь не выполнялась (требует перезапуска экземпляра), поведение описано по документации. TDE — опция Advanced Security в Enterprise Edition.

## Определяющие и вызывающие права

Процедуры по умолчанию выполняются с правами владельца, и роли в них не действуют. `AUTHID CURRENT_USER` — с правами вызывающего. Инъекция в процедуре с правами владельца даёт нападающему эти права.

## Дополнительно

Profiles ограничивают неудачные входы и срок пароля; Database Vault отделяет администратора от данных; Data Redaction маскирует значения в результатах; шифрование сети включают в `sqlnet.ora` или через TCPS.

## Справочник

| Вид права | Пример |
|---|---|
| системное | `CREATE TABLE`, `CREATE SESSION` |
| объектное | `SELECT ON owner.table` |
| на схему | `SELECT ANY TABLE ON SCHEMA s` |
| через роль | `GRANT role TO user` |

| Задача | Средство |
|---|---|
| только часть строк | VPD, представление |
| только часть столбцов | представление, права на столбцы для `UPDATE` |
| скрыть значения в выводе | Data Redaction |
| кто что делал | Unified Auditing |
| защита файлов | TDE |
| защита от DBA | Database Vault |

| Представление | Что показывает |
|---|---|
| `DBA_SYS_PRIVS`, `DBA_TAB_PRIVS`, `DBA_ROLE_PRIVS` | выданные права |
| `SESSION_PRIVS`, `SESSION_ROLES` | действующие в сеансе |
| `DBA_POLICIES` | политики VPD |
| `UNIFIED_AUDIT_TRAIL` | записи аудита |

## Подвохи

### Подвох 1. VPD не действует на `SYS`

`SYS` и пользователи с `EXEMPT ACCESS POLICY` видят всё.

### Подвох 2. Роли в процедурах

Право через роль не работает внутри процедуры с правами владельца: нужен прямой `GRANT`.

### Подвох 3. TDE не защищает от запросов

Пользователь с правом `SELECT` читает расшифрованные данные.

## Чек-лист code review

- [ ] Приложение не владелец объектов и не `DBA`
- [ ] Права собраны в роли, лишнего нет
- [ ] Ничего не выдано `PUBLIC` без нужды
- [ ] Пароли не в коде и не в репозитории
- [ ] Чувствительные действия аудируются
- [ ] Динамический SQL проверен на инъекции

## Пример code review 1: приложение с ролью `DBA`

Плохой скрипт развёртывания:

```sql
CREATE USER app_web IDENTIFIED BY <password>;
GRANT DBA TO app_web;
SELECT COUNT(*) AS system_privileges FROM dba_sys_privs WHERE grantee = 'DBA';
SELECT grantee, granted_role FROM dba_role_privs WHERE grantee = 'APP_WEB';
```

```text
User created.

Grant succeeded.

SYSTEM_PRIVILEGES
-----------------
              287

GRANTEE      GRANTED_ROLE
------------ --------------
APP_WEB      DBA
```

Замечания ревьюера: одна утечка пароля веб-приложения отдаёт всю базу: сотни системных привилегий ради чтения одной таблицы.

Исправление:

```sql
REVOKE DBA FROM app_web;
GRANT CREATE SESSION, app_read_role TO app_web;
SELECT grantee, granted_role FROM dba_role_privs WHERE grantee = 'APP_WEB';
DROP USER app_web CASCADE;
```

```text
Revoke succeeded.

Grant succeeded.

GRANTEE      GRANTED_ROLE
------------ --------------
APP_WEB      APP_READ_ROLE

User dropped.
```

## Вопросы с собеседований

**1. Что такое принцип минимальных прав?**

<details><summary>Ответ</summary>

Только то, что нужно для задачи.

</details>

**2. Роль против прямого права?**

<details><summary>Ответ</summary>

Роль группирует; в процедурах definer не действует.

</details>

**3. Что такое VPD?**

<details><summary>Ответ</summary>

Политика, добавляющая условие к запросам.

</details>

**4. Что такое Unified Auditing?**

<details><summary>Ответ</summary>

Единый журнал действий по политикам.

</details>

**5. Подвох: шифрует ли TDE данные для приложения?**

<details><summary>Ответ</summary>

Нет, оно получает открытые.

</details>

**6. Чем опасны definer-процедуры?**

<details><summary>Ответ</summary>

Инъекция даёт права владельца.

</details>

**7. Зачем владелец без пароля?**

<details><summary>Ответ</summary>

Под ним нельзя войти и злоупотребить.

</details>

**8. Что даёт `ON SCHEMA`?**

<details><summary>Ответ</summary>

Права на объекты схемы, включая будущие.

</details>

**9. Кто обходит VPD?**

<details><summary>Ответ</summary>

`SYS` и `EXEMPT ACCESS POLICY`.

</details>

**10. Откуда приложение берёт пароль?**

<details><summary>Ответ</summary>

Из секрет-хранилища или wallet, не из кода.

</details>

## Шпаргалка

```text
owner: NO AUTHENTICATION
app user: CREATE SESSION + role
row filter: DBMS_RLS (VPD)
CREATE AUDIT POLICY ...; AUDIT POLICY ...;
TDE protects files, not queries
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Database Security Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/dbseg/index.html)
- [PL/SQL Packages: DBMS_RLS](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_RLS.html)
- [Transparent Data Encryption Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/dbtde/index.html)
