---
title: "Эксплуатация и безопасность: базовая теория"
lang: ru
track: clickhouse
kind: module
doc: basics
slug: 12-operations-and-security
part: 3
tags: [clickhouse, rbac, row-level-security, quotas, backup-restore, monitoring, upgrades]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Эксплуатация и безопасность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы ClickHouse](../01-clickhouse-basics/basics.ru.md) · **Время:** ~1 ч

## Пользователи, роли и права

Управлять доступом можно SQL-командами, если у администратора включён `access_management` (в официальном Docker-образе у `default` он включён). Схема: роль получает права, пользователь получает роль.

```python
import re

import clickhouse_connect

admin = clickhouse_connect.get_client(host="localhost", port=8123)
PASSWORD = "Learn-Pass-2026!"  # learning server only


def connect(user):
    return clickhouse_connect.get_client(host="localhost", port=8123,
                                         username=user, password=PASSWORD)


def attempt(client, query):
    try:
        print(client.query(query).result_rows)
    except Exception as error:
        print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))


admin.command("CREATE OR REPLACE TABLE demo_sales (id UInt32, region String, card String) "
              "ENGINE = MergeTree ORDER BY id")
admin.command("INSERT INTO demo_sales VALUES (1, 'eu', '4111'), (2, 'us', '4222')")

admin.command("DROP USER IF EXISTS demo_analyst")
admin.command("CREATE ROLE OR REPLACE demo_reader")
admin.command("GRANT SELECT(id, region) ON default.demo_sales TO demo_reader")
admin.command(f"CREATE USER demo_analyst IDENTIFIED WITH sha256_password BY '{PASSWORD}'")
admin.command("GRANT demo_reader TO demo_analyst")

analyst = connect("demo_analyst")
attempt(analyst, "SELECT id, region FROM demo_sales ORDER BY id")
attempt(analyst, "SELECT * FROM demo_sales")
attempt(analyst, "DROP TABLE demo_sales")
```

```text
[(1, 'eu'), (2, 'us')]
ACCESS_DENIED
ACCESS_DENIED
```

Аналитик читает две колонки; `SELECT *` и `DROP` отклонены. Права выдаются на базу, таблицу или отдельные колонки.

## Где хранить пароли

Пароли хранятся в виде хешей (`sha256_password`, `bcrypt_password`) или проверяются внешней системой (LDAP, Kerberos, сертификаты). Пользователь `default` без пароля, доступный по сети, — открытая дверь: задай пароль или запрети ему сетевой доступ. Учти, что порты 8123 и 9000 передают данные без шифрования; снаружи используют 8443 и 9440 с TLS.

## Первая резервная копия

`BACKUP` и `RESTORE` — встроенные команды. Простейший приёмник — файл в каталоге копий сервера; имя существующей копии повторно использовать нельзя, поэтому здесь оно уникально.

```python
import uuid

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_notes (id UInt32) ENGINE = MergeTree ORDER BY id")
client.command("INSERT INTO demo_notes VALUES (1), (2), (3)")

backup = f"File('notes_{uuid.uuid4().hex}.zip')"
client.command(f"BACKUP TABLE default.demo_notes TO {backup}")

client.command("DROP TABLE demo_notes SYNC")
client.command(f"RESTORE TABLE default.demo_notes FROM {backup}")
print(client.command("SELECT count() FROM demo_notes"))
```

```text
3
```

Копия на тех же дисках спасает только от ошибок людей. Настоящая копия уезжает на другое хранилище, например `TO S3(…)`.

## Ошибки новичка

- Давать приложению `GRANT ALL ON *.*`.
- Оставлять `default` без пароля на сетевом интерфейсе.
- Хранить копии на том же сервере.
- Не проверять восстановление.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Аутентификация и пароли](../../../cryptography/modules/04-password-storage/basics.ru.md)

## Источники

- [ClickHouse: Access control and account management](https://clickhouse.com/docs/operations/access-rights)
- [ClickHouse: GRANT](https://clickhouse.com/docs/sql-reference/statements/grant)
- [ClickHouse: Backup and restore](https://clickhouse.com/docs/operations/backup)
