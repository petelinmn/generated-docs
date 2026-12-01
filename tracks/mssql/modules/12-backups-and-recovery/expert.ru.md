---
title: "Резервные копии: экспертная теория"
lang: ru
track: mssql
kind: module
doc: expert
slug: 12-backups-and-recovery
part: 3
tags: [mssql,backup,restore,recovery-model,point-in-time-recovery]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Резервные копии: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Копии связаны номерами журнала (LSN). Полная копия не разрывает цепочку журнала, а переход в `SIMPLE` разрывает: после возврата в `FULL` нужна новая полная или разностная копия.

## Справочник

| Параметр | Назначение |
|---|---|
| `INIT` | перезаписать набор копий в файле |
| `CHECKSUM` | проверять и записывать контрольные суммы |
| `COMPRESSION` | сжатие |
| `COPY_ONLY` | внеплановая копия, не меняющая разностную базу |
| `STATS = 10` | ход выполнения |
| `NORECOVERY`, `RECOVERY`, `STANDBY` | состояние после восстановления |
| `MOVE`, `REPLACE` | пути файлов, перезапись |

| Команда | Что показывает |
|---|---|
| `RESTORE HEADERONLY` | наборы копий в файле |
| `RESTORE FILELISTONLY` | файлы базы |
| `RESTORE VERIFYONLY` | читаемость |
| `msdb.dbo.backupset` | историю |

```sql
SELECT type, COUNT(*) FROM msdb.dbo.backupset WHERE database_name = 'lab' GROUP BY type;
-- D = full, I = differential, L = log
SELECT log_reuse_wait_desc FROM sys.databases WHERE name = 'lab';
```

`log_reuse_wait_desc` объясняет, почему журнал не переиспользуется: `LOG_BACKUP`, `ACTIVE_TRANSACTION` и т. д.

## Подвохи

- Усадка журнала не решает причину его роста.
- Копия, снятая не по плану без `COPY_ONLY`, меняет базу для разностных копий.
- Зашифрованную копию или базу с TDE не восстановить без сертификата.
- Логины и задания не входят в копию пользовательской базы.

## Компромиссы

Частые копии журнала уменьшают потери; частые разностные — время восстановления. Сжатие экономит место ценой процессора.

## Вопросы с собеседований

**1. Какие модели восстановления есть?**

<details><summary>Ответ</summary>

`SIMPLE`, `FULL`, `BULK_LOGGED`.

</details>

**2. Что нужно для восстановления на момент времени?**

<details><summary>Ответ</summary>

Модель `FULL`, полная копия и непрерывные копии журнала.

</details>

**3. Разностная копия содержит изменения с какого момента?**

<details><summary>Ответ</summary>

С последней полной.

</details>

**4. Почему растёт журнал?**

<details><summary>Ответ</summary>

Нет копий журнала, долгая транзакция, отставшая реплика.

</details>

**5. Зачем `NORECOVERY`?**

<details><summary>Ответ</summary>

Чтобы применить следующие копии.

</details>

**6. Что такое хвост журнала?**

<details><summary>Ответ</summary>

Записи после последней копии журнала.

</details>

**7. Зачем `COPY_ONLY`?**

<details><summary>Ответ</summary>

Не нарушить схему разностных копий.

</details>

**8. Подвох: доказывает ли `VERIFYONLY`, что база восстановится?**

<details><summary>Ответ</summary>

Нет, нужно пробное восстановление и проверка.

</details>

**9. Что нужно для базы с TDE?**

<details><summary>Ответ</summary>

Сертификат с закрытым ключом.

</details>

**10. Что не входит в копию базы?**

<details><summary>Ответ</summary>

Объекты уровня экземпляра.

</details>

## Шпаргалка

- Полная → разностная → журналы.
- Хранить вне сервера.
- Регулярно восстанавливать на стенде.

## Источники

- [BACKUP](https://learn.microsoft.com/sql/t-sql/statements/backup-transact-sql?view=sql-server-ver16)
- [Copy-only backups](https://learn.microsoft.com/sql/relational-databases/backup-restore/copy-only-backups-sql-server?view=sql-server-ver16)
- [Transaction log architecture](https://learn.microsoft.com/sql/relational-databases/sql-server-transaction-log-architecture-and-management-guide?view=sql-server-ver16)

## Связанные материалы

- [Безопасность: TDE](../13-security/overview.ru.md)
