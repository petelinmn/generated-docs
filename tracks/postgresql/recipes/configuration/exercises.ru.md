---
title: "Упражнения: конфигурация"
lang: ru
track: postgresql
kind: recipe
doc: exercises
slug: configuration
part: 3
tags: [configuration,connection-string,roles,security,secrets]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Упражнения: конфигурация

🌐 **Русский** · [English](exercises.en.md)

> Роли из [production-решения](advanced.ru.md) уже созданы.

## 1. 🟢 Кто я?

**Задача:** выведите текущие пользователя, схему поиска и таймаут сессии.

<details><summary>Подсказка</summary>

`current_setting`.

</details>

<details><summary>Решение</summary>

```sql
SELECT current_user, current_setting('search_path'), current_setting('statement_timeout');
```

Подключитесь именно ролью `app` по сети: `SET ROLE` не применяет настройки роли.

</details>

## 2. 🟡 Роль только для чтения

**Задача:** добавьте `reporting` с чтением всех нынешних и будущих таблиц схемы `s`.

<details><summary>Подсказка</summary>

`GRANT` и default privileges от имени `migrator`.

</details>

<details><summary>Решение</summary>

```sql
CREATE ROLE reporting LOGIN PASSWORD 'r';
GRANT CONNECT ON DATABASE learn TO reporting;
GRANT USAGE ON SCHEMA s TO reporting;
GRANT SELECT ON ALL TABLES IN SCHEMA s TO reporting;
ALTER DEFAULT PRIVILEGES FOR ROLE migrator IN SCHEMA s GRANT SELECT ON TABLES TO reporting;
```

Пароль `r` — только для стенда.

</details>

## 3. 🔴 Разрешения для ротации

**Задача:** сделайте две login-роли, получающие права через общую роль.

<details><summary>Подсказка</summary>

Групповая `NOLOGIN`-роль.

</details>

<details><summary>Решение</summary>

```sql
CREATE ROLE app_rights NOLOGIN;
GRANT USAGE ON SCHEMA s TO app_rights;
GRANT SELECT, INSERT, UPDATE, DELETE ON ALL TABLES IN SCHEMA s TO app_rights;
CREATE ROLE app_blue LOGIN PASSWORD 'b' IN ROLE app_rights;
CREATE ROLE app_green LOGIN PASSWORD 'g' IN ROLE app_rights;
```

Настройки вроде `search_path` задаются на каждой login-роли: по членству они не наследуются.

</details>
