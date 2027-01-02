---
title: "Практикум: Поисковые запросы"
lang: ru
track: opensearch
kind: module
doc: practice
slug: 03-search-queries
part: 1
tags: [query-dsl, full-text-search, bool-query, relevance, bm25, pagination]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2027-01-02
---

# Практикум: Поисковые запросы

🌐 **Русский** · [English](practice.en.md)

Запросы к каталогу магазина: слова, фильтры, их сочетание, опечатки, сортировка и страницы.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен Docker и около 1,5 ГБ свободной памяти. Узел работает в отдельном контейнере `os-practice` без открытых портов, защита отключена: такой узел годится только для учёбы.

```bash
docker run -d --name os-practice -e discovery.type=single-node -e DISABLE_SECURITY_PLUGIN=true -e DISABLE_INSTALL_DEMO_CONFIG=true -e "OPENSEARCH_JAVA_OPTS=-Xms512m -Xmx512m" opensearchproject/opensearch:3.10.1 >/dev/null
os() { docker exec -i os-practice curl -s -X "$1" "localhost:9200$2" -H 'Content-Type: application/json' ${3:+-d "$3"}; echo; }
bulk() { docker exec -i os-practice curl -s -X POST "localhost:9200/$1/_bulk?refresh=true&filter_path=errors,items.*.status" -H 'Content-Type: application/x-ndjson' --data-binary @- | grep -oE '"errors":[a-z]+|"status":[0-9]+' | sort | uniq -c; }
why() { grep -oE '"reason":"[^"]*' | head -1 | cut -d'"' -f4 | cut -c1-140; }
until os GET '/_cluster/health?filter_path=status' | grep -qE 'green|yellow'; do sleep 2; done
os GET '/?filter_path=version.number'
```

```text
{
  "version" : {
    "number" : "3.10.1"
  }
}
```

Функция `os` отправляет запрос: метод, путь и тело. Функция `bulk` загружает пакет документов и печатает, сколько их принято, а `why` оставляет от ответа с ошибкой только причину. Параметр `filter_path` оставляет в ответе только названные поля.

```bash
os PUT /shop '{"settings":{"number_of_shards":1,"number_of_replicas":0},"mappings":{"properties":{"name":{"type":"text","analyzer":"english","fields":{"raw":{"type":"keyword"}}},"description":{"type":"text","analyzer":"english"},"category":{"type":"keyword"},"price":{"type":"double"},"stock":{"type":"integer"}}}}'
bulk shop <<'EOT'
{"index":{"_id":"1"}}
{"name":"Wireless Mouse","description":"Ergonomic mouse with silent buttons","category":"electronics","price":25,"stock":10}
{"index":{"_id":"2"}}
{"name":"Wired Keyboard","description":"Mechanical keyboard","category":"electronics","price":70,"stock":0}
{"index":{"_id":"3"}}
{"name":"Wireless Keyboard","description":"Compact and quiet, works with a mouse","category":"electronics","price":55,"stock":3}
{"index":{"_id":"4"}}
{"name":"Coffee Mug","description":"Ceramic mug for coffee and tea","category":"kitchen","price":9.5,"stock":100}
{"index":{"_id":"5"}}
{"name":"Mouse Pad","description":"Soft pad","category":"accessories","price":7,"stock":50}
EOT
find() { docker exec -i os-practice curl -s "localhost:9200/shop/_search?format=yaml&filter_path=hits.hits._score,hits.hits._source.name,hits.hits._source.price" -H 'Content-Type: application/json' -d "$1" | tr -d '\n' | sed 's/- _score:/\n_score:/g; s/_source: *//g; s/hits: *//g; s/---//' | tail -n +2 | tr -s ' "' ' '; echo; }
```

```text
{"acknowledged":true,"shards_acknowledged":true,"index":"shop"}
      1 "errors":false
      5 "status":201
```

Функция `find` печатает по строке на документ: оценку, название и цену.

## Часть 1. Слова

