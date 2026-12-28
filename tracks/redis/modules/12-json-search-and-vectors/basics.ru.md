---
title: "JSON, поиск и векторы: основы"
lang: ru
track: redis
kind: module
doc: basics
slug: 12-json-search-and-vectors
part: 3
tags: [redis, json, search, secondary-index, full-text-search]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# JSON, поиск и векторы: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовый** · [2. Продвинутый](advanced.ru.md) · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Практикум:** команды модуля по шагам, от пустого терминала до очистки, — в [практикуме](practice.ru.md).

**Пререквизиты:** [03 · Хэши, списки, множества](../03-hashes-lists-and-sets/overview.ru.md) · **Время:** ~2 ч


## О чём этот модуль

Хэш из [модуля 03](../03-hashes-lists-and-sets/basics.ru.md) плоский, а искать в Redis можно только по ключу. Реальные данные вложены (пользователь с адресом и тегами), и по ним нужно искать по словам, числам и категориям. Модуль показывает документы JSON с изменением частей и вторичный индекс `FT.*` над хэшами. К концу модуля читатель умеет:

- хранить документ командой `JSON.SET` и менять части по пути;
- читать часть документа и понимать, почему путь с `$` возвращает массив;
- создавать индекс `FT.CREATE` и искать по тексту, тегам и числам;
- выбирать между хэшем, JSON и индексом.

## Модель: книга и предметный указатель

**JSON-документ** — вложенная структура (объекты, массивы, строки, числа), у которой любую часть можно адресовать **путём** (path), например `$.addr.city`. **Вторичный индекс** — отдельная структура, которая заранее раскладывает поля по значениям, чтобы искать не по ключу, а по содержимому. Аналогия: книга и предметный указатель в конце; найти слово в указателе быстрее, чем перелистывать всю книгу, но указатель занимает место и обновляется при каждой правке книги. Индекс Redis следит за изменениями ключей с заданным префиксом сам.

```mermaid
flowchart LR
  W["HSET / JSON.SET p:0 ..."] --> K[(keys with prefix p:)]
  K -->|"auto-updated"| I["index idx: TEXT, TAG, NUMERIC"]
  Q["FT.SEARCH idx query"] --> I
  I -->|"matching keys"| Q
```

## Зачем это нужно

Хэш ([модуль 03](../03-hashes-lists-and-sets/overview.ru.md)) плоский: значения полей — строки. Если у пользователя есть вложенный адрес и список тегов, их приходится сериализовать в строку и перезаписывать целиком при каждой правке. **JSON** хранит документ как есть и позволяет читать и менять его части. А чтобы искать документы по содержимому («все из Парижа старше 35»), поверх ключей строят **индекс**: без него пришлось бы перебирать все ключи.

## JSON

Документ записывается командой `JSON.SET` по корневому пути `$`:

```text
> JSON.SET user:1 $ '{"name":"Ann","age":30,"tags":["a","b"],"addr":{"city":"Paris","zip":"75"}}'
OK
> JSON.GET user:1
"{\"name\":\"Ann\",\"age\":30,\"tags\":[\"a\",\"b\"],\"addr\":{\"city\":\"Paris\",\"zip\":\"75\"}}"
> TYPE user:1
ReJSON-RL
```

Тип ключа в `TYPE` — `ReJSON-RL`. Путь выбирает часть документа. Выражения, начинающиеся с `$`, всегда возвращают **массив** найденных значений (путь может сопоставиться с несколькими местами):

```text
> JSON.GET user:1 $.name
"[\"Ann\"]"
> JSON.GET user:1 $.addr.city $.age
"{\"$.addr.city\":[\"Paris\"],\"$.age\":[30]}"
> JSON.GET user:1 name
"\"Ann\""
```

Путь без `$` (старый синтаксис) возвращает одно значение, а не массив. Новый код пишите с `$`.

### Изменение частей

Чтобы поменять часть документа, не перезаписывая его, есть команды по типам:

```text
> JSON.NUMINCRBY user:1 $.age 1
"[31]"
> JSON.STRAPPEND user:1 $.name '"ie"'
1) (integer) 5
> JSON.ARRAPPEND user:1 $.tags '"c"'
1) (integer) 3
> JSON.ARRLEN user:1 $.tags
1) (integer) 3
> JSON.DEL user:1 $.addr.zip
(integer) 1
> JSON.GET user:1
"{\"name\":\"Annie\",\"age\":31,\"tags\":[\"a\",\"b\",\"c\"],\"addr\":{\"city\":\"Paris\"}}"
```

