---
title: "Практикум: Высокая доступность"
lang: ru
track: mssql
kind: module
doc: practice
slug: 11-high-availability
part: 3
tags: [mssql,high-availability,always-on,replication,log-shipping,failover]
versions: "SQL Server 2022"
status: draft
updated: 2027-01-02
---

# Практикум: Высокая доступность

🌐 **Русский** · [English](practice.en.md)

Два сервера объединяются в группу доступности: данные появляются на втором сервере сами, а затем роли меняются.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны Docker, терминал bash и около 4 ГБ памяти. `ACCEPT_EULA=Y` означает согласие с лицензией Microsoft, редакция Developer — только для разработки. Функция `q` выполняет SQL на выбранном сервере.

```bash
PW='Learn_Passw0rd!'
docker network create ha-net >/dev/null
for n in sql1 sql2; do docker run -d --name $n --hostname $n --network ha-net -e ACCEPT_EULA=Y -e MSSQL_PID=Developer -e MSSQL_ENABLE_HADR=1 -e MSSQL_MEMORY_LIMIT_MB=2048 -e "MSSQL_SA_PASSWORD=$PW" mcr.microsoft.com/mssql/server:2022-latest >/dev/null; done
q() { { cat; printf '\nGO\n'; } | MSYS_NO_PATHCONV=1 docker exec -i $1 /opt/mssql-tools18/bin/sqlcmd -C -I -W -S localhost -U sa -P "$PW" -d "${2:-master}" | tr -d '\r' | sed '/^$/d; /^Processed /d; /^(.* rows* affected)$/d'; }
for n in sql1 sql2; do until q $n <<< "SELECT 1" 2>/dev/null | grep -q 1; do sleep 2; done; done
q sql1 <<< "SELECT SERVERPROPERTY('IsHadrEnabled') AS hadr"
```

```text
hadr
----
1
```

## Часть 1. Доверие между серверами

Серверы узнают друг друга по сертификату: он создаётся на первом и копируется на второй.

```bash
q sql1 <<'EOT'
CREATE MASTER KEY ENCRYPTION BY PASSWORD = 'Learn_Key_Passw0rd!';
CREATE CERTIFICATE ha_cert WITH SUBJECT = 'ha';
BACKUP CERTIFICATE ha_cert TO FILE = '/var/opt/mssql/data/ha.cer' WITH PRIVATE KEY (FILE = '/var/opt/mssql/data/ha.pvk', ENCRYPTION BY PASSWORD = 'Learn_Key_Passw0rd!');
EOT
for f in ha.cer ha.pvk; do MSYS_NO_PATHCONV=1 docker exec sql1 cat /var/opt/mssql/data/$f | MSYS_NO_PATHCONV=1 docker exec -i sql2 sh -c "cat > /var/opt/mssql/data/$f"; done
q sql2 <<'EOT'
CREATE MASTER KEY ENCRYPTION BY PASSWORD = 'Learn_Key_Passw0rd!';
CREATE CERTIFICATE ha_cert FROM FILE = '/var/opt/mssql/data/ha.cer' WITH PRIVATE KEY (FILE = '/var/opt/mssql/data/ha.pvk', DECRYPTION BY PASSWORD = 'Learn_Key_Passw0rd!');
EOT
for n in sql1 sql2; do q $n <<< "CREATE ENDPOINT ha STATE = STARTED AS TCP (LISTENER_PORT = 5022) FOR DATABASE_MIRRORING (ROLE = ALL, AUTHENTICATION = CERTIFICATE ha_cert, ENCRYPTION = REQUIRED ALGORITHM AES)"; done
```

## Часть 2. Группа

