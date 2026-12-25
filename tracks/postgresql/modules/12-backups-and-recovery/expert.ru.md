---
title: "Резервные копии: экспертная теория"
lang: ru
track: postgresql
kind: module
doc: expert
slug: 12-backups-and-recovery
part: 3
tags: [backup,pg-dump,pg-basebackup,point-in-time-recovery,wal]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# Резервные копии: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Физическая копия работающего сервера несогласованна сама по себе: файлы читаются в разное время. Согласованность даёт проигрывание WAL, записанного за время копирования (страницы целиком защищает `full_page_writes = on`).

```mermaid
flowchart LR
  B["base backup"] --> R["recovery.signal"]
  A["WAL archive"] --> R
  R --> T["target: time / LSN / xid / name"]
  T --> N["new timeline"]
```

Каждое завершённое восстановление из архива начинает новую линию времени (timeline), поэтому WAL прежней истории не затирается.

## Справочник

### Форматы pg_dump

| `-F` | Формат | Восстановление | `-j` в дампе | Сжатие |
|---|---|---|---|---|
| `p` (по умолчанию) | SQL | `psql` | нет | нет |
| `c` | custom | `pg_restore`, выборочно | нет | да |
| `d` | directory | `pg_restore`, выборочно | да | да |
| `t` | tar | `pg_restore` | нет | нет |

### Ключи

| Ключ | Действие |
|---|---|
| `-s` / `--schema-only`, `-a` / `--data-only` | только структура или только данные |
| `-n`, `-N` / `-t`, `-T` | включить или исключить схемы / таблицы |
| `--clean --if-exists` | удалить объекты перед созданием |
| `-C` | команды создания базы |
| `--no-owner`, `--no-privileges` | без владельцев и прав |
| `--lock-wait-timeout` | не ждать блокировку бесконечно |

`pg_dump` читает серверы начиная с 9.2, но не новее своей мажорной версии. Загрузка в более старый сервер не гарантируется. Базу под восстановление создавайте из `template0`.

### Цели восстановления

| Параметр | Значение |
|---|---|
| `recovery_target_time` / `_lsn` / `_xid` / `_name` | не больше одного из них |
| `recovery_target = 'immediate'` | остановиться сразу после достижения согласованности |
| `recovery_target_inclusive` | `on` по умолчанию |
| `recovery_target_action` | `pause` по умолчанию; `promote`, `shutdown` |
| `recovery_target_timeline` | `latest` по умолчанию |
| `restore_command` | обязателен; ненулевой код, если файла нет |

### Инкрементальные копии (17)

```bash
psql -U postgres -c "ALTER SYSTEM SET summarize_wal = on" -c "SELECT pg_reload_conf()"
pg_basebackup -U postgres -D /tmp/full -c fast
psql -U postgres -d shop -c "INSERT INTO c VALUES (4,'inc')"
pg_basebackup -U postgres -D /tmp/inc --incremental=/tmp/full/backup_manifest -c fast
pg_combinebackup /tmp/full /tmp/inc -o /tmp/combined
du -sh /tmp/full /tmp/inc /tmp/combined
```

```text
67.8M   /tmp/full
28.8M   /tmp/inc
67.8M   /tmp/combined
```

Размеры у вас будут другими. `summarize_wal` по умолчанию `off`; сводки WAL по умолчанию хранятся 10 дней (`wal_summary_keep_time`). Для восстановления нужна вся цепочка, и PostgreSQL за ней не следит.

### Что ещё стоит знать

- `archive_timeout` (по умолчанию `0`) принудительно переключает сегмент, ограничивая потерю при редкой записи.
- `archive_library` — альтернатива `archive_command`; задать оба нельзя.
- Копия на уровне файловой системы без `pg_basebackup` пригодна только при остановленном сервере или атомарном снимке всех томов сразу.
- Готовые инструменты поверх этих механизмов: pgBackRest, Barman, WAL-G.

## Подвохи

### -t восстанавливает таблицу без ключей

