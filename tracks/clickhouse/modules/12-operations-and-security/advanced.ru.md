---
title: "Эксплуатация и безопасность: продвинутая теория"
lang: ru
track: clickhouse
kind: module
doc: advanced
slug: 12-operations-and-security
part: 3
tags: [clickhouse, rbac, row-level-security, quotas, backup-restore, monitoring, upgrades]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Эксплуатация и безопасность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Политики строк

**Политика строк (row policy)** добавляет к чтению фильтр для указанных ролей или пользователей.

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

admin.command("CREATE ROW POLICY OR REPLACE demo_eu ON default.demo_sales "
              "FOR SELECT USING region = 'eu' TO demo_reader")

attempt(connect("demo_analyst"), "SELECT id, region FROM demo_sales ORDER BY id")
attempt(admin, "SELECT count() FROM demo_sales")
```

```text
[(1, 'eu')]
[(2,)]
```

Аналитик видит только Европу, администратор — всё: по умолчанию пользователи, на которых политики таблицы не распространяются, читают все строки.

## Представления вместо прав на таблицу

Обычное представление проверяет права того, кто читает (`SQL SECURITY INVOKER`). С `SQL SECURITY DEFINER` оно читает от имени владельца: можно отдать агрегат, не открывая таблицу.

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

admin.command("DROP USER IF EXISTS demo_viewer")
admin.command(f"CREATE USER demo_viewer IDENTIFIED BY '{PASSWORD}'")
admin.command("CREATE OR REPLACE VIEW demo_invoker AS SELECT count() AS c FROM demo_sales")
admin.command("CREATE OR REPLACE VIEW demo_definer DEFINER = default SQL SECURITY DEFINER "
              "AS SELECT count() AS c FROM demo_sales")
admin.command("GRANT SELECT ON default.demo_invoker TO demo_viewer")
admin.command("GRANT SELECT ON default.demo_definer TO demo_viewer")

viewer = connect("demo_viewer")
attempt(viewer, "SELECT c FROM demo_invoker")
attempt(viewer, "SELECT c FROM demo_definer")
```

```text
ACCESS_DENIED
[(2,)]
```

## Профили настроек и квоты

**Профиль настроек** задаёт значения и ограничения (`MIN`, `MAX`, `READONLY`) для настроек запросов. **Квота** ограничивает суммарное потребление за интервал: число запросов, прочитанные строки, время.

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

admin.command("DROP QUOTA IF EXISTS demo_quota")
admin.command("CREATE SETTINGS PROFILE OR REPLACE demo_limits "
              "SETTINGS max_execution_time = 30 READONLY TO demo_reader")
admin.command("CREATE QUOTA demo_quota FOR INTERVAL 1 hour MAX queries = 3 TO demo_analyst")

analyst = connect("demo_analyst")
attempt(analyst, "SELECT getSetting('max_execution_time')")
attempt(analyst, "SELECT id FROM demo_sales SETTINGS max_execution_time = 600")
for _ in range(3):
    attempt(analyst, "SELECT count(id) FROM demo_sales")
admin.command("DROP QUOTA demo_quota")
```

```text
[(30.0,)]
SETTING_CONSTRAINT_VIOLATION
[(2,)]
[(2,)]
QUOTA_EXCEEDED
```

Изменить защищённую настройку нельзя, а после исчерпания квоты запросы отклоняются до конца интервала. Точный момент отказа зависит и от служебных запросов клиента при подключении, поэтому квоты не рассчитывают «впритык».

## Инкрементальные копии

С настройкой `base_backup` сохраняются только файлы, которых нет в базовой копии. Части неизменяемы, поэтому это эффективно. Для восстановления нужна вся цепочка.

```python
import uuid

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_log (id UInt32) ENGINE = MergeTree ORDER BY id")
client.command("DROP TABLE IF EXISTS demo_restored")
client.command("INSERT INTO demo_log VALUES (1), (2)")

