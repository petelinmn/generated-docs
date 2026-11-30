---
title: "Безопасная конфигурация: масштаб и краевые случаи"
lang: ru
track: postgresql
kind: recipe
doc: expert
slug: configuration
part: 3
tags: [configuration,connection-string,roles,security,secrets]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Безопасная конфигурация: масштаб и краевые случаи

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Приоритет источников

Параметры в строке подключения сильнее переменных окружения. Вместо `PGPASSWORD` можно использовать файл паролей `~/.pgpass` (на Unix права `0600`) или файл служб `pg_service.conf`.

## Ротация секретов

Чтобы сменить пароль без простоя, заведите две роли с `LOGIN`, обе — члены общей роли с правами: переключайте приложение на вторую, затем меняйте пароль первой. Существующие соединения смена пароля не разрывает.

## Пулеры

Внешний пулер в режиме транзакций не сохраняет состояние сессии: `SET`, временные таблицы и сессионные advisory locks ведут себя неожиданно. Настройки на роли (`ALTER ROLE ... SET`) применяются при открытии серверного соединения.

## Несколько хостов

libpq принимает список: `host=a,b port=5432,5432 target_session_attrs=read-write` — клиент найдёт узел, принимающий запись. Это не заменяет [failover](../../modules/11-replication/overview.ru.md).

## Разбор строки

```python
from psycopg import conninfo

print(conninfo.conninfo_to_dict(
    "postgresql://app:p%40ss@db.example:5432/shop?sslmode=verify-full&connect_timeout=5"))
```

```text
{'user': 'app', 'password': 'p@ss', 'connect_timeout': '5', 'dbname': 'shop', 'host': 'db.example', 'port': '5432', 'sslmode': 'verify-full'}
```

Такой словарь содержит пароль — не пишите его в лог.

## Вопросы с собеседований

**1. Где хранить пароль?**

<details><summary>Ответ</summary>

В хранилище секретов или переменных окружения среды; не в репозитории.

</details>

**2. Почему две роли для миграций и приложения?**

<details><summary>Ответ</summary>

Компрометация приложения не даёт менять или удалять схему.

</details>

**3. Подвох: сменили пароль — старые соединения отвалятся?**

<details><summary>Ответ</summary>

Нет, пароль проверяется при подключении.

</details>

**4. Что даёт `application_name`?**

<details><summary>Ответ</summary>

Идентификацию сессий в представлениях и логах.

</details>

## Связанные материалы

- [Эксплуатация](../../modules/14-operations/overview.ru.md)
- [Безопасность в system design](../../../system-design/modules/15-security-architecture/overview.ru.md)

## Источники

- [The Password File](https://www.postgresql.org/docs/17/libpq-pgpass.html)
- [The Connection Service File](https://www.postgresql.org/docs/17/libpq-pgservice.html)
- [Connection Strings](https://www.postgresql.org/docs/17/libpq-connect.html)
