---
title: "JSON, поиск и векторы: экспертный уровень"
lang: ru
track: redis
kind: module
doc: expert
slug: 12-json-search-and-vectors
part: 3
tags: [redis, json, search, vector-search, vector-set, time-series, hnsw, interview]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# JSON, поиск и векторы: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · [2. Продвинутый](advanced.ru.md) · **3. Экспертный** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая](basics.ru.md) и [продвинутая](advanced.ru.md) теория · **Время:** ~4 ч

Все примеры запущены на Redis 8.12.2 и redis-py 8.2.0. Список команд получен из `COMMAND LIST FILTERBY MODULE` на этом сервере.

## Справочник

### JSON

| Команда | Что делает |
|---|---|
| `JSON.SET key path value [NX\|XX]` | записывает значение; новый ключ — только в корень |
| `JSON.GET key [INDENT s] [NEWLINE s] [SPACE s] [path ...]` | читает по одному или нескольким путям |
| `JSON.MGET key [key ...] path` | один путь из многих ключей; отсутствующий ключ даёт `nil` |
| `JSON.MSET key path value [key path value ...]` | атомарная запись нескольких ключей |
| `JSON.MERGE key path value` | слияние (RFC 7396): `null` удаляет поле |
| `JSON.DEL` / `JSON.FORGET` | удаляет путь (синонимы) |
| `JSON.TYPE`, `JSON.RESP`, `JSON.DEBUG MEMORY` | тип значения, представление в RESP, расход памяти |
| `JSON.NUMINCRBY`, `JSON.NUMMULTBY`, `JSON.NUMPOWBY` | арифметика над числом |
| `JSON.STRAPPEND`, `JSON.STRLEN` | строки |
| `JSON.ARRAPPEND`, `ARRINDEX`, `ARRINSERT`, `ARRLEN`, `ARRPOP`, `ARRTRIM` | массивы |
| `JSON.OBJKEYS`, `JSON.OBJLEN` | объекты |
| `JSON.TOGGLE`, `JSON.CLEAR` | инвертирование булева; очистка контейнера или обнуление числа |

### Поиск (`FT.*`)

| Группа | Команды |
|---|---|
| Индекс | `FT.CREATE`, `FT.ALTER`, `FT.DROPINDEX`, `FT._LIST`, `FT.INFO`, `FT.TAGVALS` |
| Запросы | `FT.SEARCH`, `FT.AGGREGATE`, `FT.HYBRID`, `FT.EXPLAIN`, `FT.EXPLAINCLI`, `FT.PROFILE` |
| Курсоры | `FT.CURSOR READ\|DEL\|GC` (вместе с `FT.AGGREGATE … WITHCURSOR`) |
| Псевдонимы | `FT.ALIASADD`, `FT.ALIASUPDATE`, `FT.ALIASDEL`, `FT.ALIASLIST` |
| Текст | `FT.SYNUPDATE`, `FT.SYNDUMP`, `FT.DICTADD`, `FT.DICTDEL`, `FT.DICTDUMP`, `FT.SPELLCHECK` |
| Подсказки | `FT.SUGADD`, `FT.SUGGET`, `FT.SUGDEL`, `FT.SUGLEN` |
| Настройка | `FT.CONFIG GET\|SET\|HELP` |
| Устаревшие | `FT.ADD`, `FT.DEL`, `FT.GET`, `FT.MGET`, `FT.SAFEADD`, `FT.DROP` |

> ⚠️ Проверить: команды `FT.HYBRID` и `FT.PROFILE` присутствуют, но здесь описаны только по названию; запускалась лишь `FT.PROFILE` (возвращает результат запроса и профиль по шарду со временем разбора и итераторов).

Типы полей схемы: `TEXT`, `TAG`, `NUMERIC`, `GEO`, `VECTOR` (`HNSW` или `FLAT`), у `VECTOR` обязательные `TYPE`, `DIM`, `DISTANCE_METRIC`.

> ⚠️ Проверить: полный перечень типов полей и их опций (`GEOSHAPE`, `INDEXEMPTY`, `PHONETIC` и других) сверен только по документации, не запускался.

### Vector sets

| Команда | Что делает |
|---|---|
| `VADD key [REDUCE n] VALUES dim v… \| FP32 blob  element [Q8\|NOQUANT\|BIN] [SETATTR json] …` | добавляет или обновляет элемент |
| `VSIM key VALUES dim v… \| ELE name [WITHSCORES] [COUNT n] [EF n] [FILTER expr] …` | поиск ближайших |
| `VCARD`, `VDIM`, `VEMB`, `VISMEMBER`, `VRANDMEMBER`, `VRANGE`, `VLINKS`, `VINFO` | сведения о наборе |
| `VREM`, `VSETATTR`, `VGETATTR` | удаление, атрибуты |

