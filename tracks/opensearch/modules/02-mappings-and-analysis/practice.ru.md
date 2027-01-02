---
title: "Практикум: Отображения и анализ текста"
lang: ru
track: opensearch
kind: module
doc: practice
slug: 02-mappings-and-analysis
part: 1
tags: [mapping, analyzer, inverted-index, text-keyword, nested, dynamic-mapping]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2027-01-02
---

# Практикум: Отображения и анализ текста

🌐 **Русский** · [English](practice.en.md)

Текст превращается в слова, по которым ищут. Здесь видно, какие слова получились, чем `text` отличается от `keyword` и как исправить неверный тип поля.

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

## Часть 1. Анализаторы

```bash
terms() { os GET '/_analyze?filter_path=tokens.token' "{\"analyzer\":\"$1\",\"text\":\"$2\"}" | grep -oE '"token":"[^"]*"' | cut -d'"' -f4 | tr '\n' ' '; echo; }
terms standard 'The QUICK brown-foxes, 2 jumped!'
terms english  'The QUICK brown-foxes, 2 jumped!'
terms whitespace 'The QUICK brown-foxes, 2 jumped!'
terms keyword  'The QUICK brown-foxes, 2 jumped!'
```

```text
the quick brown foxes 2 jumped
quick brown fox 2 jump
The QUICK brown-foxes, 2 jumped!
The QUICK brown-foxes, 2 jumped!
```

**Проверка:** `english` убрал `The` и сократил слова до основы, `keyword` оставил строку целиком.

## Часть 2. Типы по догадке

```bash
os PUT '/d/_doc/1?refresh=true&filter_path=result' '{"title":"Hello World","n":5,"price":"42","day":"2026-01-15","list":[1,2]}'
os GET '/d/_mapping' | grep -oE '"[a-z]+":\{"type":"[a-z]+"' | sed 's/{"type":/ /'
```

```text
{"result":"created"}
"day": "date"
"list": "long"
"n": "long"
"price": "text"
"keyword": "keyword"
"title": "text"
"keyword": "keyword"
```

**Проверка:** число в кавычках стало `text`: диапазон по такой «цене» сравнивает строки.

## Часть 3. text и keyword

```bash
count() { os GET '/d/_count?filter_path=count' "{\"query\":$1}"; }
count '{"term":{"title":"Hello World"}}'                     # 0: the index holds hello and world
count '{"term":{"title.keyword":"Hello World"}}'             # 1: the exact string
count '{"match":{"title":"WORLD"}}'                          # 1: the query is analyzed too
```

```text
{"count":0}
{"count":1}
{"count":1}
```

## Часть 4. Явное отображение

```bash
os PUT /goods '{"settings":{"number_of_replicas":0},"mappings":{"dynamic":"strict","properties":{"name":{"type":"text","analyzer":"english","fields":{"raw":{"type":"keyword"}}},"price":{"type":"double"},"created":{"type":"date"}}}}'
os PUT '/goods/_doc/1?refresh=true&filter_path=result' '{"name":"Blue Mugs","price":12.5,"created":"2026-01-15"}'
os PUT /goods/_doc/2 '{"name":"Pen","colour":"red"}' | why
os PUT /goods/_doc/3 '{"name":"Pen","price":"cheap"}' | why
os GET '/goods/_search?filter_path=hits.hits._source.name' '{"query":{"match":{"name":"mug"}}}'
```

```text
{"acknowledged":true,"shards_acknowledged":true,"index":"goods"}
{"result":"created"}
mapping set to strict, dynamic introduction of [colour] within [_doc] is not allowed
failed to parse field [price] of type [double] in document with id '3'. Preview of field's value: 'cheap'
{"hits":{"hits":[{"_source":{"name":"Blue Mugs"}}]}}
```

**Проверка:** `strict` отклонил незнакомое поле, неверная цена тоже не прошла; запрос `mug` нашёл `Mugs` благодаря анализатору `english`.

## Часть 5. Смена типа поля

Тип существующего поля изменить нельзя. Создают новый индекс и переносят документы.

```bash
os PUT /d/_mapping '{"properties":{"price":{"type":"double"}}}' | why
os PUT /d2 '{"mappings":{"properties":{"price":{"type":"double"}}}}'
os POST '/_reindex?refresh=true&filter_path=created,failures' '{"source":{"index":"d"},"dest":{"index":"d2"}}'
os GET '/d2/_count?filter_path=count' '{"query":{"range":{"price":{"gt":5}}}}'
```

```text
mapper [price] cannot be changed from type [text] to [double]
{"acknowledged":true,"shards_acknowledged":true,"index":"d2"}
{"created":1,"failures":[]}
{"count":1}
```

**Проверка:** в `d2` поиск по диапазону цены работает: строка `"42"` превратилась в число.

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