Строковые значения в `JSON.STRAPPEND` и `JSON.ARRAPPEND` передают как JSON, то есть вместе с кавычками (`'"ie"'`). Каждая такая команда выполняется атомарно, как и остальные команды Redis.

`JSON.SET` умеет условную запись: `NX` — только если пути ещё нет, `XX` — только если есть. Если условие не выполнено, ответ `nil`:

```text
> JSON.SET user:1 $.age 99 NX
(nil)
> JSON.SET user:1 $.nick '"an"' XX
(nil)
```

Новый ключ можно создать только записью в корень:

```text
> JSON.SET user:2 $.a 1
(error) ERR new objects must be created at the root
```

### redis-py

```python
import redis
r = redis.Redis(decode_responses=True, protocol=2)
r.json().set("user:1", "$", {"name": "Ann", "age": 30, "tags": ["a", "b"], "addr": {"city": "Paris"}})
print(r.json().get("user:1", "$.name"))
print(r.json().numincrby("user:1", "$.age", 1), r.json().arrappend("user:1", "$.tags", "c"))
print(r.json().get("user:1"))
```

```text
['Ann']
[31] [3]
{'name': 'Ann', 'age': 31, 'tags': ['a', 'b', 'c'], 'addr': {'city': 'Paris'}}
```

Клиент сам сериализует Python-объекты в JSON.

## Поиск: первый индекс

Индекс создаёт `FT.CREATE`. Он описывает, **какие ключи** индексировать (`ON HASH` или `ON JSON`, `PREFIX`) и **какие поля** (`SCHEMA`) с типами. Возьмём хэши `p:*`:

```python
from redis.commands.search.field import TextField, NumericField, TagField
from redis.commands.search.index_definition import IndexDefinition, IndexType
from redis.commands.search.query import Query

people = [("Ann", 30, "Paris", "loves cats and coffee"),
          ("Bob", 20, "Berlin", "runs marathons"),
          ("Cy", 40, "Paris", "coffee roaster and cat lover")]
for i, (n, a, c, b) in enumerate(people):
    r.hset(f"p:{i}", mapping={"name": n, "age": a, "city": c, "bio": b})

r.ft("idx").create_index(
    [TextField("name", sortable=True), NumericField("age", sortable=True),
     TagField("city"), TextField("bio")],
    definition=IndexDefinition(prefix=["p:"], index_type=IndexType.HASH))
```

Эквивалент в `redis-cli`:

```text
> FT.CREATE idx ON HASH PREFIX 1 p: SCHEMA name TEXT SORTABLE age NUMERIC SORTABLE city TAG bio TEXT
OK
```

Три главных типа поля:

| Тип | Для чего | Пример условия |
|---|---|---|
| `TEXT` | полнотекстовый поиск со словами и морфологией | `coffee`, `@bio:coffee` |
| `TAG` | точные значения (категория, город, статус) | `@city:{Paris}` |
| `NUMERIC` | числа и диапазоны | `@age:[35 +inf]` |

Индекс уже знает о существующих ключах с префиксом и сам следит за новыми, изменёнными и удалёнными. Запросы выполняет `FT.SEARCH`:

```python
def show(q):
    res = r.ft("idx").search(q)
    print(res.total, [(d.id, d.name) for d in res.docs])

show(Query("coffee").return_fields("name"))
show(Query("@city:{Paris} @age:[35 +inf]").return_fields("name"))
show(Query("*").sort_by("age", asc=False).paging(0, 2).return_fields("name"))
show(Query("@bio:coffee -@name:Cy").return_fields("name"))
```

```text
2 [('p:0', 'Ann'), ('p:2', 'Cy')]
1 [('p:2', 'Cy')]
3 [('p:2', 'Cy'), ('p:0', 'Ann')]
1 [('p:0', 'Ann')]
```

Разбор:

- `coffee` — слово ищется во всех полях `TEXT`; нашлись два человека.
- `@city:{Paris} @age:[35 +inf]` — условия через пробел объединяются по «И»: из Парижа и от 35 лет.
- `*` — все документы; `sort_by("age", asc=False)` сортирует по убыванию (поле должно быть `SORTABLE`), `paging(0, 2)` берёт первые два, а `total` показывает 3: общее число совпадений.
- `-@name:Cy` — исключение.

Те же запросы на `redis-cli`: `FT.SEARCH idx "@city:{Paris} @age:[35 +inf]" RETURN 1 name`.

## Что выбрать

