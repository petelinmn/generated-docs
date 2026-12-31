---
title: "01 · Engine и соединения"
lang: ru
track: sqlalchemy
kind: module
doc: overview
slug: 01-engine-and-connections
part: 1
levels: [1, 2, 3, 4]
tags: [sqlalchemy, engine, connection, transactions, sql-injection]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# 01 · Engine и соединения

🌐 **Русский** · [English](overview.en.md)

> Engine — точка входа в базу: он знает адрес, диалект и держит пул соединений. Соединение берут на время работы, изменения фиксируют транзакцией.

## Коротко

Модуль про нижний слой SQLAlchemy: подключение, выполнение SQL через `text()` с параметрами и управление транзакциями. На нём построены и Core, и ORM.

## Ключевые идеи

- `create_engine` не подключается сразу; соединения открываются по требованию.
- `engine.begin()` фиксирует при успехе и откатывает при ошибке.
- `engine.connect()` без `commit()` — откат.
- Значения передают параметрами `:name`, а не склейкой строк.
- Закрытое соединение возвращается в пул.

## Минимальный пример

```python
from sqlalchemy import create_engine, text

engine = create_engine("sqlite:///:memory:")

with engine.begin() as conn:  # commits on success, rolls back on error
    conn.execute(text("CREATE TABLE product (id INTEGER PRIMARY KEY, name TEXT, price INTEGER)"))
    conn.execute(text("INSERT INTO product (name, price) VALUES (:name, :price)"),
                 [{"name": "Sencha", "price": 500}, {"name": "Assam", "price": 400}])

with engine.connect() as conn:
    result = conn.execute(text("SELECT id, name, price FROM product WHERE price < :limit"),
                          {"limit": 450})
    for row in result:
        print(row.id, row.name, row.price)
```

```text
2 Assam 400
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Свой SQL с параметрами | `text()` |
| Запросы из выражений Python | [Core](../../overview.ru.md) |
| Работа с объектами | [ORM](../../overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `create_engine`, `connect`, `begin`, `text()` с параметрами |
| [2. Продвинутая теория](advanced.ru.md) | результаты, `executemany`, savepoint, ошибки, журнал SQL |
| [3. Экспертная теория](expert.ru.md) | пул, диалекты, autobegin, справочник, подвохи |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn sqlalchemy 01-engine-and-connections level 5` |
| 6. Тесты | пока не создан — `/learn sqlalchemy 01-engine-and-connections level 6` |

## Связанные материалы

- [Трек SQL](../../../sql/overview.ru.md)
- [Базы данных в Python](../../../python/modules/20-databases/overview.ru.md)
- [Entity Framework Core](../../../entity-framework-core/overview.ru.md)
- [Модели Django](../../../django/modules/03-models-and-migrations/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)
- [13 · Производительность и пул (SQLAlchemy)](../13-performance-and-pooling/overview.ru.md)
