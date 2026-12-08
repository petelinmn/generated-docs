---
title: "Соединения и словари: экспертная теория"
lang: ru
track: clickhouse
kind: module
doc: expert
slug: 07-joins-and-dictionaries
part: 2
tags: [clickhouse, joins, asof-join, dictionaries, denormalization, hash-join]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Соединения и словари: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Хеш-соединение идёт в две фазы. Сначала читается правая сторона и строится хеш-таблица по ключу (`FillRightFirst` в плане), затем левая читается потоком и ищется в ней. Поэтому память определяет правая сторона, а левая может быть сколь угодно большой.

Новые версии оптимизируют соединения сами: переставляют стороны по оценке размеров, переносят фильтры, строят **runtime-фильтр** по ключам правой стороны, чтобы раньше отбрасывать строки левой (`enable_join_runtime_filters = 1`).

```sql
CREATE TABLE big (k UInt64) ENGINE = MergeTree ORDER BY k;
CREATE TABLE small (k UInt64) ENGINE = MergeTree ORDER BY k;
INSERT INTO big SELECT number FROM numbers(1000000);
INSERT INTO small SELECT number * 100000 FROM numbers(10);

SELECT * FROM (EXPLAIN SELECT count() FROM big INNER JOIN small USING (k))
FORMAT TSVRaw;
```

```text
Output: count()

Aggregating
│  Keys:
│  Aggregates: count()
│  Skip merging: 0
└──Join (JOIN FillRightFirst)
   │  big[1000000] ⋈ small[10]
   │  Type: inner | Strictness: all | Algorithm: SpillingHashJoin(HashJoin)
   │  Result rows: 9
   │  Join conditions: k = k
   │  Output:
   │    Left:  __join_result_dummy
   │    Right: Empty
   ├──Filter
   │  │  Filter column: RF1(k, k from learn.small)
   │  └──ReadFromMergeTree (learn.big)
   │        Read type: Default
   │        Parts: 1 | Granules: 122
   │        Output: k
   └──BuildRuntimeFilter (Build runtime join filter on k)
      │  Filter id: RF1
      │  Source table: learn.small
      └──ReadFromMergeTree (learn.small)
            Read type: Default
            Parts: 1 | Granules: 1
            Output: k
```

Словарь — объект сервера: он загружается один раз на узел и используется всеми запросами. По умолчанию загрузка ленивая — при первом обращении. В кластере у каждой реплики свой словарь, и моменты обновления различаются, поэтому разные реплики какое-то время могут отвечать по-разному.

В распределённом запросе обычный `JOIN` выполняется на каждом шарде с локальной правой таблицей; `GLOBAL JOIN` вычисляет правую сторону один раз на узле-инициаторе и рассылает шардам. Подробнее — в модуле о репликации и шардировании.

## Справочник

### Виды и строгость

| Конструкция | Результат |
|---|---|
| `INNER`, `LEFT`, `RIGHT`, `FULL` | стандартные виды |
| `CROSS` | декартово произведение |
| `ALL` (по умолчанию) | все совпадения |
| `ANY` | не больше одного совпадения |
| `LEFT/RIGHT SEMI` | строки, имеющие пару |
| `LEFT/RIGHT ANTI` | строки без пары |
| `ASOF` | ближайшее по неравенству |
| `PASTE` | склейка строк по позиции |
| `GLOBAL …` | правая сторона рассылается шардам |

### Настройки

| Настройка | По умолчанию в 26.8 | Смысл |
|---|---|---|
| `join_algorithm` | `direct,parallel_hash,hash,ie_join` | разрешённые алгоритмы |
| `join_use_nulls` | 0 | `NULL` вместо значений по умолчанию |
| `join_default_strictness` | `ALL` | строгость без уточнения |
| `join_any_take_last_row` | 0 | какую строку берёт `Join`-таблица с `ANY` |
| `max_rows_in_join`, `max_bytes_in_join` | 0 (без лимита) | пределы правой стороны |
| `max_bytes_ratio_before_external_join` | 0.5 | доля памяти, после которой возможен сброс на диск |
| `query_plan_join_swap_table` | `auto` | менять ли стороны местами |
| `enable_join_runtime_filters` | 1 | runtime-фильтры |

### Функции словарей

