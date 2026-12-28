---
title: "JSON, поиск и векторы: продвинутый уровень"
lang: ru
track: redis
kind: module
doc: advanced
slug: 12-json-search-and-vectors
part: 3
tags: [redis, json, search, aggregation, vector-search, knn, hnsw, vector-set, time-series]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# JSON, поиск и векторы: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · **2. Продвинутый** · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~4 ч

Все выводы получены на Redis 8.12.2 и redis-py 8.2.0.

## Индекс поверх JSON

Индекс можно строить и по JSON-документам: поля описывают путями, а имя в запросах задаёт `AS`:

```text
> JSON.SET j:1 $ '{"name":"Ann","age":30,"tags":["a","b"]}'
> JSON.SET j:2 $ '{"name":"Bob","age":20,"tags":["b"]}'
> FT.CREATE jidx ON JSON PREFIX 1 j: SCHEMA $.name AS name TEXT $.age AS age NUMERIC $.tags[*] AS tags TAG
OK
> FT.SEARCH jidx "@tags:{b}" RETURN 1 name
```

Запрос по тегу `b` нашёл оба документа: путь `$.tags[*]` индексирует каждый элемент массива как отдельный тег. Запрос без `RETURN` вернул документ целиком под полем `$`:

```text
> FT.SEARCH jidx "@age:[25 50]"
```

```text
1 [('j:1', {'$': '{"name":"Ann","age":30,"tags":["a","b"]}'})]
```

(результат: один документ `j:1`, в поле `$` лежит весь JSON). Чтобы получить отдельные поля, укажите `RETURN`.

## Как работают типы полей

- **`TEXT`**: текст разбивается на слова, приводится к нижнему регистру, из него убираются стоп-слова (например, `the`) и слова сводятся к основе (stemming). Поэтому `worlds` находит `world`, а `the` не находит ничего:

```text
> FT.SEARCH i worlds NOCONTENT     → 15 документов с "hello world"
> FT.SEARCH i the NOCONTENT        → 0
```

- Префикс ищется со звёздочкой: `@t:wor*`. Слово без звёздочки (`hel`) целиком — не префикс, оно ничего не находит. Нечёткий поиск задают процентами: `%helo%` находит `hello` (одна правка).
- **`TAG`**: значения сравниваются целиком, без разбиения на слова. Служебные символы (дефис, точка) в тегах нужно экранировать обратной косой чертой:

```text
> FT.SEARCH i "@tag:{e-mail}" NOCONTENT
(error) SEARCH_SYNTAX Syntax error at offset 12 near mail
> FT.SEARCH i "@tag:{e\-mail}" NOCONTENT
1) (integer) 1
2) "d:0"
```

- **`NUMERIC`**: диапазоны `[10 20]`, `(` исключает границу: `@age:[(20 40]` — больше 20 и не больше 40; бесконечности — `-inf`, `+inf`.
- **`SORTABLE`** на поле хранит значение для быстрой сортировки; без него `SORTBY` по полю недоступен.

## Поведение запросов

По умолчанию `FT.SEARCH` возвращает **10** результатов, даже если совпадений больше:

```text
> FT.SEARCH i hello NOCONTENT
(15 совпадений, возвращено 10 идентификаторов)
> FT.SEARCH i hello LIMIT 0 100 NOCONTENT
(15 совпадений, возвращено 15)
```

Число в первом элементе ответа — общее количество совпадений, а не длина списка. `LIMIT 0 0` вернёт только счётчик. Максимум выдачи задаёт параметр `MAXSEARCHRESULTS` (`FT.CONFIG GET MAXSEARCHRESULTS` в 8.12.2 вернул `1000000`).

Версия синтаксиса запросов называется **диалектом**; `DEFAULT_DIALECT` в этой версии равен `1`. Векторный поиск и многие новые возможности требуют `DIALECT 2` (см. ниже).

> ⚠️ Проверить: какой диалект рекомендует документация для запросов общего вида в 8.12 и чем он отличается от первого.

## Агрегации

`FT.AGGREGATE` обрабатывает результат как конвейер: группировки, редьюсеры, сортировка:

