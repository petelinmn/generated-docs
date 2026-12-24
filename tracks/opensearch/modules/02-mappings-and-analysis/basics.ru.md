---
title: "Отображения и анализ: базовая теория"
lang: ru
track: opensearch
kind: module
doc: basics
slug: 02-mappings-and-analysis
part: 1
tags: [mapping, analyzer, inverted-index, text-keyword, nested, dynamic-mapping]
versions: "OpenSearch 3.10.1; opensearch-py 3.2.0"
status: draft
updated: 2026-11-25
---

# Отображения и анализ: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В [модуле 01](../01-opensearch-basics/basics.ru.md) документы записывались и читались по `_id`. Настоящая задача поиска — найти «кружки» по запросу «кружка» или «Blue Mug» по «blue». Для этого OpenSearch не сравнивает строки целиком, а разбирает текст на слова и ищет по ним. К концу модуля читатель умеет:

- объяснять, что такое обратный индекс и анализатор;
- проверять результат разбора текста через `_analyze`;
- читать динамическое отображение и понимать, какие типы выбрал сервер;
- различать поля `text` и `keyword` и выбирать запрос `term` или `match`;
- задавать отображение явно и знать, что тип существующего поля менять нельзя.

## Модель: указатель в конце книги

**Обратный индекс (inverted index)** — структура «слово → список документов», как предметный указатель в конце книги: не нужно листать все страницы, чтобы найти слово. **Терм (term)** — слово после обработки. **Анализатор (analyzer)** — цепочка, превращающая строку в термы: разбиение на слова, приведение к нижнему регистру, отбрасывание лишнего, иногда выделение основы слова (stemming, «mugs» → «mug»). **Отображение (mapping)** — описание типов полей индекса. Анализ выполняется дважды: при записи документа и при разборе текстового запроса, поэтому найдётся то, что дало одинаковые термы.

```mermaid
flowchart LR
  T["Blue Mugs, 2 pcs!"] --> A[analyzer]
  A --> TERMS["blue · mug · 2 · pc"]
  TERMS --> II[("inverted index: term → documents")]
  Q["query: mugs"] --> A2[same analyzer] --> II
```

## Обратный индекс

Вместо «документ → слова» хранится «терм → список документов». Поэтому поиск по слову быстрый, а то, **какие именно термы** получились из строки, решает, найдётся ли она.

## Анализаторы

```python
def analyze(text, analyzer, index=None):
    r = client.indices.analyze(index=index, body={"text": text, "analyzer": analyzer})
    return [t["token"] for t in r["tokens"]]

text = "The QUICK brown-foxes, 2 jumped! user@mail.com"
```

| Анализатор | Результат |
|---|---|
| `standard` | `the, quick, brown, foxes, 2, jumped, user, mail.com` |
| `simple` | `the, quick, brown, foxes, jumped, user, mail, com` |
| `whitespace` | `The, QUICK, brown-foxes,, 2, jumped!, user@mail.com` |
| `stop` | `quick, brown, foxes, jumped, user, mail, com` |
| `keyword` | вся строка одним термом |
| `pattern` | `the, quick, brown, foxes, 2, jumped, user, mail, com` |
| `english` | `quick, brown, fox, 2, jump, user, mail.com` |

Для русского есть анализатор `russian`: «Быстрые лисы прыгали через ленивых собак» → `быстр, лис, прыга, ленив, собак` (стоп-слово «через» отброшено, окончания отсечены). `standard` даёт только нижний регистр: `быстрые, лисы, и, ёжик`.

## Динамическое отображение

```python
client.index(index="d", id="1", params={"refresh": "true"}, body={
    "title": "Hello World", "n": 5, "f": 1.5, "b": True, "when": "2026-01-15T10:00:00Z",
    "day": "2026-01-15", "numstr": "42", "obj": {"a": 1}, "list": [1, 2], "nul": None})
print(client.indices.get_mapping(index="d")["d"]["mappings"]["properties"])
```

| Значение | Тип |
|---|---|
| `"Hello World"`, `"42"` | `text` с подполем `keyword` (`ignore_above: 256`) |
| `5`, `[1, 2]` | `long` |
| `1.5` | `float` |
| `true` | `boolean` |
| `"2026-01-15T10:00:00Z"`, `"2026-01-15"` | `date` |
| `{"a": 1}` | объект с полем `a` |
| `null` | поле не создано |

## `text` и `keyword`

```python
def ids(query, index="d"):
    return [h["_id"] for h in client.search(index=index, body={"query": query})["hits"]["hits"]]

ids({"term": {"title": "Hello World"}})          # []      the indexed terms are "hello", "world"
ids({"term": {"title": "hello"}})                # ['1']
ids({"term": {"title.keyword": "Hello World"}})  # ['1']
ids({"match": {"title": "WORLD"}})               # ['1']   match analyzes the query
```

