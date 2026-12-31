---
title: "10 · Тестирование"
lang: ru
track: sqlalchemy
kind: module
doc: overview
slug: 10-testing
part: 2
levels: [1, 2, 3, 4]
tags: [sqlalchemy, testing, pytest, fixtures, transactions, n-plus-one]
versions: "SQLAlchemy 2.1, pytest 9; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 10 · Тестирование

🌐 **Русский** · [English](overview.en.md)

> Тест кладёт данные в настоящую базу внутри транзакции и откатывает её в конце. Следующий тест начинает с чистого листа, а таблицы создаются один раз.

## Коротко

Модуль проверяет оформление заказа на PostgreSQL: изоляция транзакцией, счётчик запросов, гонка за последними пачками чая.

## Ключевые идеи

- Проверяйте на той же СУБД, что и в рабочей среде.
- Внешняя транзакция и savepoint отменяют даже `commit` внутри кода.
- Каждый тест готовит свои данные сам.
- Число запросов — тоже результат.
- Гонки проверяются без общей транзакции, с настоящими соединениями.

## Минимальный пример

Приспособление `session`; остальной код — в [базовой теории](basics.ru.md):

```python
@pytest.fixture
def session(engine):
    with engine.connect() as connection:
        outer = connection.begin()
        with Session(connection, join_transaction_mode="create_savepoint") as session:
            yield session
        outer.rollback()
```

## Когда использовать и когда нет

| Проверяется | Как |
|---|---|
| расчёт скидки | обычный тест без базы |
| запросы, ограничения, связи | база и откат |
| блокировки, гонки | база без отката, отдельная очистка |
| миграции | [тесты миграций](../08-alembic/expert.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | транзакция на тест, savepoint, ограничения базы |
| [2. Продвинутая теория](advanced.ru.md) | число запросов, SQLite против PostgreSQL, асинхронные тесты |
| [3. Экспертная теория](expert.ru.md) | гонки, параллельный запуск, `join_transaction_mode`, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn sqlalchemy 10-testing level 5` |
| 6. Тесты | пока не создан — `/learn sqlalchemy 10-testing level 6` |

## Связанные материалы

- [Сессия](../04-session/overview.ru.md)
- [Миграции Alembic](../08-alembic/overview.ru.md)
- [Тестирование FastAPI](../../../fastapi/modules/09-testing/overview.ru.md)
- [Тестирование Django](../../../django/modules/08-testing/overview.ru.md)
- [Тестирование с EF Core](../../../entity-framework-core/modules/14-testing/overview.ru.md)
