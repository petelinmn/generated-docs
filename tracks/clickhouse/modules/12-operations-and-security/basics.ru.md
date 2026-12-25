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
updated: 2026-12-24
---

# Эксплуатация и безопасность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы ClickHouse](../01-clickhouse-basics/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В [модуле 11](../11-replication-and-sharding/basics.ru.md) сервер стал кластером, и встал вопрос, кто и что может с ним делать. К концу модуля читатель умеет:

- создавать пользователей и роли и выдавать права вплоть до столбцов;
- ограничивать видимые строки политиками и нагрузку — профилями настроек;
- делать и проверять резервные копии командами `BACKUP` и `RESTORE`.

## Модель: права у роли, ограничения у профиля

**Пользователь** (user) входит на сервер по паролю; **роль** (role) — именованный набор прав; пользователю выдают роли, а не права по одному. Аналогия — пропуск и должность: права дают должности, сотрудника переводят на неё. Кроме прав есть три вида ограничений. **Политика строк** (row policy) добавляет условие к запросам пользователя. **Профиль настроек** (settings profile) задаёт лимиты запроса (например, `max_rows_to_read`) и может запретить их менять (`CONST`). **Резервная копия** — снимок таблиц, который кладут в хранилище, отдельное от сервера.

```mermaid
flowchart LR
  U["user eu_analyst"] --> R["role reader: SELECT(id, region, amount)"]
  U --> P["row policy: region = 'eu'"]
  U --> S["settings profile: max_rows_to_read = 10"]
  R --> T["table sales"]
  P --> T
```

## Подготовка

Нужен сервер ClickHouse 26.8 с включённым управлением доступом через SQL (у пользователя `default` в официальном образе Docker оно включено) и `clickhouse-client`. Пароль в примерах учебный; на рабочем сервере его не публикуют.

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

## Сценарий: аналитик, который видит только свой регион

Таблица `sales` содержит продажи по регионам и номера карт. Администратор (`admin>`) создаёт роль `reader` с правом читать только три столбца, пользователя `eu_analyst`, политику строк, пропускающую регион `eu`, и профиль настроек с лимитом чтения. Затем пользователь пробует запросы, а администратор делает резервную копию и восстанавливает таблицу. Пароль в выводе заменён на `<password>`.

```text
admin> CREATE TABLE sales (id UInt32, region LowCardinality(String), amount UInt32, card String) ENGINE = MergeTree ORDER BY id;

admin> INSERT INTO sales VALUES (1, 'eu', 10, '4111'), (2, 'eu', 20, '4222'), (3, 'us', 30, '4333'), (4, 'asia', 40, '4444');

admin> CREATE ROLE reader;

admin> GRANT SELECT(id, region, amount) ON learn12.sales TO reader;

admin> CREATE USER eu_analyst IDENTIFIED WITH sha256_password BY 'Learn-Pass-2026!';

admin> GRANT reader TO eu_analyst;

admin> CREATE ROW POLICY eu_only ON learn12.sales FOR SELECT USING region = 'eu' TO eu_analyst;

admin> CREATE SETTINGS PROFILE p_small SETTINGS max_rows_to_read = 10 CONST TO eu_analyst;

admin> SHOW GRANTS FOR eu_analyst;
   ┌─GRANTS FOR eu_analyst──────┐
1. │ GRANT reader TO eu_analyst │
   └────────────────────────────┘

eu_analyst> SELECT region, sum(amount) AS total FROM sales GROUP BY region;
   ┌─region─┬─total─┐
1. │ eu     │    30 │
   └────────┴───────┘

eu_analyst> SELECT card FROM sales;
Code: 497. DB::Exception: eu_analyst: Not enough privileges. To execute this query, it's necessary to have the grant SELECT ON learn12.sales. (ACCESS_DENIED)

eu_analyst> DROP TABLE sales;
Code: 497. DB::Exception: eu_analyst: Not enough privileges. To execute this query, it's necessary to have the grant DROP TABLE ON learn12.sales. (ACCESS_DENIED)

eu_analyst> SELECT count() FROM numbers(1000000);
Code: 158. DB::Exception: Limit for rows (controlled by 'max_rows_to_read' setting) exceeded, max rows: 10.00, current rows: 1.00 million. (TOO_MANY_ROWS)

admin> BACKUP TABLE learn12.sales TO File('sales_demo.zip');
   ┌─id───────────────────────────────────┬─status─────────┐
1. │ 00000000-0000-0000-0000-000000000000 │ BACKUP_CREATED │
   └──────────────────────────────────────┴────────────────┘

admin> DROP TABLE sales SYNC;

admin> RESTORE TABLE learn12.sales FROM File('sales_demo.zip');
   ┌─id───────────────────────────────────┬─status───┐
1. │ 00000000-0000-0000-0000-000000000000 │ RESTORED │
   └──────────────────────────────────────┴──────────┘

admin> SELECT count() AS rows FROM sales;
   ┌─rows─┐
1. │    4 │
   └──────┘
```