| Функция | Что делает |
|---|---|
| `dictGet(словарь, атрибут, ключ)` | значение или `DEFAULT` |
| `dictGetOrDefault(…, значение)` | своё значение для отсутствующего ключа |
| `dictGetOrNull(…)` | `NULL` для отсутствующего ключа |
| `dictHas(словарь, ключ)` | есть ли ключ |
| `dictGetHierarchy`, `dictIsIn` | обход иерархии |
| `SELECT * FROM словарь` | прочитать содержимое |
| `SYSTEM RELOAD DICTIONARY имя` | перечитать источник |

### Прямое соединение и значения по периодам

Если справа словарь, а соединение — `LEFT ANY` по его ключу, выбирается алгоритм `direct`:

```sql
CREATE TABLE users (id UInt64, name String) ENGINE = MergeTree ORDER BY id;
INSERT INTO users VALUES (1, 'Ann');
CREATE DICTIONARY user_dict (id UInt64, name String)
PRIMARY KEY id SOURCE(CLICKHOUSE(TABLE 'users')) LAYOUT(HASHED()) LIFETIME(0);
CREATE TABLE visits (user_id UInt64) ENGINE = MergeTree ORDER BY user_id;
INSERT INTO visits VALUES (1);

SELECT * FROM (
    EXPLAIN SELECT d.name FROM visits AS v LEFT ANY JOIN user_dict AS d ON d.id = v.user_id
) WHERE explain LIKE '%Algorithm%';

CREATE TABLE price_history (item String, from_date Date, to_date Date, price UInt32)
ENGINE = MergeTree ORDER BY (item, from_date);
INSERT INTO price_history VALUES
    ('tea', '2026-01-01', '2026-06-30', 100), ('tea', '2026-07-01', '2026-12-31', 120);

CREATE DICTIONARY price_dict (item String, from_date Date, to_date Date, price UInt32)
PRIMARY KEY item
SOURCE(CLICKHOUSE(TABLE 'price_history'))
LAYOUT(COMPLEX_KEY_RANGE_HASHED())
RANGE(MIN from_date MAX to_date)
LIFETIME(0);

SELECT dictGet('price_dict', 'price', 'tea', toDate('2026-03-01')) AS march,
       dictGet('price_dict', 'price', 'tea', toDate('2026-12-08')) AS december;
```

```text
┌─explain──────────────────────────┐
│ │  Algorithm: DirectKeyValueJoin │
└──────────────────────────────────┘
┌─march─┬─december─┐
│   100 │      120 │
└───────┴──────────┘
```

## Подвохи

### Неуникальный справочник умножает суммы

```sql
CREATE TABLE o (customer UInt8, total UInt32) ENGINE = MergeTree ORDER BY customer;
CREATE TABLE c (id UInt8, name String) ENGINE = MergeTree ORDER BY id;
INSERT INTO o VALUES (1, 100);
INSERT INTO c VALUES (1, 'Ann'), (1, 'Anna');

SELECT sum(o.total) AS all_join FROM o INNER JOIN c ON c.id = o.customer;
SELECT sum(o.total) AS any_join FROM o LEFT ANY JOIN c ON c.id = o.customer;
```

```text
┌─all_join─┐
│      200 │
└──────────┘
┌─any_join─┐
│      100 │
└──────────┘
```

Уникальность ключа в ClickHouse ничем не гарантируется: `ORDER BY` не является ограничением. `ANY` убирает размножение, но какая из строк будет взята — не контролируется.

### NULL не равен NULL

```sql
SELECT a.x, b.y
FROM (SELECT arrayJoin([1, NULL]) AS k, 'left' AS x) AS a
INNER JOIN (SELECT arrayJoin([1, NULL]) AS k, 'right' AS y) AS b ON a.k = b.k;
```

```text
┌─x────┬─y─────┐
│ left │ right │
└──────┴───────┘
```

Найдена только пара `1 = 1`. Чтобы `NULL` совпадал с `NULL`, пиши `IS NOT DISTINCT FROM`.

### Проверка `IS NULL` не находит отсутствующих

```sql
SELECT count() AS found
FROM o LEFT JOIN (SELECT toUInt8(9) AS id, 'x' AS name) AS r ON r.id = o.customer
WHERE r.name IS NULL;

SELECT count() AS found
FROM o LEFT ANTI JOIN (SELECT toUInt8(9) AS id) AS r ON r.id = o.customer;
```

```text
┌─found─┐
│     0 │
└───────┘
┌─found─┐
│     1 │
└───────┘
```

Приём из стандартного SQL молча возвращает ноль строк. Используй `ANTI JOIN`, `NOT IN` или `join_use_nulls = 1`.

### Повторы ключа в источнике словаря не вызывают ошибку