| | `text` | `keyword` |
|---|---|---|
| Анализируется | да | нет |
| Полнотекстовый поиск | да | нет |
| Точное совпадение, фильтры | неудобно | да |
| Сортировка и агрегации | по умолчанию нет | да |

Сортировка по `text` даёт ошибку: `Text fields are not optimised for operations that require per-document field data ...`. Используйте `title.keyword`.

## Явное отображение

```python
client.indices.create(index="goods", body={"mappings": {"properties": {
    "name": {"type": "text", "analyzer": "english", "fields": {"raw": {"type": "keyword"}}},
    "category": {"type": "keyword"},
    "price": {"type": "double"},
    "created": {"type": "date"}}}})
```

## Что можно изменить

Добавить новое поле можно. Изменить тип существующего — нельзя: `mapper [n] cannot be changed from type [long] to [keyword]`. Нужен новый индекс и перенос данных (reindex).

## Сценарий: как строка становится термами

Скрипт использует те же `OSURL` и `call`, что в [модуле 01](../01-opensearch-basics/basics.ru.md). Он сравнивает три анализатора на одной строке, показывает отображение, выбранное сервером для документа с разными типами значений, проверяет `term` и `match` по полю `text`, пробует сортировку по `text`, задаёт отображение явно с английским анализатором и пытается сменить тип поля. Результаты получены на OpenSearch 3.10.1:

`map.sh`:

```bash
#!/usr/bin/env bash
# Analyzers, dynamic and explicit mappings, term vs match.
set -u
exec 2>&1
OSURL=${OSURL:-http://localhost:19200}
J='Content-Type: application/json'
call() { curl -s -X "$1" "$OSURL$2" -H "$J" ${3:+-d "$3"}; echo; }
call DELETE /d >/dev/null; call DELETE /goods >/dev/null

echo "--- analyzers"
for a in standard english keyword; do
  echo -n "$a: "
  call POST '/_analyze?filter_path=tokens.token' "{\"analyzer\":\"$a\",\"text\":\"Blue Mugs, 2 pcs!\"}"
done

echo "--- dynamic mapping"
call PUT '/d/_doc/1?refresh=true' '{"title":"Hello World","n":5,"f":1.5,"b":true,"day":"2026-01-15","numstr":"42","obj":{"a":1}}' >/dev/null
call GET '/d/_mapping?filter_path=d.mappings.properties.title,d.mappings.properties.n,d.mappings.properties.f,d.mappings.properties.day,d.mappings.properties.numstr'

echo "--- term vs match on a text field"
count() { curl -s "$OSURL/d/_count?filter_path=count" -H "$J" -d "$1"; echo; }
echo -n "term title 'Hello World': ";  count '{"query":{"term":{"title":"Hello World"}}}'
echo -n "term title 'hello': ";        count '{"query":{"term":{"title":"hello"}}}'
echo -n "term title.keyword exact: ";  count '{"query":{"term":{"title.keyword":"Hello World"}}}'
echo -n "match title 'WORLD': ";       count '{"query":{"match":{"title":"WORLD"}}}'

echo "--- sorting by a text field"
curl -s "$OSURL/d/_search?filter_path=error.reason" -H "$J" -d '{"sort":["title"]}' | grep -o 'Text fields are not optimised[^.]*\.' | head -1

echo "--- explicit mapping"
call PUT /goods '{"settings":{"number_of_shards":1,"number_of_replicas":0},"mappings":{"properties":{"name":{"type":"text","analyzer":"english","fields":{"raw":{"type":"keyword"}}},"category":{"type":"keyword"},"price":{"type":"double"}}}}'
call POST '/goods/_analyze?filter_path=tokens.token' '{"field":"name","text":"Blue Mugs"}'

echo "--- changing the type of an existing field"
call PUT /goods/_mapping '{"properties":{"price":{"type":"keyword"}}}' | grep -o 'mapper \[price\][^"]*' | head -1
call PUT /goods/_mapping '{"properties":{"stock":{"type":"integer"}}}'
call DELETE /d >/dev/null; call DELETE /goods >/dev/null
```

```text
--- analyzers
standard: {"tokens":[{"token":"blue"},{"token":"mugs"},{"token":"2"},{"token":"pcs"}]}
english: {"tokens":[{"token":"blue"},{"token":"mug"},{"token":"2"},{"token":"pc"}]}
keyword: {"tokens":[{"token":"Blue Mugs, 2 pcs!"}]}
--- dynamic mapping
{"d":{"mappings":{"properties":{"day":{"type":"date"},"f":{"type":"float"},"n":{"type":"long"},"numstr":{"type":"text","fields":{"keyword":{"type":"keyword","ignore_above":256}}},"title":{"type":"text","fields":{"keyword":{"type":"keyword","ignore_above":256}}}}}}}
--- term vs match on a text field
term title 'Hello World': {"count":0}
term title 'hello': {"count":1}
term title.keyword exact: {"count":1}
match title 'WORLD': {"count":1}
--- sorting by a text field
Text fields are not optimised for operations that require per-document field data like aggregations and sorting, so these operations are disabled by default.
--- explicit mapping
{"acknowledged":true,"shards_acknowledged":true,"index":"goods"}
{"tokens":[{"token":"blue"},{"token":"mug"}]}
--- changing the type of an existing field
mapper [price] cannot be changed from type [double] to [keyword]
{"acknowledged":true}
```

