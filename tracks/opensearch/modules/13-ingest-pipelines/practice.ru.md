---
title: "Практикум: Приём данных"
lang: ru
track: opensearch
kind: module
doc: practice
slug: 13-ingest-pipelines
part: 3
tags: [opensearch, ingest-pipeline, data-prepper, etl]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2027-01-02
---

# Практикум: Приём данных

🌐 **Русский** · [English](practice.en.md)

Строки журнала разбираются на поля при записи. Конвейер сначала проверяется на примерах, затем применяется, и плохие строки не теряются.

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

## Часть 1. Проба на примерах

```bash
PIPE='{"description":"parse access lines","processors":[{"grok":{"field":"message","patterns":["%{IP:client} %{WORD:method} %{URIPATH:path} %{NUMBER:status:int} %{NUMBER:ms:int}"]}},{"lowercase":{"field":"method"}},{"remove":{"field":"message"}}]}'
os POST '/_ingest/pipeline/_simulate?filter_path=docs.doc._source,docs.error.reason' "{\"pipeline\":$PIPE,\"docs\":[{\"_source\":{\"message\":\"10.0.0.5 GET /api/items 200 12\"}},{\"_source\":{\"message\":\"garbage\"}}]}"
```

```text
{"docs":[{"doc":{"_source":{"path":"/api/items","method":"get","ms":12,"client":"10.0.0.5","status":200}}},{"error":{"reason":"Provided Grok expressions do not …
```

**Проверка:** первая строка разобрана на поля с числами, вторая дала ошибку. В индекс ничего не записано.

## Часть 2. Конвейер для индекса

```bash
os PUT /_ingest/pipeline/access "$PIPE"
os PUT /logs '{"settings":{"number_of_replicas":0,"default_pipeline":"access"}}'
os POST '/logs/_doc?refresh=true&filter_path=result' '{"message":"10.0.0.7 POST /api/orders 500 840"}'
os GET '/logs/_search?filter_path=hits.hits._source' '{"query":{"range":{"status":{"gte":500}}}}'
os POST /logs/_doc '{"message":"garbage"}' | why
```

```text
{"acknowledged":true}
{"acknowledged":true,"shards_acknowledged":true,"index":"logs"}
{"result":"created"}
{"hits":{"hits":[{"_source":{"path":"/api/orders","method":"post","ms":840,"client":"10.0.0.7","status":500}}]}}
Provided Grok expressions do not match field value: [garbage]
```

**Проверка:** `default_pipeline` применился сам, поле `status` — число. Плохая строка отклонена, и без обработки ошибки она потеряна.

## Часть 3. Плохие строки отдельно

```bash
SAFE="${PIPE%\}},\"on_failure\":[{\"set\":{\"field\":\"error\",\"value\":\"{{_ingest.on_failure_message}}\"}},{\"set\":{\"field\":\"_index\",\"value\":\"logs-failed\"}}]}"
os PUT /_ingest/pipeline/access "$SAFE"
os POST '/logs/_doc?refresh=true&filter_path=_index,result' '{"message":"garbage"}'
os GET '/logs-failed/_search?filter_path=hits.hits._source'
```

```text
{"acknowledged":true}
{"_index":"logs-failed","result":"created"}
{"hits":{"hits":[{"_source":{"message":"garbage","error":"Provided Grok expressions do not match field value: [garbage]"}}]}}
```

**Проверка:** строка сохранена в `logs-failed` вместе с причиной: её можно разобрать после исправления шаблона.

## Часть 4. Условие и вычисление

```bash
os PUT /_ingest/pipeline/orders '{"processors":[{"script":{"source":"ctx.total = ctx.price * ctx.qty"}},{"set":{"field":"big","value":true,"if":"ctx.total >= 100"}},{"set":{"field":"received","value":"{{_ingest.timestamp}}"}}]}'
os PUT '/orders/_doc/1?pipeline=orders&filter_path=result' '{"price":60,"qty":2}'
os PUT '/orders/_doc/2?pipeline=orders&refresh=true&filter_path=result' '{"price":5,"qty":2}'
os GET '/orders/_search?filter_path=hits.hits._source' | sed -E 's/"received":"[^"]*"/"received":"<time>"/g'
```

```text
{"acknowledged":true}
{"result":"created"}
{"result":"created"}
{"hits":{"hits":[{"_source":{"big":true,"total":120,"price":60,"qty":2,"received":"<time>"}},{"_source":{"total":10,"price":5,"qty":2,"received":"<time>"}}]}}
```

## Часть 5. Повторная обработка

Старые документы проходят через новый конвейер при переносе.

```bash
os POST '/raw/_doc?refresh=true&filter_path=result' '{"message":"10.0.0.9 GET /old 404 3"}'
os POST '/_reindex?refresh=true&filter_path=created' '{"source":{"index":"raw"},"dest":{"index":"logs2","pipeline":"access"}}'
os GET '/logs2/_search?filter_path=hits.hits._source'
os GET '/_nodes/stats/ingest?filter_path=nodes.*.ingest.pipelines.access.count,nodes.*.ingest.pipelines.access.failed' | grep -oE '"(count|failed)":[0-9]+'
```

```text
{"result":"created"}
{"created":1}
{"hits":{"hits":[{"_source":{"path":"/old","method":"get","ms":3,"client":"10.0.0.9","status":404}}]}}
"count":4
"failed":1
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
