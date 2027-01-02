---
title: "Практикум: Релевантность"
lang: ru
track: opensearch
kind: module
doc: practice
slug: 06-relevance-tuning
part: 2
tags: [relevance, bm25, boosting, function-score, synonyms]
versions: "OpenSearch 3.10.1"
status: draft
updated: 2027-01-02
---

# Практикум: Релевантность

🌐 **Русский** · [English](practice.en.md)

Порядок результатов меняется по шагам: веса полей, синонимы, свежесть и популярность. Каждый раз сравнивается список до и после, а в конце качество измеряется числом.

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
os PUT /art '{"settings":{"number_of_shards":1,"number_of_replicas":0,"analysis":{"filter":{"syn":{"type":"synonym_graph","synonyms":["laptop, notebook computer"]}},"analyzer":{"with_syn":{"type":"custom","tokenizer":"standard","filter":["lowercase","syn"]}}}},"mappings":{"properties":{"title":{"type":"text"},"body":{"type":"text"},"views":{"type":"integer"},"published":{"type":"date"}}}}'
bulk art <<'EOT'
{"index":{"_id":"1"}}
{"title":"Search engines","body":"search search search","views":10,"published":"2026-11-01"}
{"index":{"_id":"2"}}
{"title":"Search","body":"a long article about many things where search appears just once among lots of other words here","views":900,"published":"2026-11-20"}
{"index":{"_id":"3"}}
{"title":"Cooking","body":"search for the best recipe","views":5000,"published":"2025-01-01"}
{"index":{"_id":"4"}}
{"title":"Laptop review","body":"the laptop is fine","views":50,"published":"2026-11-20"}
{"index":{"_id":"5"}}
{"title":"Notebook computer deals","body":"cheap notebook computer","views":70,"published":"2026-10-01"}
EOT
rank() { docker exec -i os-practice curl -s "localhost:9200/art/_search?format=yaml&filter_path=hits.hits._score,hits.hits._source.title" -H 'Content-Type: application/json' -d "$1" | tr -d '\n' | sed 's/- _score:/\n_score:/g; s/_source: *//g; s/hits: *//g; s/---//' | tail -n +2 | tr -s ' "' ' '; echo; }
```

```text
{"acknowledged":true,"shards_acknowledged":true,"index":"art"}
      1 "errors":false
      5 "status":201
```

## Часть 1. Из чего состоит оценка

```bash
rank '{"query":{"match":{"body":"search"}}}'
os GET '/art/_explain/2?format=yaml&filter_path=explanation.details.details.value,explanation.details.details.description' '{"query":{"match":{"body":"search"}}}' | grep -E 'description|value' | tr -d '\n' | sed 's/- value/\nvalue/g' | grep -E 'idf|tf,' | tr -s ' '
```

```text
_score: 0.43445563 title: Search engines
_score: 0.2690778 title: Cooking
_score: 0.14604476 title: Search
value: 0.5389965 description: "idf, computed as log(1 + (N - n + 0.5) / (n + 0.5)) from:"
value: 0.2709568 description: "tf, computed as freq / (freq + k1 * (1 - b + b * dl / avgdl))\
```

**Проверка:** частое слово в коротком тексте весит больше, чем одно слово в длинном.

## Часть 2. Вес поля

```bash
rank '{"query":{"multi_match":{"query":"search","fields":["title","body"]}}}'
rank '{"query":{"multi_match":{"query":"search","fields":["title^5","body"]}}}'
```

```text
_score: 0.48637152 title: Search
_score: 0.43445563 title: Search engines
_score: 0.2690778 title: Cooking
_score: 2.4318576 title: Search
_score: 1.9031928 title: Search engines
_score: 0.2690778 title: Cooking
```

**Проверка:** порядок прежний, но отрыв статей со словом в заголовке от `Cooking`, где слово есть только в тексте, вырос с 1,8 до 9 раз.

## Часть 3. Синонимы

```bash
rank '{"query":{"match":{"title":"laptop"}}}'
rank '{"query":{"match":{"title":{"query":"laptop","analyzer":"with_syn"}}}}'
```

```text
_score: 0.60273665 title: Laptop review
_score: 0.9902103 title: Notebook computer deals
_score: 0.60273665 title: Laptop review
```

**Проверка:** запрос `laptop` нашёл и `Notebook computer`. Синонимы применяются к запросу, поэтому переиндексация не нужна.

## Часть 4. Популярность и свежесть

```bash
rank '{"query":{"function_score":{"query":{"match":{"body":"search"}},"field_value_factor":{"field":"views","modifier":"log1p"}}}}'
rank '{"query":{"function_score":{"query":{"match":{"body":"search"}},"functions":[{"gauss":{"published":{"origin":"2026-11-25","scale":"30d","decay":0.5}}}]}}}'
```

```text
_score: 0.9953341 title: Cooking
_score: 0.45243892 title: Search engines
_score: 0.43152207 title: Search
_score: 0.2787958 title: Search engines
_score: 0.1432597 title: Search
_score: 0.0 title: Cooking
```

**Проверка:** по просмотрам вперёд вышла статья о кулинарии, по свежести она ушла вниз почти с нулевой оценкой. Один множитель легко перевешивает смысл запроса, поэтому его действие ограничивают.

## Часть 5. Измерить качество

Для запроса заранее отмечены полезные документы: 1 и 2. `_rank_eval` считает, какая доля первых двух ответов полезна.

```bash
quality() { os GET '/art/_rank_eval?filter_path=metric_score' '{"requests":[{"id":"q1","request":{"query":'"$1"'},"ratings":[{"_index":"art","_id":"1","rating":1},{"_index":"art","_id":"2","rating":1}]}],"metric":{"precision":{"k":2,"relevant_rating_threshold":1}}}'; }
quality '{"match":{"body":"search"}}'
quality '{"multi_match":{"query":"search","fields":["title^5","body"]}}'
```

```text
{"metric_score":0.5}
{"metric_score":1.0}
```

**Проверка:** вес заголовка поднял точность до 1: изменение подтверждено числом, а не впечатлением.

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
