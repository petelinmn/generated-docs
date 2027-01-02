---
title: "Практикум: Курсоры и Shared Pool"
lang: ru
track: oracle
kind: module
doc: practice
slug: 07-cursors-and-shared-pool
part: 2
tags: [oracle, shared-pool, parsing, bind-variable, adaptive-cursor-sharing, cursor-sharing]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Практикум: Курсоры и Shared Pool

🌐 **Русский** · [English](practice.en.md)

Тысяча одинаковых запросов с разными числами сравнивается с одним запросом с переменной: сколько раз сервер разбирает текст и сколько это стоит.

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
sq <<'EOT'
CREATE TABLE t (id NUMBER PRIMARY KEY, status VARCHAR2(10), pad VARCHAR2(50));
INSERT INTO t SELECT level, CASE WHEN level <= 100 THEN 'error' ELSE 'ok' END, RPAD('x', 50, 'x') FROM dual CONNECT BY level <= 100000;
COMMIT;
CREATE INDEX ix_status ON t (status);
EXEC DBMS_STATS.GATHER_TABLE_STATS(USER, 'T', method_opt => 'FOR ALL COLUMNS SIZE 1 FOR COLUMNS SIZE 254 status')
EOT
```

## Часть 1. Текст должен совпадать

```bash
sq <<'EOT'
SELECT COUNT(*) AS n FROM t WHERE id = 1;
select count(*) as n from t where id = 1;
SELECT COUNT(*) AS n FROM t WHERE id = 1;
SELECT executions, sql_text FROM v$sql WHERE UPPER(sql_text) LIKE 'SELECT COUNT(*) AS N FROM T WHERE ID%' ORDER BY executions DESC;
EOT
```

```text
N
1
N
1
N
1
EXECUTIONS,SQL_TEXT
2,SELECT COUNT(*) AS n FROM t WHERE id = 1
1,select count(*) as n from t where id = 1
```

**Проверка:** запросы с одинаковым смыслом хранятся дважды: отличается регистр букв.

## Часть 2. Числа в тексте и переменные

```bash
sq <<'EOT'
DECLARE
  n NUMBER; t0 NUMBER;
  FUNCTION hard RETURN NUMBER IS v NUMBER; BEGIN SELECT value INTO v FROM v$mystat JOIN v$statname USING (statistic#) WHERE name = 'parse count (hard)'; RETURN v; END;
  PROCEDURE run (bind BOOLEAN) IS h NUMBER := hard; BEGIN
    t0 := DBMS_UTILITY.GET_TIME;
    FOR i IN 1..3000 LOOP
      IF bind THEN EXECUTE IMMEDIATE 'SELECT COUNT(pad) FROM t WHERE id = :1' INTO n USING i;
      ELSE EXECUTE IMMEDIATE 'SELECT COUNT(pad) FROM t WHERE id = ' || i INTO n; END IF;
    END LOOP;
    DBMS_OUTPUT.PUT_LINE(CASE WHEN bind THEN 'variable' ELSE 'literal' END || ': hard parses ' || (hard - h) || ', ' || (DBMS_UTILITY.GET_TIME - t0) * 10 || ' ms');
  END;
BEGIN run(FALSE); run(TRUE); END;
/
EOT
```

```text
literal: hard parses 3005, 5700 ms
variable: hard parses 1, 50 ms
```

**Проверка:** с числами в тексте каждый запрос разбирается заново.

## Часть 3. Найти такие запросы

```bash
sq <<'EOT'
SELECT COUNT(*) AS copies, MIN(SUBSTR(sql_text, 1, 45)) AS example FROM v$sql WHERE parsing_schema_name = 'LEARN' AND force_matching_signature > 0 GROUP BY force_matching_signature HAVING COUNT(*) > 100;
EOT
```

```text
COPIES,EXAMPLE
546,SELECT COUNT(pad) FROM t WHERE id = 2455
```

## Часть 4. Инъекция

```bash
sq <<'EOT'
DECLARE n NUMBER; input VARCHAR2(50) := 'x'' OR ''1''=''1';
BEGIN
  EXECUTE IMMEDIATE 'SELECT COUNT(*) FROM t WHERE status = ''' || input || '''' INTO n; DBMS_OUTPUT.PUT_LINE('glued: ' || n);
  EXECUTE IMMEDIATE 'SELECT COUNT(*) FROM t WHERE status = :1' INTO n USING input; DBMS_OUTPUT.PUT_LINE('variable: ' || n);
END;
/
EOT
```

```text
glued: 100000
variable: 0
```

**Проверка:** склеенный текст вернул всю таблицу, переменная — ничего.

## Часть 5. Один текст, разные планы

```bash
sq <<'EOT'
VARIABLE s VARCHAR2(10)
EXEC :s := 'error'
SELECT COUNT(pad) AS n FROM t WHERE status = :s;
EXEC :s := 'ok'
SELECT COUNT(pad) AS n FROM t WHERE status = :s;
SELECT COUNT(pad) AS n FROM t WHERE status = :s;
SELECT COUNT(pad) AS n FROM t WHERE status = :s;
SELECT child_number, executions, is_bind_aware, is_shareable, buffer_gets, CASE WHEN plan_hash_value = FIRST_VALUE(plan_hash_value) OVER (ORDER BY child_number) THEN 'index' ELSE 'other' END AS plan FROM v$sql WHERE sql_text = 'SELECT COUNT(pad) AS n FROM t WHERE status = :s' ORDER BY child_number;
EOT
```

```text
N
100
N
99900
N
99900
N
99900
CHILD_NUMBER,EXECUTIONS,IS_BIND_AWARE,IS_SHAREABLE,BUFFER_GETS,PLAN
0,2,N,N,1084,index
1,2,Y,Y,1952,other
```

**Проверка:** первый план построен для редкого значения. Заметив разницу, сервер завёл второй план для частого (`IS_BIND_AWARE = Y`).

## Часть 6. Открытые курсоры

```bash
sq <<'EOT'
DECLARE TYPE list IS TABLE OF INTEGER; c list := list(); e VARCHAR2(200);
BEGIN
  BEGIN
    FOR i IN 1..1000 LOOP c.EXTEND; c(i) := DBMS_SQL.OPEN_CURSOR; DBMS_SQL.PARSE(c(i), 'SELECT id FROM t WHERE id = ' || i, DBMS_SQL.NATIVE); END LOOP;
  EXCEPTION WHEN OTHERS THEN e := SQLERRM;
  END;
  FOR i IN 1..c.COUNT LOOP IF DBMS_SQL.IS_OPEN(c(i)) THEN DBMS_SQL.CLOSE_CURSOR(c(i)); END IF; END LOOP;
  DBMS_OUTPUT.PUT_LINE('stopped at cursor ' || c.COUNT || ': ' || e);
END;
/
EOT
```

```text
stopped at cursor 299: ORA-01000: maximum open cursors for session exceeded Potential Leaked SQL_ID:
```

Незакрытые курсоры исчерпывают предел сеанса `open_cursors`. Увеличение предела лишь откладывает ошибку: курсоры нужно закрывать.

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