| Нужно | Что взять |
|---|---|
| Читать и менять части вложенного документа | JSON |
| Достать значение по ключу целиком | обычная строка или хэш |
| Искать по нескольким полям, диапазонам, словам | индекс `FT.*` поверх хэшей или JSON |
| Только точечные чтения по ключу | индекс не нужен |

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| читать и менять части вложенного документа | JSON | строка с JSON (перезапись целиком) |
| достать значение по ключу целиком | строка или хэш | JSON |
| искать по словам, тегам и диапазонам | индекс `FT.*` | `SCAN` с фильтром в приложении |
| только точечные чтения по ключу | индекс не нужен | индекс (память и запись дороже) |
| сложная аналитика и агрегации над большими данными | [OpenSearch](../../../opensearch/overview.ru.md) или [ClickHouse](../../../clickhouse/overview.ru.md) | индекс Redis |

Сравнение с аналогами: Полнотекстовые индексы Redis близки к [OpenSearch](../../../opensearch/overview.ru.md), но живут в памяти и рассчитаны на небольшие быстрые выборки; для больших корпусов текстов и аналитики лучше поисковый движок. Документный JSON напоминает [MongoDB](../../../mongodb/overview.ru.md) без возможностей запросов СУБД. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Выполните `JSON.GET u1 $.missing` для документа без такого поля. Что вернётся?
2. Для документа `{"a":[1,2],"n":1}` выполните `JSON.NUMINCRBY u1 $.n 4` и `JSON.ARRAPPEND u1 $.a 3`. Что вернёт каждая команда?
3. В индексе из текста выполните `FT.SEARCH idx cat`. Сколько документов найдётся, если в тексте есть «cats» и «cat»?

<details>
<summary>Ответы</summary>

1. Пустой массив `[]`: путь с `$` всегда возвращает массив совпадений, а совпадений нет.
2. `[5]` (команды по пути с `$` возвращают массив результатов) и `[3]`; затем `JSON.GET u1 $.a` вернёт `[[1,2,3]]`.
3. Два: слово приводится к основе (морфология), поэтому «cats» и «cat» совпадают с запросом `cat`.

</details>

## Частые ошибки новичков

- ❌ Ждать, что `JSON.GET key $.name` вернёт просто строку → ✅ путь с `$` возвращает массив.
- ❌ Передавать строку в `JSON.ARRAPPEND` без кавычек → ✅ значения передаются как JSON: `'"c"'`.
- ❌ Создавать индекс без `PREFIX` или с неверным префиксом → ✅ индексируются только ключи с этим префиксом.
- ❌ Сортировать по полю, не объявленному `SORTABLE` → ✅ объявляйте такие поля заранее (подробности в [продвинутом уровне](advanced.ru.md)).
- ❌ Использовать `FT.SEARCH` как замену `SCAN` по всей базе → ✅ индекс дорогой по памяти и нужен для запросов по содержимому.

## Итоги

- `JSON.SET key $ '{...}'` пишет документ; части меняют командами `JSON.NUMINCRBY`, `JSON.ARRAPPEND`, `JSON.STRAPPEND`, `JSON.DEL` по пути.
- Путь с `$` возвращает массив совпадений, старый путь без `$` — одно значение; значения в командах передают как JSON.
- `FT.CREATE` описывает, какие ключи по префиксу индексировать и какие поля: `TEXT`, `TAG`, `NUMERIC`.
- Индекс сам следит за изменением ключей с префиксом; сортировать можно по полям `SORTABLE`.
- Индекс стоит памяти и записи: его заводят только там, где нужен поиск, а не чтение по ключу.

**Дальше:** что делать, когда Redis работает медленно или занимает слишком много памяти, — в [модуле 13](../13-performance-and-memory/basics.ru.md).

## Связанные материалы

- Назад: [11 · Вероятностные и специальные типы](../11-probabilistic-and-special-types/overview.ru.md). Дальше: [продвинутая теория](advanced.ru.md).
- [03 · Хэши, списки, множества](../03-hashes-lists-and-sets/overview.ru.md); [OpenSearch](../../../opensearch/overview.ru.md) как специализированный поисковый движок.

## Источники

- [JSON](https://redis.io/docs/latest/develop/data-types/json/), [JSON paths](https://redis.io/docs/latest/develop/data-types/json/path/)
- [Redis Search: запросы и индексы](https://redis.io/docs/latest/develop/ai/search-and-query/), [`FT.CREATE`](https://redis.io/docs/latest/commands/ft.create/), [`FT.SEARCH`](https://redis.io/docs/latest/commands/ft.search/)