Показано в [продвинутой теории](advanced.ru.md): `\d c` после `pg_restore -t c` не содержит первичного ключа.

### Повторное восстановление даёт полубазу

Без `--single-transaction` `pg_restore` продолжает после ошибок и в конце сообщает `errors ignored on restore: 9`.

### Дамп без ролей

`GRANT SELECT ... TO app` из дампа упадёт на новом сервере, пока роль `app` не создана.

### recovery_target_action по умолчанию pause

Без `promote` сервер остановится на цели в режиме только для чтения и будет ждать `pg_wal_replay_resume()`.

## Компромиссы и альтернативы

| | Логическая | Физическая + WAL |
|---|---|---|
| RPO | момент дампа | секунды или минуты |
| Восстановление | долго на больших базах (индексы строятся заново) | быстрее |
| Выборочность | таблица, схема | только кластер |
| Переход между версиями | да | нет |

## Вопросы с собеседований

**1. Чем логическая копия отличается от физической?**

<details><summary>Ответ</summary>

Объекты и данные одной базы против файлов всего кластера.

</details>

**2. Согласован ли `pg_dump` при идущей записи?**

<details><summary>Ответ</summary>

Да, это снимок на момент старта.

</details>

**3. Подвох: есть ли в `pg_dump` роли?**

<details><summary>Ответ</summary>

Нет, нужен `pg_dumpall --globals-only`.

</details>

**4. Что нужно для PITR?**

<details><summary>Ответ</summary>

Физическая копия, непрерывный архив WAL с момента копии, `restore_command` и `recovery.signal`.

</details>

**5. Заменяет ли репликация бэкап?**

<details><summary>Ответ</summary>

Нет: ошибки реплицируются.

</details>

**6. Что такое RPO и RTO?**

<details><summary>Ответ</summary>

Допустимая потеря данных и допустимое время восстановления.

</details>

**7. Зачем новая линия времени?**

<details><summary>Ответ</summary>

Чтобы WAL после восстановления не затёр прежнюю историю и можно было восстановиться снова.

</details>

**8. Требования к `archive_command`?**

<details><summary>Ответ</summary>

Ноль только при успехе, не перезаписывать существующий файл.

</details>

**9. Что произойдёт, если архивирование сломалось?**

<details><summary>Ответ</summary>

WAL накапливается в `pg_wal`; при заполнении диска сервер остановится.

</details>

**10. Что нужно после логического восстановления?**

<details><summary>Ответ</summary>

`ANALYZE`, проверка ролей и последовательности, сверка данных.

</details>

**11. Что даёт инкрементальная копия и чем рискует?**

<details><summary>Ответ</summary>

Меньший объём; без любой копии цепочки восстановить нельзя.

</details>

## Чек-лист code review

- Восстановление из копии регулярно проверяется, а не только её создание.
- Копия включает роли и табличные пространства (`pg_dumpall --globals-only`), а не только базу.
- Копии хранятся отдельно от сервера базы и защищены от удаления той же учётной записью.
- Заданы допустимая потеря данных и время восстановления, и способ копирования им отвечает.
- Скрипт восстановления останавливается на первой ошибке и пишет в пустую базу.

## Шпаргалка

- `pg_dump -Fc`, `pg_restore -d`.
- `pg_dumpall --globals-only`.
- `pg_basebackup -X stream`, `pg_verifybackup`.
- PITR: `restore_command`, цель, `recovery.signal`.

## Связанные материалы

- [Репликация](../11-replication/overview.ru.md)
- [Мультирегион и восстановление](../../../system-design/modules/16-multi-region-and-dr/overview.ru.md)

## Источники

- [Backup and Restore](https://www.postgresql.org/docs/17/backup.html)
- [Recovery Target settings](https://www.postgresql.org/docs/17/runtime-config-wal.html)
- [File System Level Backup](https://www.postgresql.org/docs/17/backup-file.html)
- [pg_combinebackup](https://www.postgresql.org/docs/17/app-pgcombinebackup.html)