### Разбор

- Одна и та же строка `Blue Mugs, 2 pcs!` даёт разные термы: `standard` — `blue, mugs, 2, pcs` (нижний регистр, пунктуация убрана), `english` — `blue, mug, 2, pc` (ещё и основы слов), `keyword` — всю строку одним термом.
- Динамическое отображение: `5` стало `long`, `1.5` — `float`, строка с датой — `date`. Строка `"42"` и обычный текст стали `text` с подполем `keyword`: число в кавычках числом не считается.
- `term` не анализирует запрос: `Hello World` не совпал с термами `hello` и `world` (0), `hello` совпал (1). `match` разбирает запрос тем же анализатором, поэтому `WORLD` нашёл документ. Для точного совпадения всей строки служит `title.keyword`.
- Сортировка по `text` отклонена с сообщением `Text fields are not optimised…`: для сортировки и агрегаций берут `keyword`.
- В явном отображении `name` анализируется английским анализатором (`Blue Mugs` → `blue, mug`), а подполе `name.raw` остаётся `keyword`. Попытка превратить `price` из `double` в `keyword` отклонена, добавление нового поля `stock` прошло.

## Когда что использовать

| Поле | Подходит | Не подходит, лучше |
|---|---|---|
| название, описание для поиска по словам | `text` + `match` | `keyword`: ищет только всю строку |
| категория, статус, артикул, email | `keyword` + `term` | `text`: артикул «AB-12» разобьётся на части |
| числа и даты для диапазонов | `long`, `double`, `date` | числа как `text` или `keyword` |
| сортировка и агрегации по строке | `keyword` (подполе) | `text` |
| язык с формами слов | анализатор языка (`english`, `russian`) | `standard`: «mugs» и «mug» разные термы |

Сравнение с аналогами: в реляционной базе тип столбца задаётся в `CREATE TABLE`, и поиск по тексту — отдельная функция (см. `tsvector` в [PostgreSQL](../../../postgresql/overview.ru.md)); в OpenSearch тип поля определяет и способ хранения, и допустимые запросы, а менять его нельзя без нового индекса. [Elasticsearch](../15-elasticsearch/basics.ru.md) использует те же понятия отображения и анализатора.

## Попробуйте сами

1. В индексе с английским анализатором по полю `name` лежит `Blue Mugs`. Что вернут `term` с `mugs`, `term` с `mug` и `match` с `mugs`?
2. Выполните `_analyze` с анализатором `english` для строки `The running dogs`. Какие термы получатся?
3. Что делать, если `price` нужно превратить из `double` в `keyword`?

<details>
<summary>Ответы</summary>

1. `term` с `mugs` — 0 документов (в индексе терм `mug`), `term` с `mug` — 1, `match` с `mugs` — 1: `match` разбирает запрос тем же анализатором (проверено запуском).
2. `run, dog`: стоп-слово `the` отброшено, окончания отсечены (проверено запуском).
3. Тип существующего поля менять нельзя: создайте новый индекс с нужным отображением и перенесите данные (reindex).

</details>

## Частые ошибки новичков

- Полагаться на динамическое отображение: числа в кавычках станут текстом.
- `term` по полю `text`.
- Хранить идентификаторы как `text`.
- Не проверять анализатор через `_analyze`.

## Итоги

- Обратный индекс хранит «терм → документы»; найдётся то, что в индексе и в запросе дало одинаковые термы.
- Анализатор определяет термы; результат проверяют через `_analyze`.
- Динамическое отображение угадывает типы: число в кавычках станет `text`, строка — `text` с подполем `keyword`.
- `term` ищет точный терм без анализа, `match` анализирует запрос; точное значение хранят в `keyword`, сортируют и агрегируют по `keyword`.
- Тип существующего поля менять нельзя: нужен новый индекс и reindex.

**Дальше:** с готовым отображением можно строить запросы с условиями, диапазонами и ранжированием. Они — в [модуле 03](../03-search-queries/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Основы](../01-opensearch-basics/basics.ru.md) · [03 · Запросы](../03-search-queries/basics.ru.md)

## Источники

- [Mappings and field types](https://opensearch.org/docs/latest/field-types/)
- [Text analysis](https://opensearch.org/docs/latest/analyzers/)
- [Analyze API](https://opensearch.org/docs/latest/api-reference/analyze-apis/)
