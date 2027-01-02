---
title: "Практикум: Жизненный цикл индексов"
lang: ru
track: opensearch
kind: module
doc: practice
slug: 08-index-lifecycle
part: 2
tags: [index-lifecycle, data-stream, ism, retention, rollover]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2027-01-02
---

# Практикум: Жизненный цикл индексов

🌐 **Русский** · [English](practice.en.md)

Журнал пишется в data stream, который сам переходит на новый индекс. Затем то же делается по условию и по политике, а старые индексы удаляются.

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

## Часть 1. Шаблон и поток

```bash
os PUT /_index_template/logs '{"index_patterns":["logs-*"],"data_stream":{},"priority":100,"template":{"settings":{"number_of_shards":1,"number_of_replicas":0},"mappings":{"properties":{"level":{"type":"keyword"}}}}}'
os POST '/logs-app/_doc?refresh=true&filter_path=_index,result' '{"@timestamp":"2026-12-01T10:00:00Z","level":"info","msg":"start"}'
os GET '/_data_stream/logs-app?filter_path=data_streams.generation,data_streams.indices.index_name'
```

```text
{"acknowledged":true}
{"_index":".ds-logs-app-000001","result":"created"}
{"data_streams":[{"indices":[{"index_name":".ds-logs-app-000001"}],"generation":1}]}
```

**Проверка:** индекс никто не создавал: шаблон сработал по имени `logs-app`.

## Часть 2. Новый индекс

```bash
os POST '/logs-app/_rollover?filter_path=old_index,new_index'
os POST '/logs-app/_doc?refresh=true&filter_path=_index' '{"@timestamp":"2026-12-02T10:00:00Z","level":"error","msg":"failed"}'
os GET '/logs-app/_count?filter_path=count'
os POST '/logs-app/_rollover?filter_path=rolled_over,conditions' '{"conditions":{"max_docs":1000}}'
```

```text
{"old_index":".ds-logs-app-000001","new_index":".ds-logs-app-000002"}
{"_index":".ds-logs-app-000002"}
{"count":2}
{"rolled_over":false,"conditions":{"[max_docs: 1000]":false}}
```

**Проверка:** запись идёт в последний индекс, чтение — во все. Условие `max_docs` не выполнено, поэтому переход не произошёл.

## Часть 3. Чего поток не разрешает

```bash
os POST /logs-app/_doc '{"msg":"no time"}' | why
os PUT /logs-app/_doc/1 '{"@timestamp":"2026-12-02T10:00:00Z"}' | why
os DELETE /.ds-logs-app-000002 | why
```

```text
failed to parse
only write ops with an op_type of create are allowed in data streams
index [.ds-logs-app-000002] is the write index for data stream [logs-app] and cannot be deleted
```

**Проверка:** без `@timestamp` и с готовым номером записать нельзя, текущий индекс удалить нельзя.

## Часть 4. Удаление старого

```bash
os DELETE /.ds-logs-app-000001
os GET '/logs-app/_search?filter_path=hits.hits._source.msg'
os GET '/_cat/indices/logs-app*?h=index,docs.count&expand_wildcards=all'
```

```text
{"acknowledged":true}
{"hits":{"hits":[{"_source":{"msg":"failed"}}]}}
.ds-logs-app-000002 1
```

**Проверка:** старый день удалён целым индексом — быстро и без пометок удаления внутри файлов.

## Часть 5. Политика

Политика ISM делает то же сама. Проверка по умолчанию идёт раз в несколько минут, поэтому для опыта интервал уменьшен до минуты.

```bash
os PUT '/_cluster/settings?filter_path=acknowledged' '{"persistent":{"plugins.index_state_management.job_interval":1,"plugins.index_state_management.jitter":0}}'
os PUT '/_plugins/_ism/policies/logs-policy?filter_path=_id' '{"policy":{"description":"roll over, then delete","default_state":"hot","states":[{"name":"hot","actions":[{"rollover":{"min_doc_count":1}}],"transitions":[{"state_name":"delete","conditions":{"min_index_age":"30d"}}]},{"name":"delete","actions":[{"delete":{}}],"transitions":[]}],"ism_template":[{"index_patterns":["logs-*"],"priority":100}]}}'
os POST '/logs-web/_doc?refresh=true&filter_path=_index' '{"@timestamp":"2026-12-03T10:00:00Z","level":"info","msg":"web"}'
for i in $(seq 1 50); do os GET '/_data_stream/logs-web?filter_path=data_streams.generation' | grep -q 2 && break; sleep 5; done
os GET '/_data_stream/logs-web?filter_path=data_streams.generation,data_streams.indices.index_name'
os GET '/_plugins/_ism/explain/.ds-logs-web-000001?filter_path=*.policy_id,*.rolled_over,*.state.name'
```

```text
{"acknowledged":true}
{"_id":"logs-policy"}
{"_index":".ds-logs-web-000001"}
{"data_streams":[{"indices":[{"index_name":".ds-logs-web-000001"},{"index_name":".ds-logs-web-000002"}],"generation":2}]}
{".ds-logs-web-000001":{"policy_id":"logs-policy","rolled_over":true,"state":{"name":"hot"}}}
```

**Проверка:** через две-три минуты поколение стало 2: переход выполнила политика, а не команда.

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
