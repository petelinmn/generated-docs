---
title: "Практикум: Multitenant и обновления"
lang: ru
track: oracle
kind: module
doc: practice
slug: 15-multitenant-and-upgrades
part: 3
tags: [oracle, multitenant, cdb, pdb, upgrade, patching, release-update]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Практикум: Multitenant и обновления

🌐 **Русский** · [English](practice.en.md)

Внутри одного сервера создаются, копируются и переносятся отдельные базы (PDB).

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны Docker, терминал bash (в Windows — Git Bash) и около 3 ГБ памяти. Первый запуск занимает около минуты. Функция `sq` выполняет SQL пользователем `learn`, `dba` — администратором; обе печатают таблицы в виде CSV, чтобы вывод был коротким.

```bash
PW=Learn_Passw0rd1
docker run -d --name oracle-practice -e ORACLE_PWD=$PW container-registry.oracle.com/database/free:latest-lite >/dev/null
SET='SET FEEDBACK OFF SERVEROUTPUT ON LONG 2000
SET MARKUP CSV ON QUOTE OFF'
sq() { { echo "$SET"; cat; } | MSYS_NO_PATHCONV=1 docker exec -i oracle-practice sqlplus -S "${WHO:-learn}/$PW@//localhost:1521/FREEPDB1" | sed '/^ *$/d'; }
dba() { { echo "$SET"; echo "ALTER SESSION SET CONTAINER = ${PDB:-FREEPDB1};"; cat; } | MSYS_NO_PATHCONV=1 docker exec -i oracle-practice sqlplus -S / as sysdba | sed '/^ *$/d'; }
until docker logs oracle-practice 2>&1 | grep -q 'DATABASE IS READY TO USE'; do sleep 3; done
dba <<EOT
CREATE TABLESPACE users DATAFILE '/opt/oracle/oradata/FREE/FREEPDB1/users01.dbf' SIZE 100M AUTOEXTEND ON;
CREATE USER learn IDENTIFIED BY $PW DEFAULT TABLESPACE users QUOTA UNLIMITED ON users;
GRANT CREATE SESSION, CREATE TABLE, CREATE VIEW, CREATE SEQUENCE, CREATE PROCEDURE, CREATE TRIGGER, SELECT ANY DICTIONARY TO learn;
EOT
sq <<< "SELECT USER, SYS_CONTEXT('USERENV', 'CON_NAME') AS pdb FROM dual;"
```

```text
USER,PDB
LEARN,FREEPDB1
```

```bash
root() { PDB='CDB$ROOT' dba; }
pdbs() { root <<< 'SELECT con_id, name, open_mode FROM v$pdbs ORDER BY con_id;'; }
pdbs
```

```text
CON_ID,NAME,OPEN_MODE
2,PDB$SEED,READ ONLY
3,FREEPDB1,READ WRITE
```

## Часть 1. Новая база

```bash
root <<EOT
CREATE PLUGGABLE DATABASE shop ADMIN USER shop_admin IDENTIFIED BY $PW FILE_NAME_CONVERT = ('pdbseed', 'shop');
ALTER PLUGGABLE DATABASE shop OPEN;
ALTER PLUGGABLE DATABASE shop SAVE STATE;
EOT
pdbs
PDB=shop dba <<'EOT'
CREATE TABLE system.orders (id NUMBER);
INSERT INTO system.orders VALUES (1);
COMMIT;
SELECT COUNT(*) AS orders FROM system.orders;
EOT
dba <<< "SELECT COUNT(*) AS orders FROM system.orders;"
```

```text
CON_ID,NAME,OPEN_MODE
2,PDB$SEED,READ ONLY
3,FREEPDB1,READ WRITE
4,SHOP,READ WRITE
ORDERS
1
SELECT COUNT(*) AS orders FROM system.orders
                                      *
ERROR at line 1:
ORA-00942: table or view "SYSTEM"."ORDERS" does not exist
Help: https://docs.oracle.com/error-help/db/ora-00942/
```

