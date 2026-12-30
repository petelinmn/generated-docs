---
title: "Безопасность"
lang: ru
track: postgresql
kind: module
doc: overview
slug: 13-security
part: 3
levels: [1, 2, 3, 4]
tags: [security,roles,privileges,row-level-security,tls,sql-injection]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-12-30
---

# Безопасность

🌐 **Русский** · [English](overview.en.md)

## Коротко

Безопасность PostgreSQL строится слоями: подключение, аутентификация, привилегии ролей, защита строк и шифрование канала.

## Ключевые идеи

- Пользователи и группы — роли.
- Нужны права и на схему, и на объект; будущие объекты — через default privileges.
- RLS без политик запрещает всё; суперпользователи его обходят.
- Представления и `SECURITY DEFINER` действуют с правами владельца.
- Значения передают параметрами.
- `scram-sha-256` и `sslmode=verify-full`.

## Минимальный пример

```sql
CREATE ROLE reader NOLOGIN;
GRANT USAGE ON SCHEMA public TO reader;
GRANT SELECT ON ALL TABLES IN SCHEMA public TO reader;
```

## Когда применять, а когда нет

- ✅ Минимальные привилегии — всегда.
- ✅ RLS — многоарендные данные, как дополнительный слой.
- ❌ RLS на параметре сессии против клиента, который сам пишет SQL.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | роли, привилегии, default privileges |
| [2. Продвинутая теория](advanced.ru.md) | RLS, представления, `SECURITY DEFINER`, инъекции, TLS |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn postgresql 13-security level 5` |
| 6. Тесты | ещё не созданы — `/learn postgresql 13-security level 6` |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [01 · Основы](../01-postgresql-basics/overview.ru.md), [07 · Представления и функции](../07-views-functions/overview.ru.md)
- Дальше: следующий модуль [дорожной карты PostgreSQL](../../overview.ru.md)
- То же в других треках: [безопасность в system design](../../../system-design/modules/15-security-architecture/overview.ru.md)
- [Рецепт: безопасная конфигурация](../../recipes/configuration/overview.ru.md)
- [MSSQL: безопасность](../../../mssql/modules/13-security/overview.ru.md)
- Теория шифрования: [симметричное шифрование](../../../cryptography/modules/03-symmetric-encryption/overview.ru.md)
- Доступ и эксплуатация в ClickHouse: [Эксплуатация и безопасность](../../../clickhouse/modules/12-operations-and-security/overview.ru.md)
- Безопасность приложений: [Инъекции](../../../application-security/modules/02-injection/overview.ru.md)
- [Oracle: безопасность](../../../oracle/modules/14-security/overview.ru.md)
