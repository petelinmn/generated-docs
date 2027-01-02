---
title: "Практикум: Индексация в большом объёме"
lang: ru
track: opensearch
kind: module
doc: practice
slug: 05-indexing-at-scale
part: 2
tags: [bulk, index-template, alias, reindex, rollover]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2027-01-02
---

# Практикум: Индексация в большом объёме

🌐 **Русский** · [English](practice.en.md)

Документы загружаются по одному и пакетами, ошибки внутри пакета разбираются, затем структура индекса меняется без остановки поиска.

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

## Часть 1. По одному и пакетом

```bash
docker exec os-practice bash -c 'time (for i in $(seq 1 200); do echo "url=localhost:9200/one/_doc/$i"; echo "request=PUT"; echo "header=\"Content-Type: application/json\""; echo "data=\"{\\\"n\\\":$i}\""; echo next; done | sed "\$d" | curl -s -o /dev/null -K - )' 2>&1 | grep real | sed 's/^/200 single requests: /'
docker exec os-practice bash -c 'for i in $(seq 1 10000); do echo "{\"index\":{\"_id\":\"$i\"}}"; echo "{\"n\":$i,\"msg\":\"event $i\"}"; done > /tmp/b.ndjson; time curl -s -o /dev/null -X POST localhost:9200/events/_bulk -H "Content-Type: application/x-ndjson" --data-binary @/tmp/b.ndjson' 2>&1 | grep real | sed 's/^/10000 in one bulk: /'
os POST '/events/_refresh?filter_path=_shards.failed'; os GET '/events/_count?filter_path=count'
```

```text
200 single requests: real	0m5.110s
10000 in one bulk: real	0m2.147s
{"_shards":{"failed":0}}
{"count":10000}
```

**Проверка:** пакет в пятьдесят раз больше загрузился не дольше: запросов и записей журнала меньше.

## Часть 2. Ошибки внутри пакета

```bash
os PUT /strict '{"mappings":{"properties":{"n":{"type":"integer"}}}}'
printf '{"index":{"_id":"1"}}\n{"n":1}\n{"index":{"_id":"2"}}\n{"n":"many"}\n{"index":{"_id":"3"}}\n{"n":3}\n' | bulk strict
os GET '/strict/_count?filter_path=count'
```

```text
{"acknowledged":true,"shards_acknowledged":true,"index":"strict"}
      1 "errors":true
      2 "status":201
      1 "status":400
{"count":2}
```

**Проверка:** ответ HTTP успешен, но `errors` равно `true`, и у одного документа статус 400. Программа обязана проверять ответ по каждому документу.

## Часть 3. Псевдоним

Приложение обращается к псевдониму `items`, а не к индексу.

```bash
os PUT /items-v1 '{"settings":{"number_of_replicas":0},"aliases":{"items":{}}}'
printf '{"index":{"_id":"1"}}\n{"price":"10"}\n{"index":{"_id":"2"}}\n{"price":"9"}\n' | bulk items
os GET '/items/_search?filter_path=hits.hits._source' '{"sort":[{"price.keyword":"asc"}]}'
```

```text
{"acknowledged":true,"shards_acknowledged":true,"index":"items-v1"}
      1 "errors":false
      2 "status":201
{"hits":{"hits":[{"_source":{"price":"10"}},{"_source":{"price":"9"}}]}}
```

**Проверка:** цена сохранена строкой, поэтому `"10"` стоит раньше `"9"`.

## Часть 4. Перенос без простоя

```bash
os PUT /items-v2 '{"settings":{"number_of_replicas":0},"mappings":{"properties":{"price":{"type":"integer"}}}}'
os POST '/_reindex?refresh=true&filter_path=created,failures' '{"source":{"index":"items-v1"},"dest":{"index":"items-v2"}}'
os POST /_aliases '{"actions":[{"remove":{"index":"items-v1","alias":"items"}},{"add":{"index":"items-v2","alias":"items"}}]}'
os GET '/_cat/aliases/items?h=alias,index'
os GET '/items/_search?filter_path=hits.hits._source' '{"sort":[{"price":"asc"}]}'
```

```text
{"acknowledged":true,"shards_acknowledged":true,"index":"items-v2"}
{"created":2,"failures":[]}
{"acknowledged":true}
items items-v2
{"hits":{"hits":[{"_source":{"price":"9"}},{"_source":{"price":"10"}}]}}
```

**Проверка:** переключение псевдонима — одна операция, поэтому нет момента, когда `items` никуда не указывает.

## Часть 5. Загрузка быстрее

На время большой загрузки отключают обновление поиска, затем возвращают.

```bash
os PUT /load '{"settings":{"number_of_replicas":0,"refresh_interval":"-1"}}'
docker exec os-practice bash -c 'curl -s -X POST "localhost:9200/load/_bulk?filter_path=errors" -H "Content-Type: application/x-ndjson" --data-binary @/tmp/b.ndjson'; echo
os GET '/load/_count?filter_path=count'
os PUT /load/_settings '{"index":{"refresh_interval":"1s"}}'
os POST '/load/_refresh?filter_path=_shards.failed'; os GET '/load/_count?filter_path=count'
```

```text
{"acknowledged":true,"shards_acknowledged":true,"index":"load"}
{"errors":false}
{"count":0}
{"acknowledged":true}
{"_shards":{"failed":0}}
{"count":10000}
```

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
