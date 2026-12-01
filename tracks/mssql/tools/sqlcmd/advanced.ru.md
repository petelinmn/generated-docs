---
title: "sqlcmd: продвинутая теория"
lang: ru
track: mssql
kind: library
doc: advanced
slug: sqlcmd
part: 1
tags: [mssql,sqlcmd,cli,scripting]
versions: "sqlcmd (ODBC) 18.6, SQL Server 2022"
status: draft
updated: 2026-12-01
---

# sqlcmd: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Скрипты и код возврата

По умолчанию после ошибки выполнение продолжается, а код возврата может быть 0. С `-b` `sqlcmd` останавливается и возвращает 1 — это нужно для CI.

Файл `s.sql`:

```sql
SELECT $(n) AS n;
GO
SELECT * FROM missing;
GO
SELECT 2;
```

```bash
sqlcmd -C -I -S localhost -U sa -i s.sql -v n=1; echo $?      # runs SELECT 2 too, exit 0
sqlcmd -C -I -S localhost -U sa -b -i s.sql -v n=1; echo $?   # stops at the error, exit 1
```

`-v` задаёт переменную `$(имя)`. Это текстовая подстановка: не передавайте в неё непроверенный ввод.

## Пароль не в командной строке

```bash
SQLCMDPASSWORD='...' sqlcmd -C -S localhost -U sa -Q "SELECT 7"
```

## Формат вывода

```bash
sqlcmd ... -h -1 -W -s "," -o out.csv -Q "SET NOCOUNT ON; SELECT 1, 2"
```

`-h -1` убирает заголовки, `-W` — хвостовые пробелы, `-s` задаёт разделитель, `-o` — файл. `-W` не сочетается с `-y` и `-Y`.

## Источники

- [sqlcmd utility](https://learn.microsoft.com/sql/tools/sqlcmd/sqlcmd-utility)

## Связанные материалы

- [Миграции схемы](../../recipes/schema-migrations/overview.ru.md)
