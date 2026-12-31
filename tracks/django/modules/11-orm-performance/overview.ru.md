---
title: "11 · Производительность ORM"
lang: ru
track: django
kind: module
doc: overview
slug: 11-orm-performance
part: 3
levels: [1, 2, 3, 4]
tags: [django, orm, performance, database-indexes, n-plus-one, transactions]
versions: "Django 6.1, PostgreSQL 17; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 11 · Производительность ORM

🌐 **Русский** · [English](overview.en.md)

> Медленная страница на Django почти всегда означает лишние запросы, лишние столбцы или отсутствующий индекс. Сначала измеряют, потом чинят.

## Коротко

Модуль показывает на 200 000 заказов в PostgreSQL, как считать запросы, грузить меньше, читать планы, ставить индексы и не терять изменения при одновременной работе.

## Ключевые идеи

- Число запросов не должно зависеть от числа строк.
- Режим `FETCH_PEERS` (Django 6.1) сводит N+1 к двум запросам.
- Суммы и отборы считает база.
- Индекс ставят под конкретный запрос и проверяют планом.
- `F()` и `select_for_update` защищают от потерянных изменений.

## Минимальный пример

```python
import project  # noqa: F401

from django.core.exceptions import FieldFetchBlocked
from django.db import connection, models
from django.test.utils import CaptureQueriesContext

from shop.models import Order


def show(title, orders):
    with CaptureQueriesContext(connection) as queries:
        for order in orders:
            order.customer.name
    print(f"{title}: {len(queries)} queries")


latest = Order.objects.order_by("-id")
show("as is", latest[:20])
show("select_related", latest.select_related("customer")[:20])
show("FETCH_PEERS", latest.fetch_mode(models.FETCH_PEERS)[:20])
try:
    show("FETCH_RAISE", latest.fetch_mode(models.FETCH_RAISE)[:20])
except FieldFetchBlocked as error:
    print("FETCH_RAISE:", error)
```

## Когда использовать и когда нет

| Признак | Средство |
|---|---|
| запросов столько же, сколько строк | `select_related`, `prefetch_related`, `FETCH_PEERS` |
| один запрос идёт долго | план и индекс |
| много памяти | `values_list`, `iterator` |
| страница и так быстрая | ничего не менять |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | счёт запросов, режимы загрузки, меньше данных, работа в базе |
| [2. Продвинутая теория](advanced.ru.md) | индексы и планы, страницы по ключу, гонки и блокировки |
| [3. Экспертная теория](expert.ru.md) | соединения и пулы, большие выборки, справочник, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn django 11-orm-performance level 5` |
| 6. Тесты | пока не создан — `/learn django 11-orm-performance level 6` |

## Связанные материалы

- [QuerySet и запросы](../04-querysets/overview.ru.md)
- [Тестирование](../08-testing/overview.ru.md)
- [Стратегии загрузки SQLAlchemy](../../../sqlalchemy/modules/06-loading-strategies/overview.ru.md)
- [Транзакции и изоляция](../../../sql/modules/12-transactions-and-isolation/overview.ru.md)
- [13 · Производительность и пул (SQLAlchemy)](../../../sqlalchemy/modules/13-performance-and-pooling/overview.ru.md)
