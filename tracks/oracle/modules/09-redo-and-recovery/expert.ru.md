---
title: "Redo и восстановление: экспертная теория"
lang: ru
track: oracle
kind: module
doc: expert
slug: 09-redo-and-recovery
part: 2
tags: [oracle, redo-log, checkpoint, archivelog, instance-recovery, commit]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Redo и восстановление: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Путь одного изменения

1. Серверный процесс блокирует строку и формирует вектор изменения.
2. Вектор попадает в redo log buffer, затем изменяются блоки undo и данных в кэше.
3. `COMMIT` записывает commit record и ждёт, пока `LGWR` сбросит буфер.
4. Блоки данных запишет `DBW0` позже, но не раньше соответствующего redo (write-ahead).

Контрольная точка (`CKPT`) отмечает, до какого номера изменения блоки уже на диске.

```sql
SELECT group#, bytes / 1024 / 1024 AS mb, members, status FROM v$log ORDER BY group#;
SELECT log_mode, force_logging FROM v$database;
```

## `NOLOGGING`

Прямая загрузка (`INSERT /*+ APPEND */`, `CREATE TABLE AS SELECT … NOLOGGING`) может почти не писать redo — тогда эти блоки не восстановить из журналов, и после неё нужна новая копия. Резервные базы требуют `FORCE LOGGING`.

## Справочник

| Файл | Содержимое | Потеря |
|---|---|---|
| данные | таблицы, индексы | восстановление из копии и redo |
| управляющий | структура и состояние базы | критична без копий |
| online redo | свежие изменения | потеря транзакций при потере всей группы |
| archived redo | история изменений | нельзя восстановить на момент |
| undo | прежние значения | ORA-ошибки, восстановление |

| Ожидание | Причина |
|---|---|
| `log file sync` | ждём записи при `COMMIT` |
| `log file parallel write` | сама запись `LGWR` |
| `log file switch (checkpoint incomplete)` | маленькие или малочисленные журналы |
| `log file switch (archiving needed)` | не успевает архивирование |

| Команда (DBA) | Действие |
|---|---|
| `ALTER SYSTEM SWITCH LOGFILE` | переключить журнал |
| `ALTER SYSTEM CHECKPOINT` | контрольная точка |
| `ALTER DATABASE ADD LOGFILE GROUP …` | добавить группу |

## Подвохи

### Подвох 1. `COMMIT` — не «запись данных»

На диске гарантирован только redo; блоки данных могут быть ещё в памяти.

### Подвох 2. Асинхронный `COMMIT`

`COMMIT WRITE BATCH NOWAIT` быстрее, но при сбое подтверждённая транзакция может пропасть.

### Подвох 3. Архивы заполнили диск

Изменения останавливаются (`archiver error`). Архивы удаляют через RMAN, а не руками.

## Чек-лист code review

- [ ] Рабочая база в `ARCHIVELOG`
- [ ] Redo и управляющие файлы мультиплексированы
- [ ] Размер журналов даёт редкие переключения
- [ ] Нет фиксаций по строке
- [ ] `NOLOGGING` согласован с резервным копированием
- [ ] Есть мониторинг места под архивы

## Вопросы с собеседований

**1. Что пишется при изменении строки?**

<details><summary>Ответ</summary>

Undo, redo (включая redo для undo), затем блоки в кэше.

</details>

**2. Когда транзакция считается зафиксированной?**

<details><summary>Ответ</summary>

Когда commit record записан в redo на диске.

</details>

**3. Что такое контрольная точка?**

<details><summary>Ответ</summary>

Отметка, до которой изменённые блоки записаны на диск.

</details>

**4. Этапы восстановления экземпляра?**

<details><summary>Ответ</summary>

Roll forward по redo, затем rollback по undo.

</details>

**5. Зачем `ARCHIVELOG`?**

<details><summary>Ответ</summary>

Восстановление на момент времени и горячие копии.

</details>

**6. Подвох: может ли незафиксированное изменение попасть в файл данных?**

<details><summary>Ответ</summary>

Да: `DBW0` может записать блок раньше `COMMIT`; откат сделает undo.

</details>

**7. Чем опасны маленькие журналы?**

<details><summary>Ответ</summary>

Частые переключения и ожидания.

</details>

**8. Что такое `log file sync`?**

<details><summary>Ответ</summary>

Ожидание записи redo при фиксации.

</details>

**9. Что делает `NOLOGGING`?**

<details><summary>Ответ</summary>

Уменьшает redo для прямой загрузки ценой невосстановимости.

</details>

**10. Почему `COMMIT` в цикле плох?**

<details><summary>Ответ</summary>

Много ожиданий и лишнего redo, нарушена атомарность.

</details>

## Шпаргалка

```text
redo first (write-ahead), data blocks later
COMMIT = redo on disk
recovery: roll forward (redo), then roll back (undo)
ARCHIVELOG for point-in-time recovery
no commit per row
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Database Concepts: Physical Storage Structures](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/physical-storage-structures.html)
- [Administrator's Guide: Managing the Redo Log](https://docs.oracle.com/en/database/oracle/oracle-database/26/admin/managing-the-redo-log.html)
- [Database Concepts: Oracle Instance](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/oracle-database-instance.html)