tag = uuid.uuid4().hex
full, inc = f"File('full_{tag}.zip')", f"File('inc_{tag}.zip')"
client.command(f"BACKUP TABLE default.demo_log TO {full}")
client.command("INSERT INTO demo_log VALUES (3)")
client.command(f"BACKUP TABLE default.demo_log TO {inc} SETTINGS base_backup = {full}")

client.command(f"RESTORE TABLE default.demo_log AS default.demo_restored FROM {inc}")
print(client.command("SELECT count() FROM demo_restored"))
```

```text
3
```

Копировать можно `TABLE`, `DATABASE`, отдельные партиции или `ALL`; длинные копии запускают с `ASYNC` и следят за `system.backups`.

## Мониторинг

| Где | Что смотреть |
|---|---|
| `system.metrics` | текущие значения: запросы, соединения, `ReadonlyReplica` |
| `system.events` | счётчики с запуска |
| `system.asynchronous_metrics` | `MaxPartCountForPartition`, `ReplicasMaxAbsoluteDelay`, память ОС |
| `system.errors` | счётчики ошибок по кодам |
| `system.processes`, `system.merges`, `system.mutations` | что идёт сейчас |
| `system.disks` | свободное место |
| `/ping`, `/replicas_status` | проверки для балансировщика |

Метрики в формате Prometheus отдаёт сам сервер, если включить секцию `prometheus` в конфигурации:

```xml
<clickhouse>
  <prometheus>
    <endpoint>/metrics</endpoint>
    <port>9363</port>
    <metrics>true</metrics>
    <events>true</events>
    <asynchronous_metrics>true</asynchronous_metrics>
  </prometheus>
</clickhouse>
```

Тревоги, окупающиеся первыми: свободное место, число частей в партиции, реплики только для чтения и отставание, застрявшие мутации, ошибки вставки.

## Обновление

- `stable` выходят примерно раз в месяц, поддерживаются три последних; `lts` — дважды в год, поддержка год.
- Перед обновлением прочитать changelog всех пропускаемых версий и проверить на копии.
- Реплики обновляют по одной. Версии с разницей больше года в одном кластере не держат.
- Откат возможен не всегда: после использования новых возможностей он может не сработать.
- Настройка `compatibility = '24.8'` возвращает прежние значения по умолчанию на время перехода.

## Лучшие практики

- Отдельные пользователи для загрузки, дашбордов, аналитиков и администрирования.
- Права только через роли, описанные кодом (миграциями).
- Лимиты на всех, кто пишет запросы руками.
- Копии на другое хранилище и регулярная проверка восстановления.
- Ограничить рост системных журналов через TTL в конфигурации.

## Частые ошибки

- Считать политику строк достаточной защитой, оставив пользователю другие пути к данным.
- Не копировать пользователей, роли и конфигурацию — только таблицы.
- Мониторить только «сервер отвечает».
- Обновлять все реплики одновременно.

## Сравнение с другими треками

| | `BACKUP` | `FREEZE` | Реплика | `INSERT SELECT` в другой кластер |
|---|---|---|---|---|
| Защита от удаления по ошибке | да | да, локально | нет | да |
| Защита от потери диска | если копия вынесена | нет | да | да |
| Инкрементальность | `base_backup` | нет | не нужна | вручную |
| Восстановление | `RESTORE` | ручное | не нужно | обратный перенос |

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Наблюдаемость и SLO](../../../system-design/modules/14-observability-and-slo/overview.ru.md)

## Источники

- [ClickHouse: Access control and account management](https://clickhouse.com/docs/operations/access-rights)
- [ClickHouse: CREATE ROW POLICY](https://clickhouse.com/docs/sql-reference/statements/create/row-policy)
- [ClickHouse: Quotas](https://clickhouse.com/docs/operations/quotas)
- [ClickHouse: Constraints on settings](https://clickhouse.com/docs/operations/settings/constraints-on-settings)
- [ClickHouse: Backup and restore](https://clickhouse.com/docs/operations/backup)
- [ClickHouse: Monitoring](https://clickhouse.com/docs/operations/monitoring)
- [ClickHouse: Upgrading](https://clickhouse.com/docs/operations/update)
- [ClickHouse: Which version to use in production](https://clickhouse.com/docs/faq/operations/production)