> ⚠️ Проверить: точный синтаксис `VADD` (варианты `FP32`, `NOQUANT`, `BIN`) и `VSIM` (`FILTER-EF`, `TRUTH`, `NOTHREAD`) сверен по документации, запускались формы с `VALUES`, `ELE`, `REDUCE`, `Q8`, `SETATTR`, `WITHSCORES`, `COUNT`, `EF`, `FILTER`.

### Time series

`TS.CREATE`, `TS.ALTER`, `TS.ADD`, `TS.MADD`, `TS.INCRBY`, `TS.DECRBY`, `TS.DEL`, `TS.GET`, `TS.MGET`, `TS.RANGE`, `TS.REVRANGE`, `TS.MRANGE`, `TS.MREVRANGE`, `TS.CREATERULE`, `TS.DELETERULE`, `TS.QUERYINDEX`, `TS.QUERYLABELS`, `TS.INFO`; в 8.12.2 есть также `TS.NRANGE`, `TS.NREVRANGE` и `TS.READ`.

> ⚠️ Проверить: назначение `TS.NRANGE`, `TS.NREVRANGE`, `TS.READ`, `TS.QUERYLABELS` не проверялось.

Параметры `TS.CREATE`: `RETENTION`, `ENCODING` (по умолчанию сжатый), `CHUNK_SIZE` (по умолчанию 4096), `DUPLICATE_POLICY` (`BLOCK` по умолчанию в 8.12.2, `FIRST`, `LAST`, `MIN`, `MAX`, `SUM`), `LABELS`.

> ⚠️ Проверить: допустимые значения `ENCODING` и полный список политик `DUPLICATE_POLICY` сверялись по документации. Подтверждены `BLOCK` (значение по умолчанию в `TS.INFO`) и `SUM`.

Агрегаторы в `TS.RANGE`: подтверждены `avg`, `max`, `count`. Остальные (`min`, `sum`, `first`, `last`, `range`, `std.p` и т. д.) перечислены в документации.

## Внутреннее устройство

### Типы ключей

```text
> TYPE user:1
ReJSON-RL
> TYPE vs
vectorset
> TYPE t:temp
TSDB-TYPE
```

Это отдельные типы данных. `EXPIRE`, `TTL`, `RENAME`, `DEL` работают как обычно (`EXPIRE j 100` → `TTL j` вернул `100`, `RENAME` сохранил документ). Индекс `FT.*` типа ключа не имеет: он живёт отдельно и следит за ключами по префиксу.

### JSON: числа и типы

У числа два типа в `JSON.TYPE`: целое и дробное.

```text
> JSON.SET j $ '{"a":2,"s":"x"}'
> JSON.TYPE j $.a
1) "integer"
> JSON.SET j $.a 1.5
> JSON.TYPE j $.a
1) "number"
> JSON.SET j $.big 12345678901234567890
> JSON.GET j $.big
"[12345678901234567890]"
```

Большое целое сохранилось без потери точности. `JSON.DEBUG MEMORY user:1` показывает размер документа в байтах (для примера из [основ](basics.ru.md) — 176).

### Индекс — отдельная структура рядом с данными

Индекс `FT.*` построен поверх ключей: ключ хранит данные, индекс — дополнительные структуры. Из этого видно:

- `FT.DROPINDEX idx` удаляет индекс, а ключи остаются; `DD` удаляет и их.
- Ключ, не подошедший под тип поля, остаётся в базе, но не в индексе (`hash_indexing_failures`).
- `FT.ALIASADD al idx` создаёт псевдоним: запросы к `al` работают как к `idx`. Это позволяет заменить индекс без смены клиентского кода (`FT.ALIASUPDATE`).
- `FT.SYNUPDATE idx g1 coffee espresso` объявляет синонимы: запрос `espresso` нашёл документ со словом `coffee`.
- `FT.SPELLCHECK idx cofee` предлагает исправление `coffee` с оценкой `0.5`.

### Vector set — граф HNSW

`VINFO` показывает параметры структуры:

```text
> VINFO vs
quant-type: int8 · hnsw-m: 16 · vector-dim: 3 · projection-input-dim: 0 · size: 3 · max-level: 0 · attributes-count: 0 · vset-uid: 0 · hnsw-max-node-uid: 4
```

