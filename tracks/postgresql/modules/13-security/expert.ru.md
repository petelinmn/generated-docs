---
title: "Безопасность: экспертная теория"
lang: ru
track: postgresql
kind: module
doc: expert
slug: 13-security
part: 3
tags: [security,roles,privileges,row-level-security,tls,sql-injection]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# Безопасность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Проверки идут по очереди: строка `pg_hba.conf` → аутентификация → право `CONNECT` на базу → `USAGE` на схему → привилегия на объект → политики RLS. Права объекта хранятся в списке доступа (ACL): в `\dp` запись `app_read=r/postgres` означает «`app_read` получил `r` от `postgres`».

## Справочник

### Привилегии

| Буква ACL | Привилегия | Объекты |
|---|---|---|
| `r` / `a` / `w` / `d` | SELECT / INSERT / UPDATE / DELETE | таблицы |
| `D` / `x` / `t` / `m` | TRUNCATE / REFERENCES / TRIGGER / MAINTAIN (17) | таблицы |
| `U` / `C` | USAGE / CREATE | схемы и другое |
| `c` / `T` | CONNECT / TEMPORARY | базы |
| `X` | EXECUTE | функции |

Есть привилегии на отдельные столбцы: `GRANT SELECT (id) ON t TO r`. `WITH GRANT OPTION` позволяет передавать право дальше.

### Атрибуты роли

`LOGIN`, `SUPERUSER`, `CREATEDB`, `CREATEROLE`, `REPLICATION`, `BYPASSRLS`, `CONNECTION LIMIT`, `VALID UNTIL`.

### Предопределённые роли (17)

`pg_read_all_data`, `pg_write_all_data`, `pg_read_all_settings`, `pg_read_all_stats`, `pg_stat_scan_tables`, `pg_monitor`, `pg_database_owner`, `pg_signal_backend`, `pg_read_server_files`, `pg_write_server_files`, `pg_execute_server_program`, `pg_checkpoint`, `pg_maintain`, `pg_use_reserved_connections`, `pg_create_subscription`.

Роли с доступом к файлам и программам сервера фактически равны суперпользователю по возможностям — выдавайте их крайне осторожно.

### Членство

`GRANT g TO u WITH INHERIT FALSE, SET TRUE` — права группы не действуют автоматически, но можно переключиться `SET ROLE g`. Ещё есть `ADMIN` для управления членством.

### Политики

| | |
|---|---|
| `FOR` | `ALL`, `SELECT`, `INSERT`, `UPDATE`, `DELETE` |
| `TO` | роли, по умолчанию `PUBLIC` |
| `AS PERMISSIVE` (по умолчанию) | объединяются через `OR` |
| `AS RESTRICTIVE` | объединяются через `AND` |

RLS не фильтрует `TRUNCATE` и `REFERENCES`; проверки уникальности и внешних ключей обходят политики и могут раскрывать существование строк.

### Прочее

- `pg_hba_file_rules` показывает, как сервер разобрал `pg_hba.conf`.
- Методы: `trust`, `reject`, `scram-sha-256`, `md5`, `password`, `peer`, `ident`, `cert`, `ldap`, `gss`, `sspi`, `radius`, `pam`, `bsd`.
- Типы строк: `local`, `host`, `hostssl`, `hostnossl`, `hostgssenc`, `hostnogssenc`.
- Шифрования данных на диске в ядре нет: используют шифрование томов или `pgcrypto` для отдельных значений.

```sql
CREATE POLICY big_only ON shop.orders AS RESTRICTIVE USING (total > 5);
SET ROLE alice; SELECT * FROM shop.orders ORDER BY id; RESET ROLE;
```

```text
 id | tenant | total
----+--------+-------
  1 | acme   |    10
```

## Проверка pg_hba.conf и права на столбцы

`pg_hba_file_rules` разбирает файл до применения: например, для строки `hostssl` при выключенном SSL в столбце `error` будет `hostssl record cannot match because SSL is disabled`. Права на столбцы проверяет `has_column_privilege`.

```sql
CREATE TABLE people (id int, ssn text);
CREATE ROLE clerk NOLOGIN;
GRANT SELECT (id) ON people TO clerk;
SELECT has_table_privilege('clerk', 'people', 'SELECT')        AS whole_table,
       has_column_privilege('clerk', 'people', 'id', 'SELECT') AS id_column,
       has_column_privilege('clerk', 'people', 'ssn', 'SELECT') AS ssn_column;
```

```text
 whole_table | id_column | ssn_column
-------------+-----------+------------
 f           | t         | f
```

Настройки `ALTER ROLE ... SET` берутся только у роли, под которой выполнен вход: по членству в группе они не наследуются, и `SET ROLE` их не применяет. Смена пароля не разрывает открытые соединения.

## Подвохи

### row_security = off не обходит политики

