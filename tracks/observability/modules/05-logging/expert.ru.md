---
title: "Логи: экспертная теория"
lang: ru
track: observability
kind: module
doc: expert
slug: 05-logging
part: 1
tags: [observability, logging, loki, logql, structured-logs, labels, log-aggregation]
versions: "Loki 3.7"
status: draft
updated: 2026-12-15
---

# Логи: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Loki состоит из компонентов, которые в одном процессе (режим single binary) работают вместе: распределитель (distributor) принимает записи и раскладывает их по потокам; приёмник (ingester) собирает записи потока в куски (chunks) в памяти и сбрасывает их в хранилище (локальные файлы или объектное хранилище); индекс (TSDB) связывает набор меток с кусками. Запрос сначала по индексу находит куски потоков, подходящих под селектор, затем читает куски и применяет конвейер фильтров. Поэтому быстрые запросы начинаются с узкого селектора по меткам, а `|= "text"` — это перебор содержимого выбранных кусков.

Для масштаба компоненты запускают раздельно (распределитель, приёмник, querier, query-frontend) и хранят куски в S3-совместимом хранилище.

## Справочник

### Элементы LogQL

| Элемент | Пример | Значение |
|---|---|---|
| Селектор потока | `{service="api", env=~"dev\|stage"}` | выбор потоков (`=`, `!=`, `=~`, `!~`) |
| Фильтр строки | `\|= "text"`, `!= "text"`, `\|~ "re"`, `!~ "re"` | по содержимому |
| Разборщики | `\| json`, `\| logfmt`, `\| pattern`, `\| regexp` | извлечь поля |
| Фильтр по полю | `\| level="error"`, `\| duration_ms > 50` | по извлечённым полям |
| Форматирование | `\| line_format "..."`, `\| label_format` | изменить строку и метки |
| Метрики | `count_over_time`, `rate`, `bytes_over_time`, `sum by` | числа из логов |
| Числа из поля | `\| unwrap f`, `avg_over_time`, `quantile_over_time` | агрегаты по значению поля |

### HTTP API

| Метод и путь | Назначение |
|---|---|
| `POST /loki/api/v1/push` | принять записи (204) |
| `GET /loki/api/v1/query` | мгновенный запрос |
| `GET /loki/api/v1/query_range` | запрос по диапазону |
| `GET /loki/api/v1/labels`, `.../label/<имя>/values` | метки и их значения |
| `GET /loki/api/v1/series` | потоки по селектору |
| `GET /ready` | готовность |

## Подвохи

### Метки, которые вы не создавали

```console
$ curl -s localhost:3100/ready
ready
$ curl -s localhost:3100/loki/api/v1/labels
{"status":"success","data":["env","service","service_name"]}
$ curl -s localhost:3100/loki/api/v1/label/service/values
{"status":"success","data":["api","web"]}
$ curl -s -G localhost:3100/loki/api/v1/series --data-urlencode 'match[]={env="dev"}'
{'env': 'dev', 'service': 'web', 'service_name': 'web'}
{'service': 'api', 'service_name': 'api', 'env': 'dev'}
```

Loki добавил `service_name`, а в результатах запросов встречается `detected_level`. Это метки (или структурированные метаданные), построенные автоматически: учитывайте их в запросах и при подсчёте потоков.

### Пустой результат — не ошибка

```console
$ {service=~".*"}
parse error : queries require at least one regexp or equality matcher that does not have an empty-compatible value. For instance, app=~".*" does not meet this requirement, but app=~".+" will
$ |= "failed"
parse error at line 0, col 1: syntax error: unexpected |=
$ {service="api"} | json | level=error
parse error at line 1, col 32: syntax error: unexpected IDENTIFIER
$ {service="nonexistent"}          # an unknown stream is not an error
{"status":"success","data":{"resultType":"streams","result":[], ...
```

Запрос неизвестного потока возвращает пустой список без ошибки. Опечатка в метке выглядит как «логов нет».

### `unwrap` и поля как метки

```logql
sum by (service) (count_over_time({env="dev"}[10m]))
  {service="api"} 5     {service="web"} 2
sum by (level) (count_over_time({service="api"} | json [10m]))
  {level="error"} 2     {level="info"} 3
rate({service="api"} |= "failed" [5m])
  0.00667                # 2 lines per 300 seconds
avg_over_time({service="api"} | json | unwrap duration_ms [10m])
  # one value per stream after parsing: 40, 95, 60 (the fields are labels, so each line is its own series)
```

