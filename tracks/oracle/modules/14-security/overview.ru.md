---
title: "Безопасность"
lang: ru
track: oracle
kind: module
doc: overview
slug: 14-security
part: 3
levels: [1, 2, 3, 4]
tags: [oracle, security, privilege, role, vpd, audit, encryption, least-privilege, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Безопасность

🌐 **Русский** · [English](overview.en.md)

## Коротко

Основа — минимальные права: приложение подключается отдельным пользователем, который не владеет таблицами, а права собраны в роли. Для доступа к части строк есть **VPD**: база сама добавляет условие к запросу. **Unified Auditing** записывает, кто что делал, а **TDE** шифрует файлы на диске — от украденного диска, но не от пользователя с правами.

## Ключевые идеи

- Минимальные права
- Приложение не владелец
- Права через роли
- VPD фильтрует строки в базе
- Аудит переживает откат
- TDE защищает файлы

## Минимальный пример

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
CONNECT app_reader/<password>@//localhost:1521/FREEPDB1
SELECT COUNT(*) AS visible FROM app_owner.orders;
UPDATE app_owner.orders SET total = 0;
SELECT role FROM session_roles;
```

```text
   VISIBLE
----------
         3

UPDATE app_owner.orders SET total = 0
                 *
ERROR at line 1:
ORA-41900: missing UPDATE privilege on "APP_OWNER"."ORDERS"
Help: https://docs.oracle.com/error-help/db/ora-41900/

ROLE
----------------
APP_READ_ROLE
```

## Когда это нужно

- **Нужно:** всегда.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | владелец, приложение, роли |
| [2. Продвинутая](advanced.ru.md) | процедуры, права на схему, VPD |
| [3. Экспертная](expert.ru.md) | аудит, шифрование, права кода |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Предыдущий модуль: RAC](../13-rac-and-availability/overview.ru.md)
- [Следующий модуль: multitenant и обновления](../15-multitenant-and-upgrades/overview.ru.md)
- [PL/SQL: динамический SQL и инъекции](../../../plsql/modules/10-dynamic-sql/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)
- [PostgreSQL: безопасность](../../../postgresql/modules/13-security/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