`VLINKS vs cat` вернул соседей элемента в графе (`kitten`, `car`). `hnsw-max-node-uid` не уменьшился после `VREM`: после удаления одного из четырёх элементов `size` равен 3, а `hnsw-max-node-uid` — 4. `VADD` существующего элемента обновляет его и возвращает `0`; новый — `1`.

### Time series: чанки

```text
> TS.INFO t:temp
totalSamples: 5 · memoryUsage: 6232 · firstTimestamp: 1000 · lastTimestamp: 61000 · retentionTime: 0 · chunkCount: 1 · chunkSize: 4096 · chunkType: compressed · duplicatePolicy: block · labels: {room: kitchen, kind: temp}
```

Ряд хранится чанками размером 4096 байт со сжатием. Даже пять точек занимают целиком выделенный чанк (`memoryUsage: 6232`), поэтому много мелких рядов дорогие по памяти.

## Подвохи

### 1. `$` возвращает массив, путь без `$` — значение

```text
> JSON.GET user:1 $.name
"[\"Ann\"]"
> JSON.GET user:1 name
"\"Ann\""
```

### 2. `NX`/`XX` в `JSON.SET` молча возвращают `nil`

Условная запись, которая не сработала, не даёт ошибки, и об этом легко не узнать:

```text
> JSON.SET user:1 $.age 99 NX
(nil)
```

### 3. Новый ключ создаётся только записью в корень

```text
> JSON.SET user:2 $.a 1
(error) ERR new objects must be created at the root
```

### 4. Операции не по типу возвращают `nil`, а не ошибку

`JSON.NUMINCRBY j $.s 1` на строковом значении вернул `[null]`, `JSON.ARRAPPEND user:1 $.name '"c"'` на строке — `[nil]`. Ошибки нет: результат — массив с `nil` для каждого подходящего пути. В многопутевых запросах это удобно, в одиночных — легко пропустить.

### 5. Некорректный JSON отклоняется

```text
> JSON.SET user:1 $.bad '{x'
(error) ERR key must be a string at line 1 column 2
```

### 6. `JSON.MERGE` с `null` удаляет поле

После `JSON.MERGE user:1 $ '{"addr":{"city":null,"country":"FR"}}'` у адреса исчез `city`, добавилась `country`, а `street` остался: `[{"street":"x","country":"FR"}]`. Это правило слияния RFC 7396, а не запись `null`.

### 7. `JSON.TOGGLE` на отсутствующем пути

```text
> JSON.TOGGLE user:1 $.nope
(empty array)
```

### 8. Поиск: по умолчанию 10 результатов

`FT.SEARCH` вернул 15 совпадений, но только 10 документов. Без `LIMIT` вы можете незаметно потерять данные.

### 9. Дефис в теге надо экранировать

`@tag:{e-mail}` — синтаксическая ошибка, `@tag:{e\-mail}` — верный запрос.

### 10. Теги нечувствительны к регистру

`@city:{paris}` и `@city:{PARIS}` оба нашли документ со значением `Paris`. `FT.TAGVALS` возвращает значения в нижнем регистре.

### 11. Стоп-слова и основы слов

Запрос `the` не находит ничего (стоп-слово), `worlds` находит `world` (основа). Для слова `hel` без звёздочки результатов нет; нужен `hel*`.

### 12. KNN в гибридном запросе возвращает не по расстоянию

В запросе `(@title:car|@title:cat)=>[KNN 2 @emb $q AS dist]` с вектором `(0, 1, 0)` первым пришёл `cat` с расстоянием 1, а `car` с расстоянием 0 — вторым. Добавляйте `SORTBY dist`.

### 13. Неверные данные не ломают запись, но выпадают из индекса

`HSET p:1 age x` для числового поля прошёл успешно, а в `FT.INFO` счётчик `hash_indexing_failures` вырос до 1.

### 14. Дубликат метки времени в time series

```text
> TS.ADD t:temp 2000 99
(error) TSDB: Error at upsert, update is not supported when DUPLICATE_POLICY is set to BLOCK mode, or either current or new value is NaN and DUPLICATE_POLICY is MAX/MIN/SUM
```

Чтобы повторные записи складывались, задайте `DUPLICATE_POLICY SUM` при создании.

### 15. `ALIGN start` требует явного начала

```text
> TS.RANGE t:temp - + ALIGN start AGGREGATION count 2000 EMPTY
(error) TSDB: start alignment can only be used with explicit start timestamp
```

