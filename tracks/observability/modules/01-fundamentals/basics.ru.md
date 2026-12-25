---
title: "Основы наблюдаемости: базовая теория"
lang: ru
track: observability
kind: module
doc: basics
slug: 01-fundamentals
part: 1
tags: [observability, monitoring, metrics, logs, traces, red-method, use-method, golden-signals, cardinality]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-24
---

# Основы наблюдаемости: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Модуль вводит базовые понятия наблюдаемости и общий пример, на котором строятся следующие модули; нужны Docker и умение читать простой код на Python. К концу модуля читатель умеет:

- назвать три сигнала (метрики, логи, трассы) и сказать, на какой вопрос отвечает каждый;
- прочитать формат метрик Prometheus и выбрать тип метрики;
- задать вопрос о доступности, доле ошибок и задержке;
- писать структурированные логи с идентификатором трассы.

## Модель: приборная панель самолёта и бортовой самописец

**Наблюдаемость** (observability) — способность понять, что происходит внутри системы, по тому, что она отдаёт наружу. Аналогия — самолёт: приборная панель показывает числа (высота, скорость) — это **метрики**; бортовой самописец записывает события («левый двигатель: давление упало») — это **логи**; карта маршрута одного рейса со всеми пересадками — это **трасса** (trace). Метрики дёшевы и отвечают на вопрос «что-то не так?», логи — «что именно случилось?», трассы — «где в цепочке сервисов потеряно время?». Метрика — число с **метками** (labels), меняющееся во времени; каждая комбинация меток — отдельный **временной ряд** (time series). Типы: **счётчик** (counter, только растёт), **датчик** (gauge, растёт и падает), **гистограмма** (histogram, число замеров в корзинах). Prometheus сам опрашивает сервисы (**pull**) по адресу `/metrics` и хранит ряды.

```mermaid
flowchart LR
    A[Приложение] -->|/metrics| M[Prometheus]
    A -->|JSON в stdout| L[Сборщик логов]
    A -->|OTLP| T[Хранилище трасс]
    M --> G[Grafana]
    L --> G
    T --> G
```

## Три сигнала

| Сигнал | Что это | Пример | Цена |
|---|---|---|---|
| Метрика | число с метками, меняющееся во времени | запросов в секунду | низкая и постоянная |
| Лог | запись о событии с контекстом | «платёж отклонён, заказ 42» | растёт с трафиком |
| Трасса | дерево операций одного запроса | HTTP → сервис заказов → БД | зависит от сэмплирования |

```mermaid
flowchart LR
    A[Приложение] -->|/metrics| M[Prometheus]
    A -->|JSON в stdout| L[Сборщик логов]
    A -->|OTLP| T[Хранилище трасс]
    M --> G[Grafana]
    L --> G
    T --> G
```

## Формат метрик

```text
# HELP http_requests_total Total HTTP requests.
# TYPE http_requests_total counter
http_requests_total{method="GET",code="200"} 9
http_requests_total{method="GET",code="500"} 1
# HELP app_queue_length Items waiting in the queue.
# TYPE app_queue_length gauge
app_queue_length 4
```

- `# HELP` — описание, `# TYPE` — тип (`counter`, `gauge`, `histogram`, `summary`).
- Счётчик (`counter`) только растёт, поэтому в имени `_total`; значение интересно через скорость (`rate`).
- Датчик (`gauge`) может расти и падать (длина очереди, память).
- Метки (`method="GET"`) разделяют метрику на ряды; каждая комбинация меток — отдельный временной ряд.

Проверить формат можно утилитой `promtool`:

```console
$ promtool check metrics < metrics.txt
$ echo $?
0
$ printf '# TYPE http_requests counter\nhttp_requests 1\n' | promtool check metrics
http_requests counter metrics should have "_total" suffix
http_requests no help text
$ echo $?
3
$ printf 'bad_metric 1\nBad-Name 2\n' | promtool check metrics
error while linting: text format parsing error in line 2: expected float as value, got "-Name"
```

`promtool check metrics` ругается на счётчик без суффикса `_total` и на метрику без `# HELP`, а на невалидный текст сообщает ошибку разбора.

## Prometheus опрашивает сервис

