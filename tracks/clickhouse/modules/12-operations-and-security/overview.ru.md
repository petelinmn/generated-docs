---
title: "Эксплуатация и безопасность"
lang: ru
track: clickhouse
kind: module
doc: overview
slug: 12-operations-and-security
part: 3
levels: [1, 2, 3, 4]
tags: [clickhouse, rbac, row-level-security, quotas, backup-restore, monitoring, upgrades]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2027-01-02
---

# Эксплуатация и безопасность

🌐 **Русский** · [English](overview.en.md)

## Коротко

Рабочий сервер отличается от учебного тем, что на нём есть чужие пользователи, данные, которые нельзя потерять, и обновления. Модуль разбирает **управление доступом** (пользователи, роли, права на колонки и строки), **защиту от дорогих запросов** (профили настроек и квоты), **резервные копии** командами `BACKUP` и `RESTORE`, мониторинг по системным таблицам и порядок обновления версий.

## Ключевые идеи

- Права выдаются ролям, роли — пользователям.
- Права бывают на колонки, а политики строк фильтруют строки.
- Профиль настроек ограничивает один запрос, квота — сумму за интервал.
- Реплика не является резервной копией.
- Копия, из которой не восстанавливались, — только надежда.
- LTS-версии выходят дважды в год и поддерживаются год.

## Минимальный пример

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

## Когда применять, а когда нет

- ✅ Любой сервер, к которому подключается кто-то кроме тебя.
- ✅ Разные лимиты для дашбордов, аналитиков и загрузчиков.
- ❌ Приложения, работающие под `default` с полными правами.
- ❌ Обновление production без проверки на копии.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | пользователи, роли и права, первая резервная копия |
| [2. Продвинутая теория](advanced.ru.md) | политики строк, профили и квоты, инкрементальные копии, мониторинг |
| [3. Экспертная теория](expert.ru.md) | внутреннее устройство, справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn clickhouse 12-operations-and-security level 5` |
| 6. Тесты | ещё не создан — `/learn clickhouse 12-operations-and-security level 6` |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- Пререквизиты: [основы ClickHouse](../01-clickhouse-basics/overview.ru.md), [репликация](../11-replication-and-sharding/overview.ru.md)
- Дальше: [13 · Интеграции](../13-integrations/overview.ru.md)
- [Безопасность PostgreSQL](../../../postgresql/modules/13-security/overview.ru.md)
- [Резервные копии PostgreSQL](../../../postgresql/modules/12-backups-and-recovery/overview.ru.md)