С явным началом (`TS.RANGE t 1000 + ALIGN start AGGREGATION count 30000 EMPTY`) сработало: пустые окна возвращаются с нулём (`[[1000, 2.0], [31000, 0.0], [61000, 1.0]]`).

### 16. Сводный ряд содержит только закрытые окна

Точка 2100 в источнике не появилась в `t:down`, потому что окно `[2000, 3000)` ещё не закрыто.

### 17. Правило применяется только к новым точкам

Если создать `TS.CREATERULE` **после** того, как в источник уже записаны данные, приёмник остаётся пустым: в проверке источник имел точки до 90000 мс, правило создали позже, добавили точки 120000 и 150000 — `TS.RANGE` приёмника вернул `[]`. Создавайте правило до записи данных (с правилом до записи приёмник получил `[(0, 15.0), (60000, 40.0)]`).

## Компромиссы и альтернативы

| Задача | Redis | Альтернатива | Когда выбирать |
|---|---|---|---|
| Документы | JSON | хэши + строки, MongoDB, PostgreSQL `jsonb` | JSON, если данные и так в Redis и нужны быстрые частичные обновления |
| Полнотекстовый поиск | `FT.*` | [OpenSearch](../../../opensearch/overview.ru.md) | `FT.*` для сотен тысяч документов в памяти; OpenSearch для больших корпусов и сложного анализа текста |
| Ближайшие соседи | `FT.*` с `VECTOR` или vector set | специализированные векторные базы, `pgvector` | vector set для простых эмбеддингов, `FT.*` для гибридных запросов |
| Метрики | time series | [ClickHouse](../../../clickhouse/overview.ru.md), Prometheus | time series для горячих данных в памяти |
| Аналитика с соединениями | — | [PostgreSQL](../../../postgresql/overview.ru.md) | Redis не заменяет реляционную модель |

Все эти структуры живут в памяти: индексы и векторы увеличивают расход (см. [модуль 13](../13-performance-and-memory/overview.ru.md)).

## Вопросы с собеседований

<details>
<summary>1. Почему `JSON.GET key $.name` возвращает `["Ann"]`, а не `"Ann"`?</summary>

Выражения с `$` — JSONPath, который может совпасть с несколькими местами (например, `$..name`), поэтому ответ всегда массив. Путь без `$` (старый синтаксис) возвращает одно значение.
</details>

<details>
<summary>2. Чем JSON отличается от строки с сериализованным JSON?</summary>

Строку приходится читать и записывать целиком, а JSON-тип позволяет читать и менять части документа атомарными командами (`JSON.NUMINCRBY`, `JSON.ARRAPPEND`) без передачи всего документа.
</details>

<details>
<summary>3. Что делает `JSON.MERGE` с `null`?</summary>

Удаляет соответствующее поле (правило RFC 7396). Остальные поля сохраняются, новые добавляются.
</details>

<details>
<summary>4. Что произойдёт с документами при `FT.DROPINDEX`?</summary>

Ничего: удаляется только индекс. Документы удаляются, если добавить `DD`.
</details>

<details>
<summary>5. Какой префикс определяет, какие ключи попадут в индекс, и что со старыми ключами?</summary>

`PREFIX` в `FT.CREATE`. Уже существующие ключи с таким префиксом индексируются при создании индекса, новые, изменённые и удалённые ключи отслеживаются автоматически.
</details>

<details>
<summary>6. Почему поиск вернул 10 документов, а `total` показывает 15?</summary>

`LIMIT` по умолчанию возвращает первые 10. Общее число совпадений приходит отдельно; чтобы получить остальные, задайте `LIMIT offset num` (или `LIMIT 0 0`, чтобы получить только счётчик).
</details>

<details>
<summary>7. В чём разница между `TEXT` и `TAG`?</summary>

`TEXT` токенизируется, нормализуется, проходит стоп-слова и приведение к основе — для естественного языка. `TAG` сравнивается как целое значение (регистр не учитывается), для категорий, статусов, идентификаторов; спецсимволы экранируются.
</details>

<details>
<summary>8. Что значит запись `*=>[KNN 2 @emb $q AS dist]`?</summary>

Взять документы, подходящие под условие слева от `=>` (`*` — все), и из них 2 ближайших по полю `emb` к вектору из параметра `q`; расстояние сохранить как `dist`. Требует `DIALECT 2` и `PARAMS`.
</details>

<details>
<summary>9. Чем HNSW отличается от FLAT?</summary>