```yaml
# prometheus.yml
global:
  scrape_interval: 2s
scrape_configs:
  - job_name: demo
    static_configs:
      - targets: ["learn-exp:8000"]
```

После запуска `up` показывает, достижима ли цель:

```console
$ curl -s localhost:19090/api/v1/query --data-urlencode 'query=up'
{"status":"success","data":{"resultType":"vector","result":[{"metric":{"__name__":"up","instance":"learn-exp:8000","job":"demo"},"value":[1797326089.410,"1"]}]}}
$ # error ratio (RED: Errors) = 5xx rate / all requests rate
$ curl -s localhost:19090/api/v1/query --data-urlencode 'query=sum(rate(http_requests_total{code=~"5.."}[10s])) / sum(rate(http_requests_total[10s]))'
...  "value":[...,"0.1"]
```

`up` равен 1, если последний сбор удался. Доля ошибок — отношение скорости запросов с кодом 5xx к скорости всех запросов; в тестовом сервисе каждый десятый запрос с ошибкой, поэтому `0.1` (подробно о `rate` — в следующих модулях).

## Структурированные логи

Строка «платёж отклонён» трудно искать. Запись в JSON с полями — легко:

```json
{"duration_ms": 87, "level": "INFO", "msg": "order created", "order_id": 42, "trace_id": "4bf92f3577b34da6a3ce929d0e0e4736", "user": "ann"}
{"level": "ERROR", "msg": "payment failed", "order_id": 42, "reason": "card_declined", "trace_id": "4bf92f3577b34da6a3ce929d0e0e4736"}
```

Код, который это печатает (Python, стандартная библиотека):

```python
import json, logging, sys

class J(logging.Formatter):
    def format(self, r):
        return json.dumps({"level": r.levelname, "msg": r.getMessage(),
                           **getattr(r, "ctx", {})}, sort_keys=True)

h = logging.StreamHandler(sys.stdout)
h.setFormatter(J())
log = logging.getLogger("app")
log.addHandler(h)
log.setLevel(logging.INFO)
log.info("order created", extra={"ctx": {"order_id": 42, "user": "ann", "duration_ms": 87,
                                         "trace_id": "4bf92f3577b34da6a3ce929d0e0e4736"}})
log.error("payment failed", extra={"ctx": {"order_id": 42, "reason": "card_declined",
                                           "trace_id": "4bf92f3577b34da6a3ce929d0e0e4736"}})
```

Поле `trace_id` связывает лог с трассой: найдя ошибку в логе, можно открыть весь путь запроса.

## Ошибки новичка

- ❌ Писать в логи всё как текст с подстановками → ✅ пишите поля в JSON.
- ❌ Брать метки с неограниченными значениями (`user_id`, `url` с id) → ✅ метки только с небольшим конечным набором значений.
- ❌ Строить алерты по логам, когда есть метрика → ✅ алерты по метрикам, логи для разбора.

## Сценарий: метрики сервиса заказов и вопросы к ним

Сервис заказов обработал 100 запросов: 90 успешных и 10 с ошибкой 500, каждый со своим временем ответа. Он публикует счётчик запросов, датчик длины очереди и гистограмму времени ответа в формате Prometheus. Prometheus опрашивает сервис раз в секунду, а скрипт задаёт ему вопросы по HTTP API: доступна ли цель, какова доля ошибок, каков медианный и 95-й процентиль времени ответа. Значения получены на фиксированных данных, поэтому результат повторяется; сервис и Prometheus работают в контейнерах одной сети.

`Dockerfile`:

```dockerfile
FROM python:3.13-slim
RUN pip install --no-cache-dir prometheus-client==0.22.1 requests
```

`app.py`:

```python
"""Order service model: fixed traffic is recorded at start-up, /metrics stays up."""
import time
from prometheus_client import Counter, Gauge, Histogram, start_http_server, generate_latest

REQUESTS = Counter("http_requests", "Total HTTP requests.", ["method", "code"])
QUEUE = Gauge("app_queue_length", "Items waiting in the queue.")
LATENCY = Histogram("http_request_duration_seconds", "Request latency.",
                    buckets=(0.05, 0.1, 0.25, 0.5, 1.0))

# 100 requests: 90 succeed, 10 fail; durations are fixed so the output is repeatable
for i in range(100):
    code = "500" if i % 10 == 9 else "200"
    REQUESTS.labels("GET", code).inc()
    LATENCY.observe(0.03 + (i % 10) * 0.04 + (0.5 if code == "500" else 0))
QUEUE.set(4)

text = generate_latest().decode()
print("\n".join(l for l in text.splitlines()
                if not l.startswith(("python_", "process_", "# HELP python_", "# TYPE python_",
                                     "# HELP process_", "# TYPE process_")) and "_created" not in l),
      flush=True)
start_http_server(8000)
while True:
    time.sleep(1)
```

