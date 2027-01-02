---
title: "Практикум: Производительность"
lang: ru
track: opensearch
kind: module
doc: practice
slug: 10-performance
part: 3
tags: [opensearch, performance, query-profiling, caching, pagination]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2027-01-02
---

# Практикум: Производительность

🌐 **Русский** · [English](practice.en.md)

Запросы к ста тысячам событий ускоряются по шагам: фильтр вместо оценки, меньше полей, своя глубина страниц. Профиль показывает, на что ушло время.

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
os PUT /events '{"settings":{"number_of_shards":1,"number_of_replicas":0,"refresh_interval":"-1"},"mappings":{"properties":{"user":{"type":"keyword"},"status":{"type":"keyword"},"ms":{"type":"integer"},"ts":{"type":"date"},"msg":{"type":"text"}}}}'
docker exec os-practice bash -c 'awk "BEGIN{for(i=1;i<=100000;i++){print \"{\\\"index\\\":{}}\"; printf \"{\\\"user\\\":\\\"u%d\\\",\\\"status\\\":\\\"%s\\\",\\\"ms\\\":%d,\\\"ts\\\":\\\"2026-12-%02dT10:00:00Z\\\",\\\"msg\\\":\\\"request number %d handled by worker\\\"}\\n\", i%1000, (i%50?\"ok\":\"error\"), i%700, 1+i%28, i}}" > /tmp/e.ndjson; split -l 50000 /tmp/e.ndjson /tmp/part.; for f in /tmp/part.*; do curl -s -X POST "localhost:9200/events/_bulk?refresh=true&filter_path=errors" -H "Content-Type: application/x-ndjson" --data-binary @$f; done'; echo
os POST '/events/_refresh?filter_path=_shards.failed'; os GET '/events/_count?filter_path=count'
```

```text
{"acknowledged":true,"shards_acknowledged":true,"index":"events"}
{"errors":false}{"errors":false}{"errors":false}{"errors":false}
{"_shards":{"failed":0}}
{"count":100000}
```

## Часть 1. Фильтр и кэш

```bash
took() { for i in 1 2 3 4 5; do os GET '/events/_search?filter_path=took' "$1" | grep -oE '[0-9]+'; done | sort -n | sed -n 3p | sed 's/$/ ms (median of 5)/'; }
os GET '/events/_search?size=1&filter_path=hits.max_score,hits.total.value' '{"query":{"bool":{"must":[{"term":{"status":"error"}}]}}}'
os GET '/events/_search?size=1&filter_path=hits.max_score,hits.total.value' '{"query":{"bool":{"filter":[{"term":{"status":"error"}}]}}}'
```

```text
{"hits":{"total":{"value":2000},"max_score":1.0}}
{"hits":{"total":{"value":2000},"max_score":0.0}}
```

**Проверка:** документы те же, но фильтр не считает оценку (`0.0`), и его результат можно хранить в кэше.

## Часть 2. Меньше данных в ответе

```bash
size() { os GET "/events/_search?size=1000$1" "$2" | wc -c | sed "s/$/ bytes$3/"; }
size '' '{"query":{"match_all":{}}}' ' with _source'
size '' '{"query":{"match_all":{}},"_source":["user","ms"]}' ' with two fields'
size '' '{"query":{"match_all":{}},"_source":false,"docvalue_fields":["user"]}' ' without _source'
```

```text
183790 bytes with _source
96837 bytes with two fields
89055 bytes without _source
```

## Часть 3. Глубокие страницы

```bash
os GET '/events/_search?size=10&from=9995' | why
took '{"size":10,"from":9990,"sort":[{"ms":"asc"},{"_doc":"asc"}]}'
PIT=$(os POST '/events/_search/point_in_time?keep_alive=1m' | grep -oE '"pit_id":"[^"]*' | cut -d'"' -f4)
os GET '/_search?filter_path=hits.hits.sort' "{\"size\":1,\"pit\":{\"id\":\"$PIT\",\"keep_alive\":\"1m\"},\"sort\":[{\"ms\":\"asc\"},{\"_shard_doc\":\"asc\"}],\"search_after\":[699,0]}"
os DELETE '/_search/point_in_time?filter_path=pits.successful' "{\"pit_id\":[\"$PIT\"]}"
```

```text
Result window is too large, from + size must be less than or equal to: [10000] but was [10005]. See the scroll api for a more efficient way
26 ms (median of 5)
{"hits":{"hits":[{"sort":[699,698]}]}}
{"pits":[{"successful":true}]}
```

**Проверка:** дальше 10 000-го документа `from` не пускает. `search_after` с закреплённым снимком индекса читает с любого места.

## Часть 4. Профиль

```bash
profile() { os GET '/events/_search?size=0&format=yaml&filter_path=profile.shards.searches.query.type,profile.shards.searches.query.description,profile.shards.searches.query.time_in_nanos' "$1" | grep -E 'type|description|time_in' | sed -E 's/^ +(- )?//'; }
profile '{"profile":true,"query":{"match":{"msg":"request"}}}'
profile '{"profile":true,"query":{"wildcard":{"user":"*99"}}}'
```

```text
type: "ConstantScoreQuery"
description: "ConstantScore(msg:request)"
time_in_nanos: 677142
type: "ConstantScoreQuery"
description: "ConstantScore(user:*99)"
time_in_nanos: 33675862
type: "BooleanQuery"
description: "user:u199 user:u299 user:u399 user:u499 user:u599 user:u699\
time_in_nanos: 17176180
type: "BooleanQuery"
description: "user:u199 user:u299 user:u399 user:u499 user:u599 user:u699\
time_in_nanos: 1372695
type: "BooleanQuery"
description: "user:u199 user:u299 user:u399 user:u499 user:u599 user:u699\
time_in_nanos: 772826
type: "BooleanQuery"
description: "user:u199 user:u299 user:u399 user:u499 user:u599 user:u699\
time_in_nanos: 1039103
```

Имя запроса и время каждой части показывают, что исправлять. Числа зависят от машины, сравнивают их между собой.

## Часть 5. Слияние сегментов

```bash
os GET '/_cat/segments/events?h=segment,docs.count' | grep -c _
os POST '/events/_forcemerge?max_num_segments=1&filter_path=_shards.failed'
os POST '/events/_refresh?filter_path=_shards.failed'
os GET '/_cat/segments/events?h=segment,docs.count' | grep -c _
```

```text
4
{"_shards":{"failed":0}}
{"_shards":{"failed":0}}
1
```

**Проверка:** остался один сегмент. Так сливают только индексы, в которые больше не пишут.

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