```python
from redis.commands.search import aggregation as agg, reducers
req = (agg.AggregateRequest("*")
       .group_by("@city", reducers.count().alias("n"), reducers.avg("@age").alias("avg"))
       .sort_by("@n"))
print(r.ft("idx").aggregate(req).rows)
```

```text
[['city', 'Berlin', 'n', '1', 'avg', '20'], ['city', 'Paris', 'n', '2', 'avg', '35']]
```

Поля для группировки и редьюсеров должны быть в индексе (лучше `SORTABLE` для числовых). Эквивалент в `redis-cli`: `FT.AGGREGATE idx * GROUPBY 1 @city REDUCE COUNT 0 AS n REDUCE AVG 1 @age AS avg`.

## Жизненный цикл индекса

- Индекс следит за ключами с префиксом: добавление, изменение и удаление ключа обновляет его (после `DEL d:0` поиск по этому документу вернул 0 результатов).
- Некорректное значение не ломает запись: хэш `p:1` с `age = "x"` для числового поля записывается, но не попадает в индекс; счётчик `hash_indexing_failures` в `FT.INFO` показывает такие случаи (в проверке: `num_docs: 1`, `hash_indexing_failures: 1`).
- `FT.ALTER idx SCHEMA ADD поле тип` добавляет поле в схему.
- `FT.DROPINDEX idx` удаляет только индекс, документы остаются; с `DD` удаляются и документы (после `FT.DROPINDEX i DD` ключ `d:1` исчез).
- `FT.INFO idx` показывает определение, число документов и состояние индексации; `FT.EXPLAIN` — разбор запроса:

```text
> FT.EXPLAIN idx "@city:{Paris} coffee"
INTERSECT {
  TAG:@city {
    paris
  }
  UNION {
    coffee
    +coffe(expanded)
    coffe(expanded)
  }
}
```

`+coffe(expanded)` — расширение слова до основы. `FT.TAGVALS idx city` возвращает значения тега (`berlin`, `paris` — в нижнем регистре).

## Векторный поиск в индексе

Эмбеддинг хранится в поле хэша как бинарная строка из чисел `float32`, а индекс — с полем `VECTOR`. Алгоритм `HNSW` (приближённый, быстрый на больших данных) или `FLAT` (точный перебор); обязательны `TYPE`, `DIM` и `DISTANCE_METRIC` (`COSINE`, `L2`, `IP`):

```python
import struct
rb = redis.Redis()   # байтовые ответы: эмбеддинги бинарные
def vec(*x): return struct.pack(f"{len(x)}f", *x)

rb.execute_command("FT.CREATE", "vi", "ON", "HASH", "PREFIX", 1, "v:", "SCHEMA",
    "emb", "VECTOR", "HNSW", 6, "TYPE", "FLOAT32", "DIM", 3, "DISTANCE_METRIC", "COSINE",
    "title", "TEXT")
for i, (t, v) in enumerate([("cat", (1, 0, 0)), ("kitten", (0.9, 0.1, 0)),
                            ("car", (0, 1, 0)), ("truck", (0, 0.9, 0.1))]):
    rb.hset(f"v:{i}", mapping={"title": t, "emb": vec(*v)})

res = rb.execute_command("FT.SEARCH", "vi", "*=>[KNN 2 @emb $q AS dist]",
    "PARAMS", 2, "q", vec(1, 0.05, 0), "SORTBY", "dist", "RETURN", 2, "title", "dist", "DIALECT", 2)
```

Запрос `*=>[KNN 2 @emb $q AS dist]` читается так: взять все документы (`*`) и из них 2 ближайших к вектору `$q` по полю `emb`, расстояние положить в `dist`. Результат (идентификаторы, заголовки и расстояния):

```text
v:0 cat    dist = 0.00124764442444
v:1 kitten dist = 0.00184160470963
```

Для косинусной метрики расстояние `0` — одинаковое направление, чем больше, тем дальше. Запросу `(1, 0.05, 0)` ближе всего `cat`, затем `kitten`.

**Гибридный запрос** сочетает фильтр и KNN: условие стоит перед `=>`.

```text
(@title:car|@title:cat)=>[KNN 2 @emb $q AS dist]     q = (0, 1, 0)
```