```sql
CREATE DICTIONARY c_dict (id UInt64, name String)
PRIMARY KEY id SOURCE(CLICKHOUSE(TABLE 'c')) LAYOUT(HASHED()) LIFETIME(0);

SELECT count() AS keys FROM c_dict;
```

```text
┌─keys─┐
│    1 │
└──────┘
```

В источнике две строки с ключом 1, в словаре — одна. Какая именно останется, не должно быть частью логики: задай явный выбор в `SOURCE(CLICKHOUSE(QUERY '…'))`, например через `argMax`.

## Компромиссы и альтернативы

- Хеш-соединение быстрое и прожорливое; сортирующее слияние и `grace_hash` медленнее, зато переживают большие объёмы.
- Словарь даёт самый быстрый поиск ценой постоянной памяти и отставания.
- Денормализация ускоряет чтение и усложняет исправления.
- Таблица с движком `Join` хранит готовую хеш-таблицу, но жёстко фиксирует вид и строгость соединения.

## Вопросы с собеседований

**1. Какую таблицу ставить справа и почему?**

<details><summary>Ответ</summary>

Меньшую: из неё строится структура в памяти. Оптимизатор может переставить стороны, но на это не стоит рассчитывать.

</details>

**2. Что окажется в колонках без пары при `LEFT JOIN`?**

<details><summary>Ответ</summary>

Значения по умолчанию типа, пока `join_use_nulls = 0`.

</details>

**3. Чем `ANY` отличается от `SEMI`?**

<details><summary>Ответ</summary>

`LEFT ANY` сохраняет все левые строки, добавляя не больше одной пары; `LEFT SEMI` оставляет только те, у которых пара есть.

</details>

**4. Для чего `ASOF JOIN`?**

<details><summary>Ответ</summary>

Взять значение, действовавшее на момент события: курс, цену, версию конфигурации.

</details>

**5. Что делать, если правая таблица не помещается в память?**

<details><summary>Ответ</summary>

Уменьшить её фильтром и агрегацией; выбрать `grace_hash` или `full_sorting_merge`; пересмотреть модель — денормализовать.

</details>

**6. Что такое словарь?**

<details><summary>Ответ</summary>

Структура «ключ → атрибуты» в памяти сервера, загружаемая из источника и обновляемая по `LIFETIME`.

</details>

**7. Когда словарь устаревает?**

<details><summary>Ответ</summary>

С момента изменения источника до следующего обновления; принудительно — `SYSTEM RELOAD DICTIONARY`.

</details>

**8. Почему денормализация в ClickHouse дешевле, чем в OLTP?**

<details><summary>Ответ</summary>

Колонки хранятся отдельно и сжимаются: повторы почти бесплатны, а запросы читают только нужные колонки.

</details>

**9. Чем плох `JOIN` внутри материализованного представления?**

<details><summary>Ответ</summary>

Срабатывает только вставка в левую таблицу, а правая читается на каждый вставляемый блок.

</details>

**10. Что делает `GLOBAL JOIN`?**

<details><summary>Ответ</summary>

В распределённом запросе вычисляет правую сторону один раз и передаёт всем шардам, чтобы они соединяли с полными данными.

</details>

## Шпаргалка

| Хочу | Как |
|---|---|
| Все пары | `INNER JOIN` |
| Только проверить наличие | `LEFT SEMI JOIN` или `IN` |
| Найти отсутствующие | `LEFT ANTI JOIN` или `NOT IN` |
| `NULL` у отсутствующих | `SETTINGS join_use_nulls = 1` |
| Значение на момент | `ASOF LEFT JOIN … AND a.ts >= b.ts` |
| Не помещается в память | `join_algorithm = 'grace_hash'` |
| Справочник в памяти | `CREATE DICTIONARY` + `dictGet` |

## Связанные материалы

- [Материализованные представления](../06-materialized-views-and-projections/expert.ru.md) — `JOIN` в представлении
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [ClickHouse: JOIN clause](https://clickhouse.com/docs/sql-reference/statements/select/join)
- [ClickHouse: Minimize and optimize JOINs](https://clickhouse.com/docs/best-practices/minimize-optimize-joins)
- [ClickHouse: Dictionaries](https://clickhouse.com/docs/dictionary)
- [ClickHouse: CREATE DICTIONARY](https://clickhouse.com/docs/sql-reference/statements/create/dictionary)
- [ClickHouse: Join table engine](https://clickhouse.com/docs/engines/table-engines/special/join)