`prometheus.yml`:

```yaml
global:
  scrape_interval: 1s
scrape_configs:
  - job_name: orders
    static_configs:
      - targets: ["learn-obs-app:8000"]
```

`queries.py`:

```python
import sys
import time
import requests

BASE = "http://learn-obs-prom:9090/api/v1/query"

def q(expr):
    r = requests.get(BASE, params={"query": expr}, timeout=5).json()
    return r["data"]["result"]

for _ in range(30):                     # wait until the first scrape has landed
    try:
        if q("up"):
            break
    except requests.RequestException:
        pass
    time.sleep(1)
time.sleep(3)

up = q("up")[0]
print("up:", up["metric"]["job"], up["metric"]["instance"], "=", up["value"][1])
for row in q("sum by (code) (http_requests_total)"):
    print("requests with code", row["metric"]["code"], "=", row["value"][1])
ratio = q('sum(http_requests_total{code=~"5.."}) / sum(http_requests_total)')[0]["value"][1]
print("error ratio (RED: errors):", ratio)
print("queue length:", q("app_queue_length")[0]["value"][1])
p50 = q("histogram_quantile(0.5, sum by (le) (http_request_duration_seconds_bucket))")[0]["value"][1]
p95 = q("histogram_quantile(0.95, sum by (le) (http_request_duration_seconds_bucket))")[0]["value"][1]
print(f"p50 = {float(p50):.3f} s, p95 = {float(p95):.3f} s")
print("average:", f"{float(q('http_request_duration_seconds_sum / http_request_duration_seconds_count')[0]['value'][1]):.3f}", "s")
series = q('count({__name__=~"http_requests_total|app_queue_length|http_request_duration_seconds.*"})')[0]["value"][1]
print("time series for these metrics:", series)
```

```console
docker build -t learn-lab-obs:py .
docker network create learn-obsnet
docker run -d --name learn-obs-app --network learn-obsnet -v "$PWD:/w" -w /w learn-lab-obs:py python app.py
docker run -d --name learn-obs-prom --network learn-obsnet -v "$PWD/prometheus.yml:/etc/prometheus/prometheus.yml:ro" prom/prometheus:v3.17.0
docker run --rm --network learn-obsnet -v "$PWD:/w" -w /w learn-lab-obs:py python queries.py
# cleanup
docker rm -f learn-obs-app learn-obs-prom
docker network rm learn-obsnet
```

```text
up: orders learn-obs-app:8000 = 1
requests with code 200 = 90
requests with code 500 = 10
error ratio (RED: errors): 0.1
queue length: 4
p50 = 0.212 s, p95 = 0.750 s
average: 0.260 s
time series for these metrics: 12
```

### Разбор

- `up` равен 1: Prometheus достучался до цели `learn-obs-app:8000` и разобрал ответ. Если бы сервис упал, `up` стал бы 0, и это самый ранний признак беды ([модуль 06](../06-alerting/overview.ru.md)).
- Счётчик, разбитый по метке `code`, показывает 90 и 10: метка превращает одну метрику в несколько рядов. Доля ошибок — отношение рядов с кодами `5..` к сумме всех: 0,1. Число запросов, долю ошибок и задержку принято смотреть вместе (метод RED: Rate, Errors, Duration).
- Датчик `app_queue_length` равен 4 и может меняться в обе стороны; для счётчика осмысленна не сама величина, а скорость роста ([модуль 03](../03-promql/overview.ru.md)).
- Гистограмма хранит не отдельные замеры, а число запросов в каждой «корзине» (`le` — «меньше или равно»). Медиана 0,212 с и 95-й процентиль 0,750 с вычислены линейной интерполяцией внутри корзины: все десять медленных запросов длились 0,89 с, а оценка дала 0,75 с. Точность оценки определяется границами корзин, поэтому их выбирают вокруг целевых порогов.
- Среднее 0,260 с лежит рядом с медианой и скрывает медленный хвост, который видно в 95-м процентиле. Поэтому задержку оценивают процентилями, а не средним.
- Шесть корзин плюс `_count` и `_sum`, плюс `_created` и ряды счётчика и датчика — 12 рядов на три метрики. Каждая комбинация меток создаёт новый ряд, и число рядов определяет стоимость хранения ([модуль 13](../13-scaling-and-cost/overview.ru.md)).

