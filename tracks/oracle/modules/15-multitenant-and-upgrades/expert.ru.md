---
title: "Multitenant и обновления: экспертная теория"
lang: ru
track: oracle
kind: module
doc: expert
slug: 15-multitenant-and-upgrades
part: 3
tags: [oracle, multitenant, cdb, pdb, upgrade, patching, release-update]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Multitenant и обновления: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Ресурсы

Новая PDB:

```sql
CREATE PLUGGABLE DATABASE learnpdb ADMIN USER pdbadmin IDENTIFIED BY <password>
  FILE_NAME_CONVERT = ('pdbseed', 'learnpdb');
ALTER PLUGGABLE DATABASE learnpdb OPEN;
SELECT name, open_mode FROM v$pdbs WHERE name = 'LEARNPDB';
```

```sql
ALTER SESSION SET CONTAINER = learnpdb;
ALTER SYSTEM SET cpu_count = 1;
SELECT name, value, ispdb_modifiable FROM v$parameter WHERE name IN ('cpu_count', 'sga_target', 'compatible') ORDER BY name;
ALTER SESSION SET CONTAINER = CDB$ROOT;
```

```text
Session altered.

System altered.

NAME                                          VALUE                ISPDB
--------------------------------------------- -------------------- -----
compatible                                    23.6.0               FALSE
cpu_count                                     1                    TRUE
sga_target                                    0                    TRUE

Session altered.
```

`ISPDB_MODIFIABLE = TRUE` — параметр можно задать в PDB. Распределение CPU и памяти между PDB настраивают планы Resource Manager.

`COMPATIBLE` задаёт, какие форматы на диске разрешены; после повышения вернуть прежнее значение нельзя.

## Версии и патчи

```sql
SELECT SYS_CONTEXT('USERENV', 'CON_NAME') AS container, cdb FROM v$database;
SELECT TO_CHAR(con_id) AS con_id, name, open_mode FROM v$pdbs ORDER BY v$pdbs.con_id;
SELECT version_full FROM v$instance;
```

```sql
SELECT comp_id, version, status FROM dba_registry WHERE comp_id IN ('CATALOG', 'CATPROC') ORDER BY comp_id;
```

```text
COMP_ID                        VERSION                        STATUS
------------------------------ ------------------------------ ----------
CATALOG                        23.0.0.0.0                     VALID
CATPROC                        23.0.0.0.0                     VALID
```

| Что | Как часто | Инструмент |
|---|---|---|
| Release Update (патч) | ежеквартально | `opatch`, затем `datapatch` |
| смена релиза | по плану поддержки | AutoUpgrade |
| перенос PDB в новый релиз | по необходимости | unplug/plug, `autoupgrade` |

```text
java -jar autoupgrade.jar -config upgrade.cfg -mode analyze
java -jar autoupgrade.jar -config upgrade.cfg -mode deploy
```

> ⚠️ Проверить: патчи и AutoUpgrade здесь не запускались; порядок описан по документации.

## Подготовка обновления

Проверить поддержку приложений и драйверов, выполнить `analyze`, сохранить планы запросов (SQL Plan Management), иметь резервную копию и guaranteed restore point, прорепетировать на копии, замерить нагрузку до и после.

## Уборка

```sql
ALTER PLUGGABLE DATABASE learnmoved CLOSE IMMEDIATE;
DROP PLUGGABLE DATABASE learnmoved INCLUDING DATAFILES;
ALTER PLUGGABLE DATABASE learnpdb CLOSE IMMEDIATE;
DROP PLUGGABLE DATABASE learnpdb INCLUDING DATAFILES;
SELECT name FROM v$pdbs ORDER BY con_id;
```

```text
ALTER PLUGGABLE DATABASE learnmoved CLOSE IMMEDIATE
*
ERROR at line 1:
ORA-65011: Pluggable database LEARNMOVED does not exist.
Help: https://docs.oracle.com/error-help/db/ora-65011/

DROP PLUGGABLE DATABASE learnmoved INCLUDING DATAFILES
*
ERROR at line 1:
ORA-65011: Pluggable database LEARNMOVED does not exist.
Help: https://docs.oracle.com/error-help/db/ora-65011/

Pluggable database altered.

Pluggable database dropped.

NAME
---------------------------------------------
PDB$SEED
FREEPDB1
LEARNCLONE
```

## Справочник

| Команда | Действие |
|---|---|
| `CREATE PLUGGABLE DATABASE … ADMIN USER` | из seed |
| `… FROM pdb` | клон |
| `ALTER PLUGGABLE DATABASE … OPEN`, `CLOSE` | открыть, закрыть |
| `… SAVE STATE` | открывать после перезапуска |
| `… UNPLUG INTO` | отключить |
| `… USING 'file.xml'` | подключить |
| `DROP PLUGGABLE DATABASE … INCLUDING DATAFILES` | удалить с файлами |
| `ALTER SESSION SET CONTAINER` | сменить контейнер |

| Уровень | Общее или своё |
|---|---|
| процессы, SGA, redo | общие на CDB |
| словарь приложения, пользователи, данные | свои в PDB |
| undo | обычно свой в PDB (local undo) |

## Подвохи

### Подвох 1. PDB закрыта после перезапуска

Без `SAVE STATE` её нужно открыть руками.

### Подвох 2. `DROP … INCLUDING DATAFILES`

Удаляет файлы безвозвратно.

### Подвох 3. Ограничение редакции

Число PDB зависит от редакции и лицензии: в Enterprise Edition без опции Multitenant их ограниченное число, Free тоже имеет лимиты.

## Чек-лист code review

- [ ] Приложение подключается к сервису своей PDB
- [ ] Состояние PDB сохранено
- [ ] Клоны с персональными данными замаскированы
- [ ] Перед обновлением есть копия и точка восстановления
- [ ] Обновление прорепетировано
- [ ] После патча выполнен `datapatch`

## Вопросы с собеседований

**1. Что такое CDB и PDB?**

<details><summary>Ответ</summary>

Контейнер и подключаемые базы в нём.

</details>

**2. Что такое seed?**

<details><summary>Ответ</summary>

Шаблон для новых PDB.

</details>

**3. Общий против локального пользователя?**

<details><summary>Ответ</summary>

Во всех контейнерах против одного.

</details>

**4. Как перенести PDB?**

<details><summary>Ответ</summary>

Unplug и plug, или удалённое клонирование.

</details>

**5. Подвох: общий ли redo у PDB?**

<details><summary>Ответ</summary>

Да, один на CDB.

</details>

**6. Что такое `SAVE STATE`?**

<details><summary>Ответ</summary>

Запоминание режима открытия.

</details>

**7. Release Update против upgrade?**

<details><summary>Ответ</summary>

Патч в пределах релиза против перехода на новый.

</details>

**8. Что такое AutoUpgrade?**

<details><summary>Ответ</summary>

Инструмент, анализирующий и выполняющий обновление.

</details>

**9. Зачем `COMPATIBLE`?**

<details><summary>Ответ</summary>

Управляет форматами; назад не понизить.

</details>

**10. Чем сохранить планы при обновлении?**

<details><summary>Ответ</summary>

SQL Plan Management.

</details>

## Шпаргалка

```text
ALTER SESSION SET CONTAINER = pdb;
CREATE PLUGGABLE DATABASE ... [FROM ... | USING ...]
OPEN; SAVE STATE
patch: opatch + datapatch
upgrade: autoupgrade analyze -> deploy
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Multitenant Administrator's Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/multi/index.html)
- [Database Upgrade Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/upgrd/index.html)