```bash
q sql1 <<'EOT'
CREATE DATABASE shop;
ALTER DATABASE shop SET RECOVERY FULL;
BACKUP DATABASE shop TO DISK = '/var/opt/mssql/data/shop.bak' WITH INIT;
EOT
q sql1 <<'EOT'
CREATE AVAILABILITY GROUP ag WITH (CLUSTER_TYPE = NONE) FOR DATABASE shop REPLICA ON
 N'sql1' WITH (ENDPOINT_URL = 'tcp://sql1:5022', AVAILABILITY_MODE = SYNCHRONOUS_COMMIT, FAILOVER_MODE = MANUAL, SEEDING_MODE = AUTOMATIC, SECONDARY_ROLE (ALLOW_CONNECTIONS = ALL)),
 N'sql2' WITH (ENDPOINT_URL = 'tcp://sql2:5022', AVAILABILITY_MODE = SYNCHRONOUS_COMMIT, FAILOVER_MODE = MANUAL, SEEDING_MODE = AUTOMATIC, SECONDARY_ROLE (ALLOW_CONNECTIONS = ALL));
EOT
q sql2 <<'EOT'
ALTER AVAILABILITY GROUP ag JOIN WITH (CLUSTER_TYPE = NONE);
ALTER AVAILABILITY GROUP ag GRANT CREATE ANY DATABASE;
EOT
state() { q $1 <<< "SELECT r.replica_server_name AS server, s.role_desc AS role, s.synchronization_health_desc AS health FROM sys.dm_hadr_availability_replica_states s JOIN sys.availability_replicas r ON r.replica_id = s.replica_id ORDER BY 1"; }
until [ "$(state sql1 | grep -c ' HEALTHY')" = 2 ]; do sleep 2; done; state sql1
```

```text
BACKUP DATABASE successfully processed 346 pages in 1.151 seconds (2.345 MB/sec).
server role health
------ ---- ------
sql1 PRIMARY HEALTHY
sql2 SECONDARY HEALTHY
```

## Часть 3. Данные на втором сервере

```bash
q sql1 shop <<< "CREATE TABLE orders (id int PRIMARY KEY); INSERT orders VALUES (1), (2)"
sleep 2; q sql2 shop <<< "SELECT COUNT(*) AS orders_on_second FROM orders"
q sql2 shop <<< "INSERT orders VALUES (3)"
```

```text
orders_on_second
----------------
2
Msg 3906, Level 16, State 2, Server sql2, Line 1
Failed to update database "shop" because the database is read-only.
```

**Проверка:** второй сервер отдаёт данные, но записывать в него нельзя.

## Часть 4. Отстающий сервер

```bash
docker stop sql2 >/dev/null
q sql1 shop <<< "INSERT orders VALUES (3); SELECT COUNT(*) AS orders FROM orders"
q sql1 <<< "SELECT r.replica_server_name AS server, d.synchronization_state_desc AS state FROM sys.dm_hadr_database_replica_states d JOIN sys.availability_replicas r ON r.replica_id = d.replica_id ORDER BY 1"
docker start sql2 >/dev/null
until [ "$(state sql1 | grep -c ' HEALTHY')" = 2 ]; do sleep 2; done
q sql2 shop <<< "SELECT COUNT(*) AS orders_on_second FROM orders"
```

```text
orders
------
3
server state
------ -----
sql1 SYNCHRONIZED
sql2 NOT SYNCHRONIZING
orders_on_second
----------------
3
```

**Проверка:** главный продолжал работать один, а вернувшийся сервер догнал его.

## Часть 5. Смена ролей

Без кластера роли меняет администратор: первый сервер отключается от записи, второй становится главным.

```bash
q sql1 <<< "ALTER AVAILABILITY GROUP ag OFFLINE"
q sql2 <<< "ALTER AVAILABILITY GROUP ag FORCE_FAILOVER_ALLOW_DATA_LOSS"      # DANGER: safe here only because both servers are synchronised
sleep 3; q sql2 shop <<< "INSERT orders VALUES (4); SELECT COUNT(*) AS orders FROM orders"
q sql1 <<< "ALTER AVAILABILITY GROUP ag SET (ROLE = SECONDARY)"
q sql1 <<< "ALTER DATABASE shop SET HADR RESUME"
until [ "$(state sql2 | grep -c ' HEALTHY')" = 2 ]; do sleep 2; done; state sql2
sleep 2; q sql1 shop <<< "SELECT COUNT(*) AS orders_on_first FROM orders"
```

```text
orders
------
4
server role health
------ ---- ------
sql1 SECONDARY HEALTHY
sql2 PRIMARY HEALTHY
orders_on_first
---------------
4
```

**Проверка:** запись принимает второй сервер, а первый стал его копией.

## Убрать за собой

```bash
docker rm -f -v sql1 sql2
docker network rm ha-net
```

```text
sql1
sql2
ha-net
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
