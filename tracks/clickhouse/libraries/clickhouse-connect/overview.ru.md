---
title: "clickhouse-connect"
lang: ru
track: clickhouse
kind: library
doc: overview
slug: clickhouse-connect
part: 2
levels: [1, 2, 3, 4]
tags: [clickhouse-connect, clickhouse, python, client, pandas, arrow]
versions: "ClickHouse 26.8; clickhouse-connect 1.14.0; Python 3.14"
status: draft
updated: 2026-12-10
---

# clickhouse-connect

🌐 **Русский** · [English](overview.en.md)

## Коротко

`clickhouse-connect` — официальный клиент ClickHouse для Python. Он работает через HTTP-интерфейс (8123/8443), обменивается данными в колоночном формате `Native` со сжатием и отдаёт результаты как кортежи Python, DataFrame pandas, массивы NumPy или таблицы Arrow. Есть потоковое чтение, вставка из pandas и Arrow, серверные параметры, сессии и асинхронный клиент.

## Ключевые идеи

- `get_client(...)` — клиент; `command` для DDL, `query` для выборок, `insert` для пакетной вставки.
- Значения передаются серверными параметрами `{name:Type}`.
- Вставляйте пакетами: одна вставка — один кусок данных на сервере.
- Большие результаты — потоковыми методами или `query_arrow`.
- Клиент по умолчанию держит сессию: один клиент — один поток (или `autogenerate_session_id=False`).
- `datetime` без пояса при вставке считается местным временем, а читается как UTC — передавайте время с поясом.

## Минимальный пример

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="127.0.0.1")
result = client.query("SELECT number, number * {k:UInt8} AS scaled FROM numbers(3)", parameters={"k": 10})
print(result.column_names, result.result_rows)
```

```text
('number', 'scaled') [(0, 0), (1, 10), (2, 20)]
```

## Когда применять, а когда нет

- ✅ Приложения и сервисы на Python, ETL, загрузка данных.
- ✅ Аналитика в pandas, Polars, Jupyter — через `query_df`/`query_arrow`.
- ✅ Среды, где доступен только HTTP (прокси, балансировщики, ClickHouse Cloud).
- ❌ Разовые запросы руками и загрузка файлов — быстрее [clickhouse-client](../../tools/clickhouse-client/overview.ru.md).
- ❌ Приложения на .NET — [ClickHouse.Driver](../clickhouse-driver-dotnet/overview.ru.md).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | подключение, `command` и `query`, вставка, результат и типы, параметры, ошибки |
| [2. Продвинутая](advanced.ru.md) | pandas и Arrow, потоковое чтение, настройки, контекст вставки, сессии и потоки, асинхронный клиент, сырые форматы |
| [3. Экспертная](expert.ru.md) | справочник параметров и методов, HTTP и `Native`, часовые пояса, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | [квиз](quiz.ru.md) и [упражнения](exercises.ru.md) |

## Связанные материалы

- Модули: [01 · Основы ClickHouse](../../modules/01-clickhouse-basics/overview.ru.md); [05 · Загрузка данных](../../modules/05-inserting-data/overview.ru.md); [02 · Типы данных и схема](../../modules/02-data-types-and-schema/overview.ru.md).
- Рядом: [clickhouse-client](../../tools/clickhouse-client/overview.ru.md); [ClickHouse.Driver](../clickhouse-driver-dotnet/overview.ru.md); рецепты [аналитики логов](../../recipes/log-analytics/overview.ru.md) и [продуктовой аналитики](../../recipes/product-analytics/overview.ru.md).
- Другие треки: [Python: анализ данных](../../../python/modules/21-data-analysis/overview.ru.md); [redis-py](../../../redis/libraries/redis-py/overview.ru.md) — клиент другой базы с похожими приёмами.
