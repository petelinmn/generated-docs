---
title: "13 · Производительность и пул: экспертная теория"
lang: ru
track: sqlalchemy
kind: module
doc: expert
slug: 13-performance-and-pooling
part: 3
tags: [sqlalchemy, performance, connection-pool, bulk-insert, caching]
versions: "SQLAlchemy 2.1, psycopg 3.3; Python 3.12+; PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 13 · Производительность и пул: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Размер пула

Всего соединений: `серверы × процессы × (pool_size + max_overflow)`. У PostgreSQL каждое — отдельный процесс, а предел `max_connections` по умолчанию 100.

Нужное число оценивают законом Литтла: `запросов в секунду × время занятости соединения`. При 200 запросах в секунду и 20 мс работы с базой заняты в среднем 4 соединения. Если нужно 40, соединение, скорее всего, удерживают во время внешнего вызова.

## Настройки

| Параметр | По умолчанию | Смысл |
|---|---|---|
| `pool_size` | 5 | постоянные соединения |
| `max_overflow` | 10 | временные сверх того |
| `pool_timeout` | 30 с | сколько ждать свободное |
| `pool_recycle` | -1 | наибольший возраст |
| `pool_pre_ping` | `False` | проверка перед выдачей |
| `pool_use_lifo` | `False` | брать последнее: лишние простаивают и закрываются |
| `query_cache_size` | 500 | кэш компиляции |
| `insertmanyvalues_page_size` | 1000 | строк в одном `INSERT` |

| Класс пула | Когда |
|---|---|
| `QueuePool` | обычный случай |
| `NullPool` | впереди PgBouncer; миграции; тесты с asyncio |
| `StaticPool` | одна SQLite в памяти на все потоки |
| `AsyncAdaptedQueuePool` | `create_async_engine` ставит сам |

## Порядок поиска

1. Посчитать запросы на одну страницу: N+1 виден сразу.
2. Найти самые дорогие в `pg_stat_statements`.
3. Проверить план: [EXPLAIN](../../../postgresql/modules/09-performance-explain/overview.ru.md).
4. Только потом профилировать Python: создание объектов, сериализация.

## Подвохи

- После `fork` соединения нельзя делить: в каждом процессе вызовите `engine.dispose(close=False)` или создайте свой engine.
- Сессия занимает соединение с первого запроса до `commit` или `close`. Сериализация ответа внутри сессии удлиняет занятость.
- `expire_on_commit` перечитывает каждый объект после фиксации.
- Массовая вставка словарей минует `default` связей и события ORM, но `default` столбцов применяет.
- `lambda_stmt` редко окупается: обычного кэша хватает.
- `yield_per` несовместим с `joinedload` коллекций, `selectinload` работает порциями.

## Вопросы с собеседований

<details>
<summary>Зачем нужен пул?</summary>


Открытие соединения дорого; пул переиспользует готовые и ограничивает их число.


</details>

<details>
<summary>Что такое `max_overflow`?</summary>


Сколько временных соединений можно открыть сверх `pool_size`.


</details>

<details>
<summary>Приложение сообщает `QueuePool limit … reached`. Что делать?</summary>


Искать, кто долго держит соединения, а не сразу увеличивать пул.


</details>

<details>
<summary>Как быстро вставить миллион строк?</summary>


`COPY`; иначе `insert` со списком словарей порциями.


</details>

<details>
<summary>Чем объекты дороже кортежей?</summary>


Состояние, отслеживание изменений, identity map.


</details>

<details>
<summary>Как работает кэш компиляции?</summary>


Хранит текст SQL по структуре запроса, значения подставляются отдельно.


</details>

<details>
<summary>Что делает `pool_pre_ping`?</summary>


Проверяет соединение перед выдачей и заменяет мёртвое.


</details>

<details>
<summary>Когда нужен `NullPool`?</summary>


Когда пулом управляет PgBouncer или процесс живёт недолго.


</details>

<details>
<summary>Как посчитать нужный размер пула?</summary>


Поток запросов умножить на время занятости.


</details>

<details>
<summary>С чего начать ускорение?</summary>


С числа запросов, затем планы, затем Python.


</details>

## Чек-лист code review

- Нет запросов в цикле.
- Читаются только нужные столбцы, есть `LIMIT`.
- Сетевые вызовы не удерживают соединение.
- Общее число соединений меньше предела базы.
- Нет значений, вклеенных в текст SQL.
- Утверждение «быстрее» подтверждено замером.

## Связанные материалы

- [Engine и соединения](../01-engine-and-connections/overview.ru.md)
- [Стратегии загрузки](../06-loading-strategies/overview.ru.md)
- [Производительность и EXPLAIN](../../../postgresql/modules/09-performance-explain/overview.ru.md)
- [Производительность Django ORM](../../../django/modules/11-orm-performance/overview.ru.md)
- [Производительность EF Core](../../../entity-framework-core/modules/13-performance/overview.ru.md)
- [Производительность баз в Rust](../../../rust-databases/modules/09-performance/overview.ru.md)

## Источники

- [Pool API](https://docs.sqlalchemy.org/en/21/core/pooling.html#api-documentation-available-pool-implementations)
- [Insert many values behaviour](https://docs.sqlalchemy.org/en/21/core/connections.html#insert-many-values-behavior-for-insert-statements)
- [Using pools with multiprocessing](https://docs.sqlalchemy.org/en/21/core/pooling.html#using-connection-pools-with-multiprocessing-or-os-fork)
