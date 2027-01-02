---
title: "Практикум: Безопасность"
lang: ru
track: mssql
kind: module
doc: practice
slug: 13-security
part: 3
tags: [mssql,security,roles,row-level-security,encryption,data-masking]
versions: "SQL Server 2022"
status: draft
updated: 2027-01-02
---

# Практикум: Безопасность

🌐 **Русский** · [English](practice.en.md)

У приложения появляется свой вход с минимальными правами. Проверяется, что оно может, чего не может и чьи строки видит.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны Docker, терминал bash (в Windows — Git Bash) и около 2 ГБ памяти. `ACCEPT_EULA=Y` означает согласие с лицензией Microsoft; редакция Developer — только для разработки. Функция `q` выполняет SQL в базе `shop` через `sqlcmd`.

```bash
PW='Learn_Passw0rd!'
docker run -d --name mssql-practice -e ACCEPT_EULA=Y -e MSSQL_PID=Developer -e MSSQL_MEMORY_LIMIT_MB=2048 -e "MSSQL_SA_PASSWORD=$PW" mcr.microsoft.com/mssql/server:2022-latest >/dev/null
q() { { cat; printf '\nGO\n'; } | MSYS_NO_PATHCONV=1 docker exec -i mssql-practice /opt/mssql-tools18/bin/sqlcmd -C -I -W -S localhost -U sa -P "$PW" -d "${DB:-shop}" | tr -d '\r' | sed '/^$/d; /^Processed /d; /^(.* rows* affected)$/d'; }
until echo "SELECT 1" | DB=master q 2>/dev/null | grep -q 1; do sleep 2; done
echo "CREATE DATABASE shop" | DB=master q
echo "SELECT SERVERPROPERTY('ProductMajorVersion') AS version, DB_NAME() AS db" | q
```

```text
version db
------- --
16 shop
```

## Часть 1. Вход и роль

```bash
q <<'EOT'
CREATE LOGIN app WITH PASSWORD = 'Learn_User_Passw0rd!';
CREATE USER app FOR LOGIN app;
GO
CREATE SCHEMA sales;
GO
CREATE TABLE sales.orders (id int PRIMARY KEY, tenant nvarchar(20), card char(16) MASKED WITH (FUNCTION = 'partial(0,"************",4)'));
INSERT sales.orders VALUES (1, N'acme', '4111111111111111'), (2, N'globex', '5500000000000004');
CREATE ROLE reader; GRANT SELECT ON SCHEMA::sales TO reader; ALTER ROLE reader ADD MEMBER app;
EOT
as_app() { { cat; printf '\nGO\n'; } | MSYS_NO_PATHCONV=1 docker exec -i mssql-practice /opt/mssql-tools18/bin/sqlcmd -C -I -W -S localhost -U app -P 'Learn_User_Passw0rd!' -d shop | tr -d '\r' | sed '/^$/d; /^Processed /d; /^(.* rows* affected)$/d'; }
as_app <<'EOT'
SELECT id, tenant, card FROM sales.orders;
GO
DELETE sales.orders;
GO
CREATE TABLE sales.x (id int);
EOT
```

```text
id tenant card
-- ------ ----
1 acme ************1111
2 globex ************0004
Msg 229, Level 14, State 5, Server mssql-practice, Line 1
The DELETE permission was denied on the object 'orders', database 'shop', schema 'sales'.
Msg 262, Level 14, State 1, Server mssql-practice, Line 1
CREATE TABLE permission denied in database 'shop'.
```

**Проверка:** читать можно, менять нельзя, номер карты закрыт маской.

## Часть 2. Маска — не защита

```bash
as_app <<< "SELECT id FROM sales.orders WHERE card LIKE '4111%'"
q <<< "DENY SELECT ON sales.orders (card) TO app"
as_app <<'EOT'
SELECT id FROM sales.orders WHERE card LIKE '4111%';
GO
SELECT COUNT(id) AS orders FROM sales.orders;
EOT
```

```text
id
--
1
Msg 230, Level 14, State 1, Server mssql-practice, Line 1
The SELECT permission was denied on the column 'card' of the object 'orders', database 'shop', schema 'sales'.
orders
------
2
```

**Проверка:** по закрытому маской столбцу можно искать и так подобрать значение. `DENY` запрещает столбец полностью.

## Часть 3. Процедура вместо прав

```bash
q <<'EOT'
CREATE PROCEDURE sales.cancel @id int AS BEGIN SET NOCOUNT ON; DELETE sales.orders WHERE id = @id; SELECT @@ROWCOUNT AS deleted; END;
GO
GRANT EXECUTE ON sales.cancel TO app;
INSERT sales.orders VALUES (3, N'acme', '4000000000000002');
EOT
as_app <<< "EXEC sales.cancel 3"
```

```text
deleted
-------
1
```

**Проверка:** удалять напрямую нельзя, но процедура удалила один заказ: права проверяются на неё.

## Часть 4. Только свои строки

```bash
q <<'EOT'
CREATE SCHEMA sec;
GO
CREATE FUNCTION sec.f (@tenant nvarchar(20)) RETURNS TABLE WITH SCHEMABINDING AS RETURN SELECT 1 AS ok WHERE @tenant = CAST(SESSION_CONTEXT(N'tenant') AS nvarchar(20));
GO
CREATE SECURITY POLICY sec.p ADD FILTER PREDICATE sec.f(tenant) ON sales.orders WITH (STATE = ON);
EOT
as_app <<'EOT'
SELECT COUNT(id) AS without_tenant FROM sales.orders;
EXEC sp_set_session_context N'tenant', N'acme', @read_only = 1;
SELECT id, tenant FROM sales.orders;
EXEC sp_set_session_context N'tenant', N'globex';
EOT
```

```text
without_tenant
--------------
0
id tenant
-- ------
1 acme
Msg 15664, Level 16, State 1, Server mssql-practice, Procedure sp_set_session_context, Line 1
Cannot set key 'tenant' in the session context. The key has been set as read_only for this session.
```

**Проверка:** без указания арендатора строк нет. С `@read_only` сменить его в том же соединении нельзя.

## Часть 5. Что кому разрешено

```bash
q <<'EOT'
SELECT p.name, d.permission_name, d.state_desc, IIF(d.class = 1, OBJECT_NAME(d.major_id), d.class_desc) AS target FROM sys.database_permissions d JOIN sys.database_principals p ON p.principal_id = d.grantee_principal_id WHERE p.name IN ('app', 'reader') ORDER BY 1, 2;
EOT
```

```text
name permission_name state_desc target
---- --------------- ---------- ------
app CONNECT GRANT DATABASE
app EXECUTE GRANT cancel
app SELECT DENY orders
reader SELECT GRANT SCHEMA
```

## Часть 6. Отозвать доступ

```bash
q <<< "ALTER LOGIN app DISABLE"
as_app <<< "SELECT 1" 2>&1 | grep -oE 'Login failed.*|Reason:.*'
```

```text
Login failed for user 'app'. Reason: The account is disabled..
```

## Убрать за собой

```bash
docker rm -f -v mssql-practice
```

```text
mssql-practice
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
