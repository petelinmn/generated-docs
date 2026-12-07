---
title: "opensearch-py"
lang: ru
track: opensearch
kind: library
doc: overview
slug: opensearch-py
part: 2
levels: [1, 2, 3, 4]
tags: [opensearch, python, opensearch-py, bulk, client-library]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-12-07
---

# opensearch-py

🌐 **Русский** · [English](overview.en.md)

> Официальный Python-клиент OpenSearch: подключение, документы и поиск, массовая загрузка, обход больших выборок, DSL и asyncio.

## Коротко

`opensearch-py` — тонкая обёртка над REST API: методы клиента соответствуют эндпоинтам, тела запросов — обычные словари. Поверх неё есть `helpers` для bulk и scroll, объектный DSL и асинхронный клиент. Примеры выполнены с версией 3.2.0 на OpenSearch 3.10.1.

## Ключевые идеи

- Один клиент на приложение: он держит пул соединений.
- Тела запросов — тот же JSON, что и в Dev Tools.
- Массовую запись делайте через `helpers`.
- Ошибки HTTP превращаются в исключения.
- Значения по умолчанию (таймаут 10 с, малый пул) стоит настроить.

## Минимальный пример

```python
from opensearchpy import OpenSearch

client = OpenSearch(hosts=[{"host": "localhost", "port": 9200}])
print(client.search(index="books", body={"query": {"match": {"title": "dune"}}})["hits"]["total"])
```

## Когда использовать и когда нет

| Задача | Что использовать |
|---|---|
| Обычные запросы | методы клиента и словари |
| Загрузить много документов | `helpers.bulk` / `streaming_bulk` |
| Выгрузить всё | PIT с `search_after` или `helpers.scan` |
| Собирать запросы из частей | `Search` из DSL |
| asyncio-приложение | `AsyncOpenSearch` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | клиент, документы, поиск и ошибки |
| [2. Продвинутая теория](advanced.ru.md) | helpers для bulk и обхода, повторы, пулы, PIT, DSL и asyncio |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn opensearch opensearch-py level 5` |
| 6. Тесты | пока не создан — `/learn opensearch opensearch-py level 6` |

## Связанные материалы

- [01 · Основы OpenSearch](../../modules/01-opensearch-basics/overview.ru.md)
- [05 · Индексация в большом объёме](../../modules/05-indexing-at-scale/overview.ru.md)
- [11 · Безопасность](../../modules/11-security/overview.ru.md)
- [OpenSearch.Client для .NET](../opensearch-net/overview.ru.md)
- [Python: asyncio](../../../python/modules/14-asyncio/overview.ru.md)
