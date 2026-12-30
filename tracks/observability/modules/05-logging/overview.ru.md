---
title: "Логи"
lang: ru
track: observability
kind: module
doc: overview
slug: 05-logging
part: 1
levels: [1, 2, 3, 4]
tags: [observability, logging, loki, logql, structured-logs, labels, log-aggregation]
versions: "Loki 3.7"
status: draft
updated: 2026-12-30
---

# Логи

🌐 **Русский** · [English](overview.en.md)

> Модуль: как собирать и искать логи: структурированные записи, Loki, метки и язык LogQL.

## Коротко

Лог — запись о событии. В распределённой системе логи нужно **собирать в одном месте** и искать по ним. Grafana Loki — система хранения логов, устроенная как «Prometheus для логов»: она индексирует только **метки** потока (`service`, `env`), а содержимое строк хранит сжатыми кусками. Это дёшево, но поиск по тексту — перебор. Запросы пишут на языке LogQL.

## Ключевые идеи

- Пишите **структурированные** логи (JSON) в stdout; доставкой занимается платформа.
- Метки в Loki — это идентификатор потока: их мало (`service`, `env`), а значения ограниченны; всё остальное остаётся в строке.
- Запрос состоит из селектора потока `{service="api"}` и конвейера фильтров и разборщиков (`|= "text"`, `| json`).
- `| json` превращает поля строки во временные метки, по которым можно фильтровать.
- Метрики из логов (`count_over_time`, `rate`, `unwrap`) — для разовых вопросов; постоянные показатели лучше держать метриками.
- В записи должен быть `trace_id`: он связывает лог с трассировкой.
- В логи не пишут секреты и персональные данные.

## Минимальный пример

```logql
{service="api"}                       # a stream selector: all 5 lines of the api service
{service="api"} |= "failed"           # lines that contain the text
  {"level": "error", "msg": "payment failed", "order_id": 2, "reason": "card_declined", "trace_id": "aaa2"}
  {"level": "error", "msg": "payment failed", "order_id": 3, "reason": "timeout", "trace_id": "aaa3"}
{service="api"} |~ "card|timeout"     # a regular expression: the same two lines
{env="dev"} != "order"                # lines without the text: the two web lines
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| Понять причину конкретной ошибки | логи |
| Алерт «ошибок стало больше» | метрика, а не логи |
| Полнотекстовый поиск с индексом по словам | OpenSearch/Elasticsearch |
| Дешёвое хранение больших объёмов | Loki |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | структурированные логи, запуск Loki, первые запросы |
| [2. Продвинутая теория](advanced.ru.md) | разборщики, метрики из логов, метки и кардинальность, доставка |
| [3. Экспертная теория](expert.ru.md) | устройство, справочник LogQL, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не созданы — `/learn observability 05-logging level 5` |
| 6. Тесты | пока не созданы — `/learn observability 05-logging level 6` |
| [Практикум](practice.ru.md) | все команды модуля подряд: от пустого терминала до очистки |

## Связанные материалы

- Раньше: [04 · Grafana](../04-grafana/overview.ru.md), [01 · Основы наблюдаемости](../01-fundamentals/overview.ru.md)
- Трек: [Observability](../../overview.ru.md)
- Окружение: [Linux](../../../linux/overview.ru.md), [Docker](../../../docker/overview.ru.md)
- Аналог: [OpenSearch](../../../opensearch/overview.ru.md)