Здесь вернулись `cat` (dist 1) и `car` (dist 0), и именно в таком порядке: порядок по умолчанию — не по расстоянию. Без `SORTBY dist` ближайший сосед не обязательно идёт первым.

> **Важно.** Размерность `DIM` и тип (`FLOAT32`) задаются при создании индекса, а байты вектора должны точно им соответствовать.

## Vector sets

**Vector set** — отдельный тип ключа для векторов без `FT.*`: каждому элементу (имя) сопоставлен вектор. `VADD` добавляет, `VSIM` ищет похожих, а оценка сходства — это нормированный косинус `(cos + 1) / 2` в диапазоне от 0 до 1:

```text
> VADD vs VALUES 3 1 0 0 cat
(integer) 1
> VADD vs VALUES 3 0.9 0.1 0 kitten
> VADD vs VALUES 3 0 1 0 car
> VADD vs VALUES 3 0 0.9 0.1 truck
> VCARD vs
(integer) 4
> VDIM vs
(integer) 3
> VSIM vs VALUES 3 1 0.05 0 WITHSCORES COUNT 2
1) "cat"
2) "0.9993762075901031"
3) "kitten"
4) "0.9989067316055298"
> VSIM vs ELE car WITHSCORES COUNT 2
1) "car"
2) "1"
3) "truck"
4) "0.996941864490509"
```

`VSIM … VALUES` ищет по заданному вектору, `VSIM … ELE имя` — по вектору существующего элемента (его самого результат тоже включает: `car` со сходством 1). `VEMB vs cat` возвращает сохранённый вектор, `VREM` удаляет элемент, `TYPE vs` показывает `vectorset`.

К элементам прикрепляют **атрибуты** в JSON и фильтруют по ним:

```text
> VSETATTR vs cat '{"kind":"animal","legs":4}'
(integer) 1
> VSIM vs ELE cat FILTER '.kind == "animal"' COUNT 3
1) "cat"
```

Остальные элементы без атрибута `kind` в выборку не попали. `VINFO vs` показывает параметры (`quant-type: int8`, `hnsw-m: 16`): по умолчанию векторы **квантуются** до 8 бит, поэтому сходство слегка отличается от точного, а память экономится. Опция `Q8` задаёт 8-битное квантование явно, `REDUCE n` — случайную проекцию на меньшую размерность (в проверке: `VADD vs2 REDUCE 2 VALUES 4 …` дал `vector-dim: 2`, `projection-input-dim: 4`). Вектор неправильной длины отклоняется: `Vector dimension mismatch - got 4 but set has 3`.

Выбор между подходами: индекс `FT.*` нужен, когда вектор — одно из полей документа и запрос сочетает текст, теги и числа; vector set проще и экономнее, если нужны только ближайшие соседи по имени с лёгкими атрибутами.

## Time series

**Time series** — ключ с временным рядом: каждая запись — метка времени (мс) и число. Метки (`LABELS`) позволяют искать ряды:

```text
> TS.CREATE t:temp RETENTION 0 LABELS room kitchen kind temp
OK
> TS.ADD t:temp 1000 20
(integer) 1000
> TS.ADD t:temp 2000 22
> TS.ADD t:temp 3000 21
> TS.ADD t:temp 4000 25
> TS.ADD t:temp 61000 30
> TS.GET t:temp
1) (integer) 61000
2) "30"
> TS.RANGE t:temp - +
1) 1) (integer) 1000
   2) "20"
...
```

В Python значения приходят уже числами: `[[1000, 20.0], [2000, 22.0], [3000, 21.0], [4000, 25.0], [61000, 30.0]]`. Агрегация по окнам (бакетам) делается в самом запросе:

```text
> TS.RANGE t:temp 0 10000 AGGREGATION avg 2000
[[0, 20.0], [2000, 21.5], [4000, 25.0]]
> TS.RANGE t:temp - + AGGREGATION max 60000
[[0, 25.0], [60000, 30.0]]
> TS.REVRANGE t:temp - + COUNT 2
[[61000, 30.0], [4000, 25.0]]
```