`FLAT` — точный перебор всех векторов; `HNSW` — приближённый поиск по графу, быстрее на больших наборах, но может пропустить настоящего ближайшего соседа.
</details>

<details>
<summary>10. Как vector set отличается от индекса `FT.*` с полем `VECTOR`?</summary>

Vector set — отдельный тип ключа с элементами и векторами, у него свои команды (`VADD`, `VSIM`), атрибуты в JSON и выражения `FILTER`. Индекс `FT.*` строится над документами и позволяет комбинировать векторы с текстом, тегами и числами в одном запросе.
</details>

<details>
<summary>11. Как читать оценку `VSIM … WITHSCORES`?</summary>

Это нормированное косинусное сходство в диапазоне от 0 до 1: `(cos + 1) / 2`. Для векторов `(1, 0.05, 0)` и `(1, 0, 0)` косинус равен ≈ 0,99875, а оценка — `0.9993762…`. По умолчанию векторы ещё и квантуются до 8 бит (`quant-type: int8`): это экономит память ценой небольшой погрешности.
</details>

<details>
<summary>12. Как в time series посчитать среднее за минутные окна?</summary>

`TS.RANGE key - + AGGREGATION avg 60000`. Окна выравниваются по кратным размеру окна. Для постоянной сводки используйте `TS.CREATERULE источник приёмник AGGREGATION avg 60000`.
</details>

<details>
<summary>13. Почему `TS.ADD` вернул ошибку при повторной записи в ту же метку?</summary>

Политика дубликатов по умолчанию — `BLOCK`. Для сложения, замены или выбора min/max задайте `DUPLICATE_POLICY` (`SUM`, `LAST`, `MAX` и т. д.) или укажите её в самой команде.
</details>

<details>
<summary>14. Какие ряды выбирает `TS.MRANGE … FILTER`?</summary>

Те, у которых метки удовлетворяют условию (`kind=temp`). Метки задают при создании (`LABELS`). Параметры вроде `COUNT` и `WITHLABELS` указывают до `FILTER`.
</details>

## Шпаргалка

```text
JSON.SET k $ '{...}' · JSON.GET k $.a.b · JSON.NUMINCRBY k $.n 1 · JSON.ARRAPPEND k $.arr '"x"'
FT.CREATE idx ON HASH|JSON PREFIX 1 p: SCHEMA f TEXT|TAG|NUMERIC [SORTABLE] · FT.SEARCH idx "@f:{v} @n:[1 5]" LIMIT 0 20
FT.AGGREGATE idx * GROUPBY 1 @f REDUCE COUNT 0 AS n · FT.DROPINDEX idx [DD] · FT.INFO idx
FT.SEARCH idx "*=>[KNN 5 @emb $q AS d]" PARAMS 2 q <blob> SORTBY d DIALECT 2
VADD vs VALUES 3 x y z name · VSIM vs ELE name COUNT 5 WITHSCORES
TS.CREATE t LABELS k v · TS.ADD t * 1.5 · TS.RANGE t - + AGGREGATION avg 60000 · TS.CREATERULE src dst AGGREGATION avg 60000
```

## Связанные материалы

- Назад: [продвинутая теория](advanced.ru.md); проверка знаний: [квиз](quiz.ru.md), [упражнения](exercises.ru.md).
- [11 · Вероятностные и специальные типы](../11-probabilistic-and-special-types/overview.ru.md); [13 · Производительность и память](../13-performance-and-memory/overview.ru.md).
- [OpenSearch](../../../opensearch/overview.ru.md), [ClickHouse](../../../clickhouse/overview.ru.md), [PostgreSQL](../../../postgresql/overview.ru.md).

## Источники

- [JSON commands](https://redis.io/docs/latest/commands/?group=json), [JSON path](https://redis.io/docs/latest/develop/data-types/json/path/)
- [Search commands](https://redis.io/docs/latest/commands/?group=search), [`FT.CREATE`](https://redis.io/docs/latest/commands/ft.create/), [`FT.SEARCH`](https://redis.io/docs/latest/commands/ft.search/), [`FT.AGGREGATE`](https://redis.io/docs/latest/commands/ft.aggregate/)
- [Vector sets](https://redis.io/docs/latest/develop/data-types/vector-sets/), [`VADD`](https://redis.io/docs/latest/commands/vadd/), [`VSIM`](https://redis.io/docs/latest/commands/vsim/)
- [Time series](https://redis.io/docs/latest/develop/data-types/timeseries/), [`TS.CREATE`](https://redis.io/docs/latest/commands/ts.create/)
