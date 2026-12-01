---
title: "sqlcmd: базовая теория"
lang: ru
track: mssql
kind: library
doc: basics
slug: sqlcmd
part: 1
tags: [mssql,sqlcmd,cli,scripting]
versions: "sqlcmd (ODBC) 18.6, SQL Server 2022"
status: draft
updated: 2026-12-01
---

# sqlcmd: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

`sqlcmd` — консольный клиент. Есть два варианта: на ODBC (входит в инструменты SQL Server и пакет `mssql-tools`) и на Go (`go-sqlcmd`). Примеры проверены на ODBC-варианте из учебного контейнера.

## Запуск

```bash
docker exec -it learn-mssql /opt/mssql-tools18/bin/sqlcmd -C -I -S localhost -U sa -P 'Learn_Passw0rd!'
```

| Ключ | Назначение |
|---|---|
| `-S` | сервер |
| `-U`, `-P` | логин и пароль |
| `-d` | база |
| `-C` | доверять сертификату сервера |
| `-I` | `SET QUOTED_IDENTIFIER ON` (в ODBC-варианте по умолчанию `OFF`) |
| `-Q` | выполнить запрос и выйти |
| `-i` | выполнить файл |

В интерактивном режиме пакет отправляет `GO`, выход — `exit`.

## Источники

- [sqlcmd utility](https://learn.microsoft.com/sql/tools/sqlcmd/sqlcmd-utility)

## Связанные материалы

- [Основы SQL Server](../../modules/01-mssql-basics/overview.ru.md)
