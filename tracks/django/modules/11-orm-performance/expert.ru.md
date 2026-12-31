---
title: "11 · Производительность ORM: экспертная теория"
lang: ru
track: django
kind: module
doc: expert
slug: 11-orm-performance
part: 3
tags: [django, orm, performance, database-indexes, n-plus-one, transactions]
versions: "Django 6.1, PostgreSQL 17; Python 3.12+"
status: draft
updated: 2026-12-31
---

# 11 · Производительность ORM: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Большие выборки

```python
import tracemalloc

import project  # noqa: F401

from shop.models import Order

for title, orders in (
    ("all()", Order.objects.all()),
    ("iterator()", Order.objects.iterator(chunk_size=2000)),
):
    tracemalloc.start()
    count = sum(1 for _ in orders)
    print(f"{title}: {count} rows, peak {tracemalloc.get_traced_memory()[1] / 2**20:.0f} MB")
    tracemalloc.stop()
```

`all()` хранит все объекты в кэше QuerySet. `iterator()` в PostgreSQL читает серверным курсором по частям и ничего не хранит. С `prefetch_related` он требует `chunk_size`. PgBouncer в режиме транзакций серверные курсоры ломает: нужен `DISABLE_SERVER_SIDE_CURSORS`.

## Соединения

| Настройка | Действие |
|---|---|
| `CONN_MAX_AGE = 0` | новое соединение на запрос (по умолчанию) |
| `CONN_MAX_AGE = 60` | соединение потока живёт между запросами |
| `CONN_HEALTH_CHECKS` | проверять перед использованием |
| `OPTIONS = {"pool": True}` | пул psycopg 3, с Django 5.1; несовместим с `CONN_MAX_AGE` |

Общее число соединений — процессы × потоки: оно должно помещаться в `max_connections`.

## Транзакции

- `ATOMIC_REQUESTS` оборачивает каждый запрос: просто, но блокировки живут всё время ответа.
- Внутри `atomic` не обращаются к внешним сервисам: блокировка ждёт сеть.
- `select_for_update(skip_locked=True)` превращает таблицу в очередь, `nowait=True` сразу даёт ошибку.
- Несколько строк блокируют в одном порядке (`order_by("pk")`), иначе возможна взаимная блокировка.

## Справочник

| Средство | Замечание |
|---|---|
| `bulk_create(batch_size, update_conflicts)` | вставка или обновление одним запросом |
| `bulk_update` | `CASE WHEN` на каждую строку: порциями |
| `save(update_fields=[…])` | не затирает чужие изменения других полей |
| `Exists(...)` | вместо `JOIN` с `distinct()` |
| `DB_CASCADE` (6.1) | каскад делает база, без сигналов |
| `GeneratedField` | вычисленный столбец, можно индексировать |

## Подвохи

- `count()` с пагинацией выполняется на каждой странице и на большой таблице дороже самой страницы.
- Два `Sum` по разным связям в одном `annotate` умножают друг друга: нужны подзапросы.
- `select_related()` без аргументов тянет все обязательные связи.
- `only()` без первичного или внешнего ключа, который читают в цикле, создаёт новый N+1.
- `DEBUG = True` копит запросы в памяти: длинная команда разрастается, помогает `reset_queries()`.
- `explain(analyze=True)` **выполняет** запрос.
- Замеры на пустой базе ничего не говорят о рабочей.

## Вопросы с собеседований

<details>
<summary>Что такое N+1 и как его найти?</summary>


Запрос на каждую строку; находят счётчиком запросов в тесте или Debug Toolbar.


</details>

<details>
<summary>`select_related` или `prefetch_related`?</summary>


Первый — `JOIN` для связи к одному, второй — отдельный запрос для многих.


</details>

<details>
<summary>Что дают режимы загрузки Django 6.1?</summary>


`FETCH_PEERS` грузит поле сразу всей выборке, `FETCH_RAISE` запрещает скрытые запросы.


</details>

<details>
<summary>Почему индекс не используется?</summary>


Мало строк, условие неизбирательно, функция над столбцом, не тот порядок столбцов.


</details>

<details>
<summary>Чем плох `OFFSET`?</summary>


Читает все пропущенные строки; при вставках страницы сдвигаются.


</details>

<details>
<summary>Как не потерять изменение?</summary>


`F()`, `select_for_update` или проверка версии строки.


</details>

<details>
<summary>Когда `iterator()`?</summary>


При разовом проходе по большой выборке.


</details>

<details>
<summary>Почему `save()` опасен при одновременной работе?</summary>


Записывает все поля, в том числе устаревшие; помогает `update_fields`.


</details>

<details>
<summary>Как добавить индекс без остановки?</summary>


`CREATE INDEX CONCURRENTLY` через `AddIndexConcurrently`, вне транзакции.


</details>

<details>
<summary>Когда писать SQL вручную?</summary>


Когда ORM не выражает запрос, а выигрыш измерен.


</details>

## Чек-лист code review

- Нет запросов в цикле, есть тест на их число.
- Индекс сопровождается планом до и после.
- Изменения «прочитать — посчитать — записать» защищены.
- В `atomic` нет сетевых вызовов.
- Списки ограничены.

## Связанные материалы

- [QuerySet и запросы](../04-querysets/overview.ru.md)
- [Тестирование](../08-testing/overview.ru.md)
- [Стратегии загрузки SQLAlchemy](../../../sqlalchemy/modules/06-loading-strategies/overview.ru.md)
- [Транзакции и изоляция](../../../sql/modules/12-transactions-and-isolation/overview.ru.md)

## Источники

- [Django: databases](https://docs.djangoproject.com/en/6.1/ref/databases/)
- [Django: QuerySet API](https://docs.djangoproject.com/en/6.1/ref/models/querysets/)
