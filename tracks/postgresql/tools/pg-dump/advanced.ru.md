---
title: "pg_dump: продвинутая теория"
lang: ru
track: postgresql
kind: library
doc: advanced
slug: pg-dump
part: 2
tags: [pg-dump,pg-restore,backup]
versions: "PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# pg_dump: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Отбор объектов

```bash
pg_dump --schema-only -t 'items*'          # pattern: items, items2, ...
pg_dump --data-only --inserts -t items     # INSERT instead of COPY
pg_dump --exclude-table-data=items2 -Fc -f x.dump   # structure yes, rows no
pg_dump -t nope                            # error: no matching tables were found
```

Шаблон берите в кавычки, чтобы оболочка не раскрыла `*`. `--inserts` медленнее восстанавливается, но переносимее.

## Архив как источник

```bash
pg_restore -l x.dump                       # table of contents
pg_restore -f - -t items --data-only lab.dump   # print SQL instead of connecting
```

В `x.dump` из примера нет записи `TABLE DATA` для `items2`.

## Роли

```bash
pg_dumpall --roles-only --no-role-passwords
```

Без `--no-role-passwords` вывод содержит хэши паролей.

## Частые ошибки

- ❌ Не проверять код возврата → ✅ в скриптах `set -e` и пробное восстановление.
- ❌ Писать поверх единственной копии → ✅ новое имя файла.

## Источники

- [pg_restore](https://www.postgresql.org/docs/17/app-pgrestore.html)
- [pg_dumpall](https://www.postgresql.org/docs/17/app-pg-dumpall.html)