## Когда что использовать

| Вопрос | Какой сигнал | Не подходит, лучше |
|---|---|---|
| сервис жив? сколько запросов, ошибок? | метрики (`up`, счётчики) | поиск по логам |
| что произошло с заказом 42? | структурированный лог с полями | метрика с меткой `order_id` |
| где в цепочке из пяти сервисов потеряно время? | трасса | сопоставление логов вручную |
| когда будить дежурного? | алерт по метрике ([модуль 06](../06-alerting/overview.ru.md)) | алерт по строке в логе |
| насколько медленно у худших 5% пользователей? | гистограмма и процентили | среднее значение |
| ограниченное хранилище и бюджет | метрики с малым числом рядов | метка с неограниченными значениями |

Сравнение с аналогами: Метрики дёшевы и точны, но обобщены; логи подробны, но дороги и трудно агрегируются; трассы показывают путь запроса, но обычно сэмплируются. Prometheus собирает метрики сам (pull), другие системы (StatsD, часть облачных) принимают их от приложения (push). Для логов типичный выбор — Loki, для трасс — Tempo или Jaeger ([модуль 07](../07-distributed-tracing/overview.ru.md)), а единый способ инструментирования даёт OpenTelemetry ([модуль 08](../08-opentelemetry/overview.ru.md)). Аналогичные понятия мониторинга — в треках [Kubernetes](../../../kubernetes/overview.ru.md) и [Linux](../../../linux/overview.ru.md).

## Попробуйте сами

1. Добавьте к счётчику метку `user` со 1000 разных значений. Сколько рядов получится у `http_requests_total`?
2. Почему вместо среднего 0,260 с в панели показывают 95-й процентиль?
3. Что покажет `up`, если остановить контейнер `learn-obs-app`, и чем это лучше проверки по логам?

<details>
<summary>Ответы</summary>

1. До 2000 рядов (1000 значений × 2 кода при всех комбинациях) вместо 2: число рядов — произведение чисел значений меток. Метки с неограниченным набором значений (идентификаторы пользователей, URL с id) нельзя использовать.
2. Среднее 0,260 с близко к медиане и скрывает хвост: десять из ста запросов длились 0,89 с. Процентили показывают, как живётся худшим пользователям, и по ним задают цели ([модуль 10](../10-slo/overview.ru.md)).
3. `up` станет 0 после неудачного опроса: сигнал есть, даже когда сам сервис молчит. В логах «ничего» не отличить от «нет сообщений»; метрика `up` порождается самим Prometheus.

</details>

## Итоги

- Метрики, логи и трассы дополняют друг друга: что-то не так, что именно, где в цепочке.
- Метрика — число с метками; каждая комбинация меток — отдельный ряд, поэтому метки должны иметь ограниченный набор значений.
- Счётчик только растёт и интересен скоростью, датчик меняется в обе стороны, гистограмма даёт процентили.
- Prometheus опрашивает `/metrics`; `up` показывает, достижима ли цель.
- Структурированные логи с `trace_id` связывают запись с трассой.

**Дальше:** как Prometheus собирает и хранит метрики, какие бывают экспортёры и как выбрать тип метрики — в [модуле 02](../02-prometheus/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Трек Observability](../../overview.ru.md)

## Источники

- [Prometheus: Data model](https://prometheus.io/docs/concepts/data_model/)
- [Prometheus: Exposition formats](https://prometheus.io/docs/instrumenting/exposition_formats/)
- [Prometheus: promtool](https://prometheus.io/docs/prometheus/latest/command-line/promtool/)
- [OpenTelemetry: Observability primer](https://opentelemetry.io/docs/concepts/observability-primer/)
