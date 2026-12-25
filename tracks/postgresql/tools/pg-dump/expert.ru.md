---
title: "pg_dump: экспертная теория"
lang: ru
track: postgresql
kind: library
doc: expert
slug: pg-dump
part: 2
tags: [pg-dump,pg-restore,backup]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-25
---

# pg_dump: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Справочник

| Ключ | Действие |
|---|---|
| `-F p\|c\|d\|t` | формат |
| `-j N` | параллельный дамп (только `d`) |
| `-Z` | сжатие |
| `-s`, `-a` | структура, данные |
| `--section=pre-data\|data\|post-data` | часть дампа |
| `-n/-N`, `-t/-T` | схемы и таблицы |
| `--exclude-table-data` | без строк |
| `--clean`, `--if-exists`, `-C` | удаление и создание объектов |
| `--no-owner`, `-x` | без владельцев и прав |
| `--inserts`, `--column-inserts`, `--rows-per-insert` | `INSERT` вместо `COPY` |
| `--snapshot` | общий снимок с другой сессией |
| `--lock-wait-timeout` | предел ожидания блокировок |

| `pg_restore` | |
|---|---|
| `-d` | база назначения; без неё нужен `-f` |
| `-l`, `-L` | список и выборочный порядок |
| `-j N` | параллельное восстановление |
| `-1` | одна транзакция |
| `-e` | остановиться на первой ошибке |

## Подвохи

- `-t` не включает зависимости: восстановление части может не пройти.
- `pg_dump` не читает сервер новее своей мажорной версии.
- Свежие минорные версии добавляют в начало SQL-дампа команды `\restrict`/`\unrestrict` для `psql`: не удаляйте их и используйте актуальный `psql`.
- Статистики в дампе нет: после восстановления — `ANALYZE`.

## Вопросы с собеседований

**1. Какой формат позволяет `-j` при дампе?**

<details><summary>Ответ</summary>

Только directory.

</details>

**2. Как восстановить одну таблицу?**

<details><summary>Ответ</summary>

`pg_restore -t`, учитывая, что ключи и индексы не подтянутся, или список `-L`.

</details>

**3. Как перенести роли?**

<details><summary>Ответ</summary>

`pg_dumpall --globals-only` или `--roles-only`.

</details>

**4. Согласован ли дамп?**

<details><summary>Ответ</summary>

Да, снимок на момент старта.

</details>

## Чек-лист code review

- Код возврата проверяется, неудачный дамп не заменяет предыдущий.
- Роли и глобальные объекты выгружаются отдельно.
- Восстановление проверяется в пустой базе с остановкой на первой ошибке.
- Версия `pg_dump` не старше версии сервера.
- Файл копии с данными и хешами паролей защищён от посторонних.

## Шпаргалка

- `pg_dump -Fc`, `pg_restore -d`, `pg_restore -l`.

## Связанные материалы

- [Резервные копии](../../modules/12-backups-and-recovery/overview.ru.md)

## Источники

- [pg_dump](https://www.postgresql.org/docs/17/app-pgdump.html)
- [pg_restore](https://www.postgresql.org/docs/17/app-pgrestore.html)
