---
title: "psql: продвинутая теория"
lang: ru
track: postgresql
kind: library
doc: advanced
slug: psql
part: 1
tags: [psql,cli,scripting]
versions: "PostgreSQL 17"
status: verified
updated: 2026-11-30
---

# psql: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Формат вывода для скриптов

```bash
psql -At -F, -c "select * from items order by id"
psql --csv -c "select * from items order by id"
```

```text
1,pen
2,ink

id,name
1,pen
2,ink
```

`-A` — без выравнивания, `-t` — только строки, `-F` — разделитель. `--csv` корректно экранирует значения, в отличие от `-F,`.

## Скрипты и коды возврата

По умолчанию `psql -f` **продолжает после ошибки и завершается с кодом 0**:

```bash
printf 'select 1;\nselect * from nope;\nselect 2;\n' > s.sql
psql -f s.sql; echo $?                       # runs "select 2" too, prints 0
psql -v ON_ERROR_STOP=1 -f s.sql; echo $?    # stops, prints 3
```

| Code | |
|---|---|
| 0 | нормальное завершение |
| 1 | собственная фатальная ошибка; так же при ошибке в `-c` |
| 2 | потеря соединения в неинтерактивном режиме |
| 3 | ошибка в скрипте при `ON_ERROR_STOP` |

Для CI и миграций: `psql -X -v ON_ERROR_STOP=1 -1 -f file.sql`. `-X` не читает `.psqlrc`, `-1` оборачивает всё в одну транзакцию.

## Переменные

```bash
psql -v col=name -v tbl=items -v val="O'Hara" <<'SQL'
SELECT :"col" FROM :"tbl" WHERE :"col" = :'val';
SELECT ':val' AS quoted;
SQL
```

`:'val'` подставляет литерал с экранированием, `:"col"` — идентификатор, `:var` — как есть (небезопасно). Внутри кавычек подстановки нет: второй запрос вернёт текст `:val`. В `-c` переменные не подставляются:

```bash
psql -v n=pen -c "select :'n'"   # ERROR: syntax error at or near ":"
```

## \copy

```bash
psql -c "\copy items to '/tmp/items.csv' with (format csv, header)"
psql -c "create table items2(like items)"
psql -c "\copy items2 from '/tmp/items.csv' with (format csv, header)"
```

`\copy` читает и пишет файл **на стороне клиента** с правами вашей ОС; серверный `COPY` с файлом работает на сервере и требует особых прав.

## Частые ошибки

- ❌ Скрипт без `ON_ERROR_STOP` в CI → ✅ всегда задавать.
- ❌ Пароль в командной строке → ✅ `PGPASSWORD` из секрета или `.pgpass`.

## Связанные материалы

- [Безопасная конфигурация](../../recipes/configuration/overview.ru.md)

## Источники

- [psql](https://www.postgresql.org/docs/17/app-psql.html)
