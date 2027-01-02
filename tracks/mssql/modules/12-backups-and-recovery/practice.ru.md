---
title: "Практикум: Резервные копии и восстановление"
lang: ru
track: mssql
kind: module
doc: practice
slug: 12-backups-and-recovery
part: 3
tags: [mssql,backup,restore,recovery-model,point-in-time-recovery]
versions: "SQL Server 2022"
status: draft
updated: 2027-01-02
---

# Практикум: Резервные копии и восстановление

🌐 **Русский** · [English](practice.en.md)

Таблица удаляется по ошибке, и база возвращается к моменту за секунду до этого.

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

## Часть 1. Полная копия

```bash
q <<'EOT'
ALTER DATABASE shop SET RECOVERY FULL;
CREATE TABLE orders (id int PRIMARY KEY, note varchar(30)); INSERT orders VALUES (1, 'before full');
GO
BACKUP DATABASE shop TO DISK = '/var/opt/mssql/data/full.bak' WITH INIT, CHECKSUM, COMPRESSION;
RESTORE VERIFYONLY FROM DISK = '/var/opt/mssql/data/full.bak' WITH CHECKSUM;
EOT
```

```text
BACKUP DATABASE successfully processed 386 pages in 0.956 seconds (3.150 MB/sec).
The backup set on file 1 is valid.
```

## Часть 2. Разностная копия и журнал

```bash
q <<'EOT'
INSERT orders VALUES (2, 'after full');
BACKUP DATABASE shop TO DISK = '/var/opt/mssql/data/diff.bak' WITH DIFFERENTIAL, INIT, CHECKSUM;
INSERT orders VALUES (3, 'after diff');
EOT
sleep 2; WHEN=$(q <<< "SET NOCOUNT ON; SELECT CONVERT(varchar(23), SYSDATETIME(), 126)" | tail -1); sleep 2
q <<< "DELETE FROM orders; SELECT COUNT(*) AS orders FROM orders"      # DANGER: the mistake
q <<< "BACKUP LOG shop TO DISK = '/var/opt/mssql/data/log.trn' WITH INIT, CHECKSUM"
```

```text
BACKUP DATABASE WITH DIFFERENTIAL successfully processed 106 pages in 0.315 seconds (2.616 MB/sec).
orders
------
0
BACKUP LOG successfully processed 11 pages in 0.132 seconds (0.621 MB/sec).
```

Время до ошибки сохранено в `WHEN`. В жизни его находят по журналам приложения.

## Часть 3. Восстановить рядом

```bash
DB=master q <<EOT
RESTORE DATABASE shop_copy FROM DISK = '/var/opt/mssql/data/full.bak' WITH MOVE 'shop' TO '/var/opt/mssql/data/copy.mdf', MOVE 'shop_log' TO '/var/opt/mssql/data/copy.ldf', NORECOVERY;
RESTORE DATABASE shop_copy FROM DISK = '/var/opt/mssql/data/diff.bak' WITH NORECOVERY;
RESTORE LOG shop_copy FROM DISK = '/var/opt/mssql/data/log.trn' WITH STOPAT = '$WHEN', RECOVERY;
EOT
DB=shop_copy q <<< "SELECT * FROM orders"
```

```text
RESTORE DATABASE successfully processed 386 pages in 0.469 seconds (6.421 MB/sec).
RESTORE DATABASE successfully processed 106 pages in 0.339 seconds (2.431 MB/sec).
RESTORE LOG successfully processed 11 pages in 0.445 seconds (0.184 MB/sec).
id note
-- ----
1 before full
2 after full
3 after diff
```

**Проверка:** вернулись все три строки, в том числе созданная после разностной копии.

## Часть 4. Вернуть данные

```bash
q <<< "INSERT orders SELECT * FROM shop_copy.dbo.orders; SELECT COUNT(*) AS orders FROM orders"
```

```text
orders
------
3
```

## Часть 5. Разрыв цепочки

```bash
q <<< "INSERT orders VALUES (4, 'x'); BACKUP LOG shop TO DISK = '/var/opt/mssql/data/log2.trn' WITH INIT; INSERT orders VALUES (5, 'y'); BACKUP LOG shop TO DISK = '/var/opt/mssql/data/log3.trn' WITH INIT" | grep -c processed
DB=master q <<'EOT' | grep -E 'Msg|too recent'
RESTORE DATABASE chain FROM DISK = '/var/opt/mssql/data/full.bak' WITH MOVE 'shop' TO '/var/opt/mssql/data/chain.mdf', MOVE 'shop_log' TO '/var/opt/mssql/data/chain.ldf', NORECOVERY;
RESTORE LOG chain FROM DISK = '/var/opt/mssql/data/log3.trn' WITH RECOVERY;
EOT
```

```text
2
Msg 4305, Level 16, State 1, Server mssql-practice, Line 2
The log in this backup set begins at LSN 42000000064800001, which is too recent to apply to the database. An earlier log backup that includes LSN 42000000042400…
Msg 3013, Level 16, State 1, Server mssql-practice, Line 2
```

**Проверка:** без промежуточной копии журнала следующая бесполезна: цепочка непрерывна или её нет.

## Часть 6. Хвост журнала

Файл данных пропал, а журнал цел: последние изменения ещё можно спасти.

```bash
q <<< "INSERT orders VALUES (6, 'last minute')"
DB=master q <<< "ALTER DATABASE shop SET OFFLINE WITH ROLLBACK IMMEDIATE"
MSYS_NO_PATHCONV=1 docker exec mssql-practice rm /var/opt/mssql/data/shop.mdf      # DANGER: a simulated disk failure
DB=master q <<'EOT' | grep -vE 'processed|Unable|File activation'
ALTER DATABASE shop SET ONLINE;
GO
BACKUP LOG shop TO DISK = '/var/opt/mssql/data/tail.trn' WITH NO_TRUNCATE, INIT;
RESTORE DATABASE shop FROM DISK = '/var/opt/mssql/data/full.bak' WITH NORECOVERY, REPLACE;
RESTORE LOG shop FROM DISK = '/var/opt/mssql/data/log.trn' WITH NORECOVERY;
RESTORE LOG shop FROM DISK = '/var/opt/mssql/data/log2.trn' WITH NORECOVERY;
RESTORE LOG shop FROM DISK = '/var/opt/mssql/data/log3.trn' WITH NORECOVERY;
RESTORE LOG shop FROM DISK = '/var/opt/mssql/data/tail.trn' WITH RECOVERY;
GO
SELECT id, note FROM shop.dbo.orders WHERE id >= 4;
EOT
```

```text
Msg 5120, Level 16, State 101, Server mssql-practice, Line 1
Msg 5181, Level 16, State 5, Server mssql-practice, Line 1
Could not restart database "shop". Reverting to the previous status.
Msg 5069, Level 16, State 1, Server mssql-practice, Line 1
ALTER DATABASE statement failed.
id note
-- ----
4 x
5 y
6 last minute
```

Первые ошибки ожидаемы: базу без файла данных открыть нельзя.

**Проверка:** строка 6 не попала ни в одну обычную копию, но спасена из хвоста журнала.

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