После `| json` каждое уникальное сочетание значений полей даёт отдельный ряд в метрическом запросе: `avg_over_time` вернул по значению на каждую запись, а не одно среднее. Чтобы получить одно число, агрегируйте: `avg(avg_over_time(... [10m]))` или оставляйте только нужные метки (`by (service)`).

### Окно и «пустые» метрики

`count_over_time` и `rate` считают записи за окно. Если логов в окне нет, ряда нет вообще, а не нуль; деление на такой ряд даёт пустоту.

### Время записи

Метка времени задаётся отправителем. Записи со слишком старым временем могут быть отклонены (ограничения на «старые» записи и порядок), а записи из будущего искажают окна.

## Компромиссы и альтернативы

| Решение | Плюс | Минус |
|---|---|---|
| Loki | дёшево, мало индекса | поиск по тексту — перебор |
| OpenSearch / Elasticsearch | полнотекстовый индекс, богатый поиск | дорого по диску и памяти |
| Облачные логи (CloudWatch, Azure Monitor) | ничего не эксплуатировать | цена, привязка к облаку |
| Метрики из кода вместо логов | быстро и дёшево | нет деталей события |
| Журнал systemd/файлы + grep | просто на одной машине | не масштабируется |

## Вопросы с собеседований

**1. Что индексирует Loki?**

<details><summary>Ответ</summary>

Только метки потоков; содержимое строк хранится сжатыми кусками и ищется перебором.

</details>

**2. Что такое поток?**

<details><summary>Ответ</summary>

Последовательность записей с одинаковым набором меток.

</details>

**3. Почему `order_id` не стоит делать меткой?**

<details><summary>Ответ</summary>

Каждое значение создаст отдельный поток: взрыв кардинальности и деградация индекса.

</details>

**4. Что делает `| json`?**

<details><summary>Ответ</summary>

Разбирает строку как JSON и делает поля метками запроса для фильтрации и агрегации.

</details>

**5. Чем `|=` отличается от `|~`?**

<details><summary>Ответ</summary>

`|=` — подстрока, `|~` — регулярное выражение.

</details>

**6. Когда использовать метрики из логов, а когда нет?**

<details><summary>Ответ</summary>

Для разовых вопросов — да; для постоянных графиков и алертов лучше метрики приложения: запросы к логам дороги.

</details>

**7. Подвох: запрос вернул пустой список. Это значит, что записей нет?**

<details><summary>Ответ</summary>

Не обязательно: возможна опечатка в метке, неверное окно времени или записи не дошли.

</details>

**8. Зачем `trace_id` в записях?**

<details><summary>Ответ</summary>

Чтобы найти все записи одного запроса и перейти к его трассе.

</details>

**9. Какие данные нельзя писать в логи?**

<details><summary>Ответ</summary>

Секреты (пароли, токены) и персональные данные без необходимости.

</details>

**10. Чем Loki отличается от OpenSearch?**

<details><summary>Ответ</summary>

Loki индексирует только метки и дешевле, но ищет перебором; OpenSearch строит полнотекстовый индекс, поиск быстрее и богаче, но стоит больше.

</details>

**11. Что такое сборщик логов?**

<details><summary>Ответ</summary>

Агент (например, Grafana Alloy), который читает логи, добавляет метки и отправляет их в хранилище.

</details>

**12. Как из логов получить число запросов в секунду?**

<details><summary>Ответ</summary>

`rate({service="api"}[5m])` (с нужными фильтрами).

</details>

## Шпаргалка

```logql
{service="api"}
{service="api"} |= "error"
{service="api"} | json | level="error" | line_format "{{.msg}}"
sum by (service) (count_over_time({env="dev"}[5m]))
sum by (level) (count_over_time({service="api"} | json [5m]))
rate({service="api"} |= "failed" [5m])
```

## Связанные материалы

- [Квиз](quiz.ru.md)
- [04 · Grafana](../04-grafana/expert.ru.md)

## Источники

- [Loki: Architecture](https://grafana.com/docs/loki/latest/get-started/architecture/)
- [LogQL: Log queries](https://grafana.com/docs/loki/latest/query/log_queries/)
- [Loki: HTTP API](https://grafana.com/docs/loki/latest/reference/loki-http-api/)
- [Loki: Structured metadata](https://grafana.com/docs/loki/latest/get-started/labels/structured-metadata/)
