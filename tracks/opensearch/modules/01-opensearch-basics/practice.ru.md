---
title: "Практикум: Основы OpenSearch"
lang: ru
track: opensearch
kind: module
doc: practice
slug: 01-opensearch-basics
part: 1
tags: [opensearch, index, document, shard, replica, refresh, bulk, optimistic-concurrency]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2027-01-02
---

# Практикум: Основы OpenSearch

🌐 **Русский** · [English](practice.en.md)

Первый индекс, документ и поиск — одними HTTP-запросами. По пути видно, что происходит при обновлении и почему новый документ находится не сразу.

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

## Часть 1. Индекс и документ

```bash
os PUT /products '{"settings":{"number_of_shards":1,"number_of_replicas":0}}'
os PUT '/products/_doc/1?filter_path=result,_version' '{"name":"Blue mug","price":12.5}'
os PUT '/products/_doc/1?filter_path=result,_version' '{"name":"Blue mug","price":13}'
os GET /products/_source/1
```

```text
{"acknowledged":true,"shards_acknowledged":true,"index":"products"}
{"_version":1,"result":"created"}
{"_version":2,"result":"updated"}
{"name":"Blue mug","price":13}
```

**Проверка:** первый запрос ответил `created`, второй — `updated` и увеличил `_version`: документ заменён целиком.

## Часть 2. Частичное обновление и удаление

```bash
os POST '/products/_update/1?filter_path=result,_version' '{"doc":{"price":14}}'
os POST '/products/_update/1?filter_path=result,_version' '{"doc":{"price":14}}'
os DELETE '/products/_doc/1?filter_path=result'
os GET '/products/_doc/1?filter_path=found'
```

```text
{"_version":3,"result":"updated"}
{"_version":3,"result":"noop"}
{"result":"deleted"}
{"found":false}
```

**Проверка:** повтор того же изменения дал `noop`: ничего не записано.

## Часть 3. Поиск

```bash
bulk products <<'EOT'
{"index":{"_id":"1"}}
{"name":"Blue mug","price":12.5}
{"index":{"_id":"2"}}
{"name":"Red mug","price":9}
{"index":{"_id":"3"}}
{"name":"Blue pen","price":2}
EOT
os GET '/products/_search?q=name:mug&filter_path=hits.total.value,hits.hits._source'
os GET '/products/_search?filter_path=hits.hits._id,hits.hits._score' '{"query":{"match":{"name":"blue mug"}}}'
```

```text
      1 "errors":false
      3 "status":201
{"hits":{"total":{"value":2},"hits":[{"_source":{"name":"Blue mug","price":12.5}},{"_source":{"name":"Red mug","price":9}}]}}
{"hits":{"hits":[{"_id":"1","_score":0.21923822},{"_id":"2","_score":0.10961911},{"_id":"3","_score":0.10961911}]}}
```

**Проверка:** запрос из двух слов нашёл все три документа: достаточно одного совпавшего слова, но документ с обоими стоит первым.

## Часть 4. Почему документ не виден сразу

Поиск видит документы после обновления индекса (refresh), обычно раз в секунду. Чтение по идентификатору видит их сразу.

```bash
os PUT /products/_settings '{"index":{"refresh_interval":"-1"}}'
os PUT '/products/_doc/4?filter_path=result' '{"name":"Green mug","price":10}'
os GET '/products/_count?q=name:green&filter_path=count'
os GET '/products/_source/4'
os POST '/products/_refresh?filter_path=_shards.failed'
os GET '/products/_count?q=name:green&filter_path=count'
```

```text
{"acknowledged":true}
{"result":"created"}
{"count":0}
{"name":"Green mug","price":10}
{"_shards":{"failed":0}}
{"count":1}
```

**Проверка:** до `_refresh` поиск не нашёл ничего, хотя `GET` по номеру уже возвращал документ.

## Часть 5. Состояние узла

```bash
os GET '/_cat/indices?v&h=health,index,pri,rep,docs.count'
os GET '/_cat/nodes?v&h=name,heap.percent,node.role' | sed -E 's/^[0-9a-f]{12}/<node>/'
```

```text
health index    pri rep docs.count
green  products   1   0          4
name         heap.percent node.role
<node>           30 dimr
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
