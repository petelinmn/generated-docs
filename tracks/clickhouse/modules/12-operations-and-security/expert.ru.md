---
title: "Эксплуатация и безопасность: экспертная теория"
lang: ru
track: clickhouse
kind: module
doc: expert
slug: 12-operations-and-security
part: 3
tags: [clickhouse, rbac, row-level-security, quotas, backup-restore, monitoring, upgrades]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Эксплуатация и безопасность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Объекты доступа живут в двух местах: в файлах конфигурации (`users.xml`, только чтение из SQL) и в SQL-хранилище на диске сервера или в Keeper. `ON CLUSTER` или хранилище в Keeper нужны, чтобы пользователи были одинаковы на всех узлах.

Права проверяются при анализе запроса; политика строк добавляется как фильтр при чтении таблицы. Запросы пользователей с политиками не могут пользоваться частью оптимизаций, например мгновенным `count()`.

`BACKUP` копирует неизменяемые части и метаданные, не останавливая запись: в копию попадает состояние на момент начала для каждой таблицы, но не согласованный снимок нескольких таблиц сразу.

Пароли в тексте запросов маскируются в журналах:

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("DROP USER IF EXISTS demo_masked")
client.command("CREATE USER demo_masked IDENTIFIED BY 'Learn-Pass-2026!'")
client.command("SYSTEM FLUSH LOGS")
logged = client.command("SELECT query FROM system.query_log "
                        "WHERE query LIKE 'CREATE USER demo_masked%' AND type = 'QueryFinish' "
                        "ORDER BY event_time_microseconds DESC LIMIT 1")
print("Learn-Pass" in logged)
client.command("DROP USER demo_masked")
```

```text
False
```

## Справочник

### Объекты доступа

| Объект | Команды | Назначение |
|---|---|---|
| Пользователь | `CREATE/ALTER/DROP USER` | вход, ограничения по адресам (`HOST`), срок действия (`VALID UNTIL`) |
| Роль | `CREATE ROLE`, `GRANT роль TO` | набор прав |
| Права | `GRANT`, `REVOKE` | `SELECT`, `INSERT`, `ALTER …`, `CREATE …`, `DROP …`, источники (`S3`, `FILE`, `URL`) |
| Политика строк | `CREATE ROW POLICY` | фильтр чтения |
| Профиль настроек | `CREATE SETTINGS PROFILE` | значения и ограничения настроек |
| Квота | `CREATE QUOTA` | потребление за интервал |

Просмотр: `SHOW GRANTS FOR …`, `SHOW CREATE USER …`, таблицы `system.users`, `system.roles`, `system.grants`, `system.row_policies`, `system.quotas_usage`.

### Режимы readonly

| `readonly` | Что разрешено |
|---|---|
| 0 | всё, что разрешают права |
| 1 | только чтение; настройки менять нельзя |
| 2 | только чтение; настройки менять можно (кроме самой `readonly`) |

### Резервные копии

| Форма | Смысл |
|---|---|
| `BACKUP TABLE t TO File('x.zip')` | в разрешённый каталог (`backups.allowed_path`) |
| `… TO Disk('d', 'path')` | на диск из `backups.allowed_disk` |
| `… TO S3('url', 'key', 'secret')` | в объектное хранилище |
| `BACKUP DATABASE db`, `BACKUP ALL` | больший объём |
| `TABLE t PARTITIONS '202610'` | отдельные партиции |
| `SETTINGS base_backup = …` | инкрементальная |
| `ASYNC` | в фоне, статус в `system.backups` |
| `RESTORE TABLE t AS t2 FROM …` | восстановить под другим именем |

По умолчанию `RESTORE` отказывается писать в непустую таблицу:

```python
import re
import uuid

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_keep (id UInt32) ENGINE = MergeTree ORDER BY id")
client.command("INSERT INTO demo_keep VALUES (1)")
backup = f"File('keep_{uuid.uuid4().hex}.zip')"
client.command(f"BACKUP TABLE default.demo_keep TO {backup}")

for query in [f"RESTORE TABLE default.demo_keep FROM {backup}",
              f"BACKUP TABLE default.demo_keep TO {backup}"]:
    try:
        client.command(query)
    except Exception as error:
        print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
CANNOT_RESTORE_TABLE
BACKUP_ALREADY_EXISTS
```

## Подвохи

### readonly = 1 ломает клиентов, передающих настройки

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

admin.command("DROP USER IF EXISTS demo_ro")
admin.command(f"CREATE USER demo_ro IDENTIFIED BY '{PASSWORD}' SETTINGS readonly = 1")
admin.command("GRANT SELECT ON default.demo_sales TO demo_ro")

try:
    connect("demo_ro").query("SELECT count() FROM demo_sales", settings={"max_threads": 1})
except Exception as error:
    print(type(error).__name__ + ":", error)
```

