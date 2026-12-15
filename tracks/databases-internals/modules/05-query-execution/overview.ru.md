---
title: "Выполнение запросов"
lang: ru
track: databases-internals
kind: module
doc: overview
slug: 05-query-execution
part: 1
levels: [1, 2, 3, 4]
tags: [query-execution, volcano-model, iterator-model, explain, operators, cost-model, vectorized-execution, pipeline-breaker, query-plan]
versions: "PostgreSQL 17.5, Python 3.14"
status: draft
updated: 2026-12-15
---

# Выполнение запросов

🌐 **Русский** · [English](overview.en.md)

## Коротко

Запрос проходит разбор, анализ, переписывание, планирование и выполнение. План — дерево операторов; в модели Volcano каждый оператор по запросу `next()` отдаёт одну строку, поэтому `LIMIT` может остановить работу, а `Sort` и построение хеш-таблицы блокируют конвейер. Стоимость плана считается по формуле от числа страниц и строк.

## Ключевые идеи

- Путь запроса: parse → analyze → rewrite → plan → execute.
- План — дерево операторов; листья читают данные.
- Volcano: `open`/`next`/`close`, строки запрашиваются снизу вверх по одной.
- Ленивость: `LIMIT` останавливает конвейер (9 строк из миллиона).
- Блокирующие операторы (`Sort`, построение хеш-таблицы, `HashAgg`) читают весь вход.
- Стоимость сканирования = страницы × 1,0 + строки × 0,01 (проверено).
- Векторизация и JIT снижают накладные расходы на строку.

## Минимальный пример

```python
def scan(rows):
    for r in rows:
        yield r

def limit(it, n):
    for i, r in enumerate(it):
        if i >= n:
            return
        yield r

print(list(limit(scan(range(10**9)), 3)))   # lazy: a billion rows are never created
```

```text
[0, 1, 2]
```

## Когда применять, а когда нет

- ✅ Чтобы читать `EXPLAIN` как дерево операторов и понимать, где запрос блокируется.
- ✅ При выборе индекса под `ORDER BY ... LIMIT` и при анализе памяти (`work_mem`).
- ❌ Как инструкция писать собственный исполнитель запросов для рабочей СУБД: модель учебная.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | этапы запроса, итераторная модель Volcano, операторы Scan/Filter/Project/Limit/Sort/HashJoin/HashAgg |
| [2. Продвинутая](advanced.ru.md) | реальные планы PostgreSQL, ранняя остановка, формула стоимости, представления |
| [3. Экспертная](expert.ru.md) | блокирующие операторы, Materialize, векторизация, JIT, параметры планировщика |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: WAL и восстановление](../04-wal-and-recovery/overview.ru.md)
- [Следующий модуль: транзакции и ACID](../06-transactions-and-acid/overview.ru.md)
- [Соединения и оптимизатор](../09-joins-and-optimizer/overview.ru.md)
- [SQL: планы запросов](../../../sql/modules/11-query-plans/overview.ru.md)
- [ClickHouse: векторизованное выполнение](../../../clickhouse/overview.ru.md)
- [Компиляторы](../../../compilers/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