```bash
find '{"query":{"match":{"name":"wireless mouse"}}}'
find '{"query":{"match":{"name":{"query":"wireless mouse","operator":"and"}}}}'
find '{"query":{"multi_match":{"query":"mouse","fields":["name^3","description"]}}}'
```

```text
_score: 0.7958806 name: Wireless Mouse price: 25
_score: 0.3979403 name: Wireless Keyboard price: 55
_score: 0.3979403 name: Mouse Pad price: 7
_score: 0.7958806 name: Wireless Mouse price: 25
_score: 1.193821 name: Wireless Mouse price: 25
_score: 1.193821 name: Mouse Pad price: 7
_score: 0.361018 name: Wireless Keyboard price: 55
```

**Проверка:** по умолчанию подходит любой документ с одним из слов, с `and` нужны оба. Вес `^3` поднял совпадения в названии над совпадением в описании.

## Часть 2. Фильтры

```bash
find '{"query":{"bool":{"filter":[{"term":{"category":"electronics"}},{"range":{"price":{"lte":60}}}]}}}'
find '{"query":{"bool":{"must":{"match":{"name":"keyboard"}},"filter":{"range":{"stock":{"gt":0}}},"must_not":{"term":{"category":"kitchen"}}}}}'
```

```text
_score: 0.0 name: Wireless Mouse price: 25
_score: 0.0 name: Wireless Keyboard price: 55
_score: 0.3979403 name: Wireless Keyboard price: 55
```

**Проверка:** одни фильтры дают оценку 0: они отвечают «да или нет». Во втором запросе слова дали оценку, а фильтр убрал товар без остатка.

## Часть 3. Опечатки и начало слова

```bash
find '{"query":{"match":{"name":{"query":"keybord","fuzziness":"AUTO"}}}}'
find '{"query":{"match_phrase_prefix":{"name":"wireless k"}}}'
```

```text
_score: 0.3410917 name: Wired Keyboard price: 70
_score: 0.3410917 name: Wireless Keyboard price: 55
_score: 0.7958806 name: Wireless Keyboard price: 55
```

## Часть 4. Сортировка и страницы

```bash
find '{"query":{"match_all":{}},"sort":[{"price":"desc"}],"size":2}'
find '{"query":{"match_all":{}},"sort":[{"price":"desc"}],"size":2,"from":2}'
os GET '/shop/_search?filter_path=hits.hits.sort' '{"query":{"match_all":{}},"sort":[{"price":"desc"},{"name.raw":"asc"}],"size":2}'
find '{"query":{"match_all":{}},"sort":[{"price":"desc"},{"name.raw":"asc"}],"size":2,"search_after":[55,"Wireless Keyboard"]}'
```

```text
_score: null name: Wired Keyboard price: 70
_score: null name: Wireless Keyboard price: 55
_score: null name: Wireless Mouse price: 25
_score: null name: Coffee Mug price: 9.5
{"hits":{"hits":[{"sort":[70.0,"Wired Keyboard"]},{"sort":[55.0,"Wireless Keyboard"]}]}}
_score: null name: Wireless Mouse price: 25
_score: null name: Coffee Mug price: 9.5
```

**Проверка:** `from` и `search_after` дали одну и ту же вторую страницу. `search_after` берёт значения `sort` последнего документа и не дорожает с номером страницы.

## Часть 5. Почему документ не найден

```bash
os GET '/shop/_explain/5?filter_path=matched,explanation.description' '{"query":{"match":{"name":"wireless"}}}'
os GET '/shop/_validate/query?explain=true&filter_path=explanations.explanation' '{"query":{"match":{"name":"Wireless Mice"}}}'
```

```text
{"matched":false,"explanation":{"description":"no matching term"}}
{"explanations":[{"explanation":"name:wireless name:mice"}]}
```

**Проверка:** `_validate` показал слова запроса после анализа: множественное `Mice` осталось `mice` и не совпадёт с `mous`.

## Убрать за собой

```bash
docker rm -f -v os-practice
```

```text
os-practice
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
