---
title: "Безопасная конфигурация: минимальное решение"
lang: ru
track: postgresql
kind: recipe
doc: basics
slug: configuration
part: 3
tags: [configuration,connection-string,roles,security,secrets]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Безопасная конфигурация: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [безопасность](../../modules/13-security/basics.ru.md) · **Время:** ~1 ч

Приложению нужны две вещи: собственная роль без лишних прав и строка подключения, не лежащая в коде.

## Строка подключения

Есть две равнозначные формы: URI и пары `ключ=значение`. Спецсимволы в URI кодируются (`@` → `%40`).

```text
postgresql://app:p%40ss@db.example:5432/shop?sslmode=verify-full&connect_timeout=5
host=db.example port=5432 dbname=shop user=app sslmode=verify-full
```

## Переменные окружения

libpq и [psycopg](../../libraries/psycopg/overview.ru.md) читают `PGHOST`, `PGPORT`, `PGDATABASE`, `PGUSER`, `PGPASSWORD`, `PGSSLMODE`, поэтому код может быть таким:

```python
import psycopg

with psycopg.connect() as conn:   # everything comes from PG* variables
    print(conn.execute("SELECT current_user").fetchone())
```

## Ошибки новичка

- ❌ Пароль в репозитории → ✅ секрет-хранилище или `.env` из `.gitignore`.
- ❌ Приложение под суперпользователем → ✅ отдельная роль.

## Связанные материалы

- [Безопасность](../../modules/13-security/overview.ru.md)

## Источники

- [Connection Strings](https://www.postgresql.org/docs/17/libpq-connect.html)
- [Environment Variables](https://www.postgresql.org/docs/17/libpq-envars.html)
