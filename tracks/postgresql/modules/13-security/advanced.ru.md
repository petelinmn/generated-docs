---
title: "Безопасность: продвинутая теория"
lang: ru
track: postgresql
kind: module
doc: advanced
slug: 13-security
part: 3
tags: [security,roles,privileges,row-level-security,tls,sql-injection]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Безопасность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Продолжаем в базе `app` из [базовой теории](basics.ru.md).

## Защита строк (RLS)

Row-level security (RLS) фильтрует строки политиками. Включение без политик запрещает всё:

```sql
ALTER TABLE shop.orders ENABLE ROW LEVEL SECURITY;
SET ROLE alice; SELECT count(*) FROM shop.orders; RESET ROLE;

CREATE POLICY tenant_isolation ON shop.orders
    USING (tenant = current_setting('app.tenant', true));
SET ROLE alice;
SET app.tenant = 'acme';
SELECT * FROM shop.orders;
RESET ROLE;
```

```text
 count
-------
     0

 id | tenant | total
----+--------+-------
  1 | acme   |    10
```

Здесь `app.tenant` — пользовательский параметр, который ставит приложение. Учтите: любой, кто может выполнять произвольный SQL, может его поменять, поэтому это защита от ошибок в запросах, а не от злонамеренного клиента с прямым доступом.

Суперпользователи и роли с `BYPASSRLS` обходят RLS всегда. Владелец таблицы — тоже, пока не включён `FORCE`:

```sql
CREATE ROLE owner1 LOGIN;
GRANT USAGE, CREATE ON SCHEMA shop TO owner1;
ALTER TABLE shop.orders OWNER TO owner1;
SET ROLE owner1; SELECT count(*) FROM shop.orders; RESET ROLE;

ALTER TABLE shop.orders FORCE ROW LEVEL SECURITY;
SET ROLE owner1; SELECT count(*) FROM shop.orders; RESET ROLE;
```

```text
 count
-------
     2

 count
-------
     1
```

`USING` определяет, какие строки видны и изменяемы, `WITH CHECK` — какие можно записать. Если задан только `USING`, он действует и как проверка записи:

```sql
GRANT INSERT ON shop.orders TO app_read;
SET ROLE alice;
INSERT INTO shop.orders VALUES (3, 'globex', 1);
INSERT INTO shop.orders VALUES (4, 'acme', 1);
RESET ROLE;
```

```text
ERROR:  new row violates row-level security policy for table "orders"
INSERT 0 1
```

## Представления обходят RLS

Обычное представление проверяет права и политики от имени **своего владельца**. Если владелец обходит RLS, обходит и читатель:

```sql
CREATE VIEW shop.v AS SELECT * FROM shop.orders;   -- owned by the superuser
GRANT SELECT ON shop.v TO app_read;
SET ROLE alice; SELECT count(*) FROM shop.v; RESET ROLE;

ALTER VIEW shop.v SET (security_invoker = true);
SET ROLE alice; SELECT count(*) FROM shop.v; RESET ROLE;
```

```text
 count
-------
     3

 count
-------
     2
```

## SECURITY DEFINER

Такая функция выполняется с правами владельца. Обязательно фиксируйте `search_path` и ограничивайте `EXECUTE`, который по умолчанию есть у `PUBLIC`:

```sql
CREATE TABLE shop.secret (v text);
INSERT INTO shop.secret VALUES ('s3cr3t');
CREATE FUNCTION shop.peek() RETURNS text LANGUAGE sql SECURITY DEFINER
    SET search_path = shop, pg_temp
    AS 'SELECT v FROM secret';

SET ROLE alice; SELECT shop.peek(); RESET ROLE;
REVOKE EXECUTE ON FUNCTION shop.peek() FROM PUBLIC;
SET ROLE alice; SELECT shop.peek(); RESET ROLE;
```

```text
  peek
--------
 s3cr3t
ERROR:  permission denied for function peek
```

Подробнее о функциях — [модуль 07](../07-views-functions/advanced.ru.md).

## Инъекция в динамическом SQL

```sql
CREATE FUNCTION bad(t text) RETURNS bigint LANGUAGE plpgsql AS $$
DECLARE n bigint;
BEGIN EXECUTE 'SELECT count(*) FROM shop.orders WHERE tenant = ''' || t || '''' INTO n; RETURN n; END $$;
CREATE FUNCTION good(t text) RETURNS bigint LANGUAGE plpgsql AS $$
DECLARE n bigint;
BEGIN EXECUTE 'SELECT count(*) FROM shop.orders WHERE tenant = $1' INTO n USING t; RETURN n; END $$;

SELECT bad($$x' OR '1'='1$$), good($$x' OR '1'='1$$);
SELECT format('SELECT * FROM %I WHERE c = %L', 'odd name', $$O'Hara$$);
```

```text
 bad | good
-----+------
   3 |    0

                    format
----------------------------------------------
 SELECT * FROM "odd name" WHERE c = 'O''Hara'
```

Значения передавайте через `USING`, имена объектов — через `format('%I')`.

## Аутентификация и TLS

`pg_hba.conf` читается сверху вниз; применяется **первая** подходящая строка, без перехода к следующим при неудаче. Метод паролей — `scram-sha-256` (по умолчанию `password_encryption`). `trust` пускает без пароля.

```text
# TYPE     DATABASE  USER   ADDRESS        METHOD
hostssl    app       alice  10.0.0.0/8     scram-sha-256
host       all       all    0.0.0.0/0      reject
```

Для TLS серверу нужны `ssl = on`, сертификат и ключ (права на ключ `600`). Клиент выбирает проверку через `sslmode`:

| `sslmode` | Шифрование | Защита от подмены сервера |
|---|---|---|
| `disable` | нет | нет |
| `prefer` (по умолчанию) | возможно | нет |
| `require` | да | нет |
| `verify-ca` | да | зависит от политики CA |
| `verify-full` | да | да, сверяется и имя хоста |

В production используйте `verify-full`. Проверить своё соединение:

```sql
SELECT ssl, version FROM pg_stat_ssl WHERE pid = pg_backend_pid();
```

С `hostssl` в `pg_hba.conf` клиент с `sslmode=disable` получает `no pg_hba.conf entry for host ..., no encryption`.

## Лучшие практики

- Разделяйте роли: владелец схемы и миграций, роль приложения, роль чтения.
- Отзывайте лишнее у `PUBLIC`.
- Журналируйте подключения и изменения прав.
- Обновляйте минорные версии: в них исправления безопасности.

## Частые ошибки

- ❌ Включить RLS и тестировать суперпользователем → ✅ тестировать ролью приложения.
- ❌ `SECURITY DEFINER` без `search_path` → ✅ всегда задавать.
- ❌ `sslmode=require` как «защищено» → ✅ `verify-full`.

## Сравнение с другими треками

[Kubernetes RBAC](../../../kubernetes/overview.ru.md) тоже выдаёт права ролям, а [system design](../../../system-design/modules/15-security-architecture/overview.ru.md) описывает общие модели авторизации.

## Связанные материалы

- [Представления и функции](../07-views-functions/overview.ru.md)

## Источники

- [Row Security Policies](https://www.postgresql.org/docs/17/ddl-rowsecurity.html)
- [pg_hba.conf](https://www.postgresql.org/docs/17/auth-pg-hba-conf.html)
- [SSL Support in libpq](https://www.postgresql.org/docs/17/libpq-ssl.html)