Окна выравниваются по кратным размеру окна: бакет `[2000, 4000)` содержит 22 и 21, среднее 21,5. `FILTER_BY_VALUE 21 26` оставляет значения из диапазона, `COUNT` ограничивает число.

Запросы сразу по многим рядам идут по меткам:

```text
> TS.QUERYINDEX room=kitchen
[... имена всех рядов с room=kitchen]
> TS.MGET FILTER room=kitchen
> TS.MRANGE - + COUNT 1 FILTER kind=temp
> TS.MRANGE - + WITHLABELS FILTER kind=temp
```

Параметры `COUNT`, `WITHLABELS` и т. п. указывают **до** `FILTER`, иначе будет ошибка разбора (`TSDB: failed parsing labels`).

`TS.INCRBY`/`TS.DECRBY` увеличивают последнее значение (счётчики). **Правила** (`TS.CREATERULE`) автоматически строят сводный ряд:

```text
> TS.CREATE t:src
> TS.CREATE t:down
> TS.CREATERULE t:src t:down AGGREGATION avg 1000
> TS.ADD t:src 100 1
> TS.ADD t:src 200 3
> TS.ADD t:src 1100 10
> TS.ADD t:src 2100 20
> TS.RANGE t:down - +
[[0, 2.0], [1000, 10.0]]
```

В сводный ряд попадают только **закрытые** бакеты: бакет `[2000, 3000)` с точкой 2100 ещё открыт, поэтому его в `t:down` пока нет.

`TS.ADD` с `*` берёт текущее время сервера. Если нужно, чтобы повторная запись в ту же метку складывалась или заменялась, задайте политику дубликатов `DUPLICATE_POLICY` (например, `SUM`):

```text
> TS.CREATE t:c2 DUPLICATE_POLICY SUM
> TS.ADD t:c2 1 5
> TS.ADD t:c2 1 7
> TS.GET t:c2
[1, 12.0]
```

## Лучшие практики

- Индексируйте только нужные поля и объявляйте `SORTABLE` лишь там, где сортируете: индекс увеличивает расход памяти.
- Задавайте `LIMIT` явно и помните про значение по умолчанию 10.
- Для вектора выбирайте метрику по тому, как обучалась модель эмбеддингов, и фиксируйте `DIM`.
- Для ряда с высокой частотой записей ставьте `RETENTION` и строите сводные ряды правилами.
- Храните метки малой кардинальности: по ним работает `FILTER`.

## Частые ошибки

- ❌ Считать, что `FT.SEARCH` вернул все совпадения → ✅ смотрите на общий счётчик и `LIMIT`.
- ❌ Не экранировать дефис в теге → ✅ `@tag:{e\-mail}`.
- ❌ Искать префикс без `*` → ✅ `wor*`.
- ❌ Положиться на порядок гибридного KNN-запроса → ✅ добавлять `SORTBY dist`.
- ❌ Писать в ряд повторно ту же метку времени, не задав политику → ✅ по умолчанию возникнет ошибка (`DUPLICATE_POLICY BLOCK`).

## Связанные материалы

- Назад: [базовая теория](basics.ru.md). Дальше: [экспертная теория](expert.ru.md).
- [11 · Вероятностные и специальные типы](../11-probabilistic-and-special-types/overview.ru.md); [13 · Производительность и память](../13-performance-and-memory/overview.ru.md).
- Аналоги: [OpenSearch](../../../opensearch/overview.ru.md), [PostgreSQL](../../../postgresql/overview.ru.md).

## Источники

- [Redis Search: индексирование](https://redis.io/docs/latest/develop/ai/search-and-query/indexing/), [запросы](https://redis.io/docs/latest/develop/ai/search-and-query/query/), [агрегации](https://redis.io/docs/latest/develop/ai/search-and-query/query/aggregation/)
- [Vector search](https://redis.io/docs/latest/develop/ai/search-and-query/vectors/), [Vector sets](https://redis.io/docs/latest/develop/data-types/vector-sets/)
- [Time series](https://redis.io/docs/latest/develop/data-types/timeseries/), [`TS.RANGE`](https://redis.io/docs/latest/commands/ts.range/), [`TS.CREATERULE`](https://redis.io/docs/latest/commands/ts.createrule/)