### Разбор

- Права выданы роли, а не пользователю: `SHOW GRANTS` пользователя показывает одну строку `GRANT reader TO eu_analyst`. Смена прав роли сразу действует на всех её пользователей.
- Первый запрос аналитика вернул только регион `eu` с суммой 30 (10 + 20): политика строк `eu_only` добавила условие к каждому его запросу, строки `us` и `asia` для него не существуют.
- `SELECT card FROM sales` отклонён (`ACCESS_DENIED`): роль разрешает только `id`, `region`, `amount`. `DROP TABLE` отклонён так же.
- `SELECT count() FROM numbers(1000000)` остановлен профилем (`TOO_MANY_ROWS`): запрос пытался прочитать миллион строк при лимите 10. Ограничение `CONST` запрещает пользователю менять его сам.
- Резервная копия `BACKUP … TO File(…)` создана (`BACKUP_CREATED`), после `DROP TABLE` команда `RESTORE` вернула таблицу (`RESTORED`), и в ней снова 4 строки. Копия на тех же дисках защищает только от человеческих ошибок.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| аналитик читает часть столбцов | роль с правами на столбцы | `GRANT ALL` |
| сотрудник видит только свой регион | политика строк | отдельные таблицы на регион |
| защитить сервер от тяжёлого запроса | профиль с лимитами (`CONST`) | ручной контроль |
| защита от случайного `DROP` | `BACKUP` во внешнее хранилище | копия на том же сервере |
| приложению нужна запись | отдельный пользователь с `INSERT` | пользователь `default` без пароля |

Сравнение с аналогами: Модель ролей и прав на столбцы похожа на [PostgreSQL](../../../postgresql/overview.ru.md) (роли и `GRANT`), а политика строк — на Row Level Security (RLS). Профили и лимиты запроса у ClickHouse встроены в доступ, тогда как в PostgreSQL лимиты задают параметрами роли и ресурсами сервера. Пароли хранятся хэшами; принципы хранения паролей разобраны в [модуле о хранении паролей](../../../cryptography/modules/04-password-storage/basics.ru.md).

> ⚠️ Проверить: квоты (`CREATE QUOTA`) в этом модуле не проверялись: пробный запуск не показал отказа по лимиту запросов.

## Попробуйте сами

1. Что увидит `eu_analyst` в `SELECT region, sum(amount) … GROUP BY region`, если в таблице есть регионы `eu`, `us`, `asia`?
2. Зачем у настройки в профиле стоит `CONST`?
3. Защищает ли резервная копия на том же диске от потери диска?

<details>
<summary>Ответы</summary>

1. Только `eu`: политика строк добавляет условие к запросу (сценарий).
2. Пользователь не сможет изменить лимит командой `SET` в своей сессии (сценарий).
3. Нет: от потери диска защищает только копия в отдельном хранилище (раздел «Первая резервная копия»).

</details>

## Итоги

- Права выдают роли, роли — пользователям.
- Права можно ограничить до отдельных столбцов; политика строк скрывает чужие строки.
- Профиль настроек задаёт лимиты запроса, `CONST` защищает их от изменения.
- Пароли хранятся хэшами; пользователь `default` без пароля в сети недопустим.
- `BACKUP` и `RESTORE` встроены; рабочую копию хранят вне сервера и проверяют восстановлением.

**Дальше:** как соединить ClickHouse с остальной системой — Kafka, объектным хранилищем, внешними базами — в [модуле 13](../13-integrations/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Аутентификация и пароли](../../../cryptography/modules/04-password-storage/basics.ru.md)

## Источники

- [ClickHouse: Access control and account management](https://clickhouse.com/docs/operations/access-rights)
- [ClickHouse: GRANT](https://clickhouse.com/docs/sql-reference/statements/grant)
- [ClickHouse: Backup and restore](https://clickhouse.com/docs/operations/backup)