Он превращает молчаливую фильтрацию в ошибку — полезно для резервных копий:

```sql
SET row_security = off;
SET ROLE alice; SELECT * FROM shop.orders; RESET ROLE;
RESET row_security;
```

```text
ERROR:  query would be affected by row-level security policy for table "orders"
```

### pg_read_all_data не отменяет RLS

```sql
GRANT pg_read_all_data TO alice;
SET ROLE alice;
SELECT count(*) FROM shop.secret;
SELECT count(*) FROM shop.orders;
RESET ROLE;
```

```text
 count
-------
     1

 count
-------
     1
```

`secret` читается без явного `GRANT`, а `orders` по-прежнему отфильтрована до одной строки.

### Роль нельзя удалить, пока у неё есть права

```sql
DROP ROLE app_read;
```

```text
ERROR:  role "app_read" cannot be dropped because some objects depend on it
DETAIL:  privileges for schema shop
...
```

Сначала `REASSIGN OWNED BY` и `DROP OWNED BY` в каждой базе.

### Права по паролю и trust локально

В официальном образе Docker локальные подключения и `127.0.0.1` настроены как `trust`, а внешние — `scram-sha-256`. Проверка пароля через `docker exec ... psql` поэтому ничего не доказывает.

## Компромиссы и альтернативы

| Подход | Плюс | Минус |
|---|---|---|
| RLS | изоляция в базе, не забыть в запросе | сложнее отлаживать, влияет на планы |
| Фильтр в приложении | просто | один пропущенный `WHERE` — утечка |
| Схема на арендатора | сильнее изоляция | миграции множатся |
| База на арендатора | максимальная изоляция | дорого в эксплуатации |

## Вопросы с собеседований

**1. Чем пользователь отличается от группы?**

<details><summary>Ответ</summary>

Обе — роли; различие в атрибуте `LOGIN` и использовании.

</details>

**2. Что нужно, чтобы прочитать таблицу в схеме?**

<details><summary>Ответ</summary>

`CONNECT` к базе, `USAGE` на схему, `SELECT` на таблицу.

</details>

**3. Подвох: действует ли `GRANT ... ON ALL TABLES` на новые?**

<details><summary>Ответ</summary>

Нет, нужны default privileges.

</details>

**4. Кто обходит RLS?**

<details><summary>Ответ</summary>

Суперпользователи, `BYPASSRLS`, владелец без `FORCE`.

</details>

**5. Permissive против restrictive?**

<details><summary>Ответ</summary>

`OR` против `AND`.

</details>

**6. Почему `SECURITY DEFINER` опасен?**

<details><summary>Ответ</summary>

Работает с правами владельца; без фиксированного `search_path` можно подменить объекты.

</details>

**7. Чем `require` отличается от `verify-full`?**

<details><summary>Ответ</summary>

`require` шифрует, но не проверяет сервер.

</details>

**8. Подвох: строка в `pg_hba.conf` не подошла по паролю — проверится следующая?**

<details><summary>Ответ</summary>

Нет.

</details>

**9. Как защититься от SQL-инъекций?**

<details><summary>Ответ</summary>

Параметры; для идентификаторов — `format('%I')` и белые списки; минимальные права.

</details>

**10. Может ли представление обойти RLS?**

<details><summary>Ответ</summary>

Да, если его владелец обходит политики и не задан `security_invoker`.

</details>

**11. Раскрывает ли что-то уникальный индекс при RLS?**

<details><summary>Ответ</summary>

Да: ошибка дубликата сообщает, что скрытая строка существует.

</details>

## Чек-лист code review

- Приложение не подключается суперпользователем или владельцем таблиц.
- Значения передаются параметрами, идентификаторы в динамическом SQL — через `%I`.
- Политики RLS проверены под обычной ролью, включая представления и `SECURITY DEFINER`.
- Новым объектам права выданы явно, у `PUBLIC` нет лишнего.
- В `pg_hba.conf` нет `trust` для сетевых подключений, пароли — `scram-sha-256`, соединения идут по TLS.

## Шпаргалка

- `GRANT USAGE` + `GRANT SELECT` + default privileges.
- `ENABLE` и при необходимости `FORCE ROW LEVEL SECURITY`.
- `security_invoker` для представлений.
- `scram-sha-256`, `hostssl`, `sslmode=verify-full`.

## Связанные материалы

- [Безопасность: system design](../../../system-design/modules/15-security-architecture/overview.ru.md)

## Источники

- [GRANT](https://www.postgresql.org/docs/17/sql-grant.html)
- [Predefined Roles](https://www.postgresql.org/docs/17/predefined-roles.html)
- [Row Security Policies](https://www.postgresql.org/docs/17/ddl-rowsecurity.html)
- [Secure TCP/IP Connections with SSL](https://www.postgresql.org/docs/17/ssl-tcp.html)