**Проверка:** база создана из шаблона за секунды, а соседняя `FREEPDB1` её таблиц не видит. `SAVE STATE` откроет её после перезапуска.

## Часть 2. Копия

```bash
root <<'EOT'
CREATE PLUGGABLE DATABASE shop_test FROM shop FILE_NAME_CONVERT = ('/shop/', '/shop_test/');
ALTER PLUGGABLE DATABASE shop_test OPEN;
EOT
PDB=shop_test dba <<< "DELETE FROM system.orders;
COMMIT;
SELECT COUNT(*) AS in_copy FROM system.orders;"
PDB=shop dba <<< "SELECT COUNT(*) AS in_original FROM system.orders;"
```

```text
IN_COPY
0
IN_ORIGINAL
1
```

**Проверка:** копия создана с работающей базы, изменения в ней оригинал не затронули.

## Часть 3. Пределы

```bash
PDB=shop_test dba <<'EOT'
ALTER SYSTEM SET sga_target = 300M;
ALTER PLUGGABLE DATABASE STORAGE (MAXSIZE 2G);
SELECT name, value / 1048576 AS mb FROM v$parameter WHERE name = 'sga_target';
EOT
```

```text
NAME,MB
sga_target,300
```

## Часть 4. Общие и локальные пользователи

```bash
root <<EOT
CREATE USER boss IDENTIFIED BY $PW;
CREATE USER c##boss IDENTIFIED BY $PW CONTAINER = ALL;
GRANT CREATE SESSION TO c##boss CONTAINER = ALL;
SELECT con_id, username FROM cdb_users WHERE username IN ('C##BOSS', 'LEARN') ORDER BY 1, 2;
EOT
```

```text
CREATE USER boss IDENTIFIED BY Learn_Passw0rd1
            *
ERROR at line 1:
ORA-65096: common user or role name must start with prefix C##
Help: https://docs.oracle.com/error-help/db/ora-65096/
CON_ID,USERNAME
1,C##BOSS
3,C##BOSS
3,LEARN
4,C##BOSS
5,C##BOSS
```

**Проверка:** имя без приставки в корневой базе отклонено. Общий пользователь с `C##` есть во всех базах, `LEARN` — только в своей.

## Часть 5. Отключить и подключить

Так базу переносят на другой сервер, в том числе более новой версии.

```bash
root <<'EOT'
ALTER PLUGGABLE DATABASE shop CLOSE IMMEDIATE;
ALTER PLUGGABLE DATABASE shop UNPLUG INTO '/opt/oracle/oradata/shop.xml';
DROP PLUGGABLE DATABASE shop KEEP DATAFILES;
BEGIN DBMS_OUTPUT.PUT_LINE('compatible: ' || CASE WHEN DBMS_PDB.CHECK_PLUG_COMPATIBILITY('/opt/oracle/oradata/shop.xml', 'SHOP') THEN 'yes' ELSE 'no' END); END;
/
CREATE PLUGGABLE DATABASE shop USING '/opt/oracle/oradata/shop.xml' NOCOPY TEMPFILE REUSE;
ALTER PLUGGABLE DATABASE shop OPEN;
EOT
PDB=shop dba <<< "SELECT COUNT(*) AS orders FROM system.orders;"
```

```text
compatible: yes
ORDERS
1
```

**Проверка:** данные на месте: файлы не копировались, менялось только описание базы.

## Часть 6. Удалить

```bash
root <<'EOT'
ALTER PLUGGABLE DATABASE shop_test CLOSE IMMEDIATE;
DROP PLUGGABLE DATABASE shop_test INCLUDING DATAFILES;
EOT
pdbs
```

```text
CON_ID,NAME,OPEN_MODE
2,PDB$SEED,READ ONLY
3,FREEPDB1,READ WRITE
6,SHOP,READ WRITE
```

> ⚠️ Проверить: `INCLUDING DATAFILES` удаляет файлы базы безвозвратно.

## Убрать за собой

```bash
docker rm -f -v oracle-practice
```

```text
oracle-practice
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