```text
ProgrammingError: Setting max_threads is readonly
```

Драйверы и BI-инструменты часто задают настройки сами. Им подходит `readonly = 2`.

### Права на колонки и `count()`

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
attempt(analyst, "SELECT count() FROM demo_sales")
attempt(analyst, "SELECT count() FROM demo_sales WHERE card LIKE '4%'")
```

```text
[(2,)]
ACCESS_DENIED
```

Обычный `count()` разрешён, а фильтр по закрытой колонке — нет: иначе её значения можно было бы подобрать по счётчикам.

### Слабый пароль принимается

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("DROP USER IF EXISTS demo_weak")
client.command("CREATE USER demo_weak IDENTIFIED BY 'x'")
print(client.command("SELECT count() FROM system.users WHERE name = 'demo_weak'"))
client.command("DROP USER demo_weak")
```

```text
1
```

Требования к сложности по умолчанию не заданы; их настраивают в серверной конфигурации (`password_complexity`).

### Права не следуют за переименованием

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

admin.command("DROP TABLE IF EXISTS demo_sales_v2")
admin.command("RENAME TABLE demo_sales TO demo_sales_v2")
attempt(connect("demo_analyst"), "SELECT id FROM demo_sales_v2")
admin.command("RENAME TABLE demo_sales_v2 TO demo_sales")
```

```text
ACCESS_DENIED
```

Права выдаются по имени объекта. При переименовании и подмене таблиц их нужно выдать на новое имя.

## Компромиссы и альтернативы

- Пользователи в `users.xml` удобны для автоматизации конфигурации, SQL-объекты — для повседневного управления.
- Строгие лимиты защищают сервер и иногда обрывают законный запрос.
- Политики строк позволяют одну таблицу на всех арендаторов, но ошибка в них открывает чужие данные; отдельные базы изолируют надёжнее.
- LTS даёт спокойствие, `stable` — свежие возможности и частые обновления.

## Вопросы с собеседований

**1. Как организовать права для команды?**

<details><summary>Ответ</summary>

Роли по функциям (чтение, загрузка, администрирование), пользователи получают роли; права описываются кодом.

</details>

**2. Чем профиль настроек отличается от квоты?**

<details><summary>Ответ</summary>

Профиль действует на каждый запрос, квота считает суммарное потребление за интервал.

</details>

**3. Как дать доступ только к своим строкам?**

<details><summary>Ответ</summary>

Политика строк для роли или пользователя.

</details>

**4. Как отдать агрегат без доступа к таблице?**

<details><summary>Ответ</summary>

Представление с `SQL SECURITY DEFINER` и право `SELECT` только на него.

</details>

**5. Почему репликация не копия?**

<details><summary>Ответ</summary>

Удаления и порча реплицируются тоже.

</details>

**6. Что такое инкрементальная копия?**

<details><summary>Ответ</summary>

Копия, сохраняющая только отсутствующее в базовой; для восстановления нужна цепочка.

</details>

**7. Какие метрики важнее всего?**

<details><summary>Ответ</summary>

Свободное место, число частей, отставание и readonly реплик, память, ошибки и длительность запросов, застрявшие мутации.

</details>

**8. Как обновить кластер без простоя?**

<details><summary>Ответ</summary>

По одной реплике, проверяя репликацию, после тестов на копии и чтения changelog.

</details>

**9. Что делает настройка `compatibility`?**

<details><summary>Ответ</summary>

Возвращает значения настроек по умолчанию, действовавшие в указанной версии.

</details>

**10. Что проверить после восстановления?**

<details><summary>Ответ</summary>

Число строк и контрольные агрегаты, наличие представлений, словарей и прав, работу приложения.

</details>

## Шпаргалка

| Хочу | Как |
|---|---|
| Роль с чтением | `CREATE ROLE r; GRANT SELECT ON db.* TO r` |
| Права пользователя | `SHOW GRANTS FOR u` |
| Только свои строки | `CREATE ROW POLICY … USING … TO r` |
| Лимиты запроса | `CREATE SETTINGS PROFILE` |
| Лимит за час | `CREATE QUOTA` |
| Копия | `BACKUP DATABASE db TO …` |
| Восстановление | `RESTORE DATABASE db FROM …` |
| Проверка живости | `GET /ping` |

## Связанные материалы

- [Принцип наименьших привилегий](../../../system-design/modules/15-security-architecture/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [ClickHouse: Access control and account management](https://clickhouse.com/docs/operations/access-rights)
- [ClickHouse: GRANT](https://clickhouse.com/docs/sql-reference/statements/grant)
- [ClickHouse: Backup and restore](https://clickhouse.com/docs/operations/backup)
- [ClickHouse: Constraints on settings](https://clickhouse.com/docs/operations/settings/constraints-on-settings)
- [ClickHouse: Upgrading](https://clickhouse.com/docs/operations/update)
