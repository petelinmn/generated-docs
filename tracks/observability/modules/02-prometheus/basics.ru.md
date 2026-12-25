---
title: "Prometheus: базовая теория"
lang: ru
track: observability
kind: module
doc: basics
slug: 02-prometheus
part: 1
tags: [observability, prometheus, scrape, tsdb, exporter, pushgateway, service-discovery, relabeling, recording-rules]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-24
---

# Prometheus: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

[Модуль 01](../01-fundamentals/basics.ru.md) показал три сигнала и формат метрик; Prometheus — система, которая метрики собирает и хранит. К концу модуля читатель умеет:

- описать модель «Prometheus сам опрашивает цели» и написать конфигурацию с заданиями и целями;
- проверять конфигурацию и правила перед запуском через `promtool`;
- читать состояние целей и добавлять цели без перезапуска;
- понимать, когда нужен экспортер.

## Модель: обходчик с журналом

**Prometheus** — обходчик: по расписанию (`scrape_interval`) он заходит на каждую **цель** (target) по адресу `/metrics`, читает текст метрик и записывает значения вместе с меткой времени в свою базу временных рядов. Цели группируются в **задания** (job); к каждому ряду Prometheus сам добавляет метки `job` и `instance`. Откуда берётся список целей: из конфигурации (`static_configs`), из файла (`file_sd_configs`), из API Kubernetes или облака (**обнаружение сервисов**). Метка `up` — собственный признак здоровья цели (1 или 0). **Переразметка** (relabeling) меняет метки целей до опроса, а `metric_relabel_configs` — метки и имена рядов после. Приложение, которое не умеет отдавать метрики, подключают через **экспортер** — отдельный процесс, переводящий данные системы в формат Prometheus (`node_exporter` — метрики машины).

```mermaid
flowchart LR
  SD["обнаружение целей<br/>(конфиг, файл, Kubernetes)"] --> P["Prometheus<br/>опрашивает /metrics"]
  A["сервис"] -->|/metrics| P
  X["экспортер<br/>(node_exporter)"] -->|/metrics| P
  P --> DB[("база временных рядов")]
  P -->|up| H["здоровье целей"]
```

## Конфигурация

```yaml
# prometheus.yml
global:
  scrape_interval: 2s            # how often to scrape (15s by default)
rule_files:
  - /etc/prometheus/rules.yml
scrape_configs:
  - job_name: file-sd            # targets come from a file that can change at runtime
    file_sd_configs:
      - files: ["/etc/prometheus/targets.json"]
  - job_name: hist
    static_configs:
      - targets: ["learn-exp2:8001"]
    metric_relabel_configs:      # applied to scraped samples: drop one metric
      - source_labels: [__name__]
        regex: "http_request_duration_seconds_sum"
        action: drop
```

- `global.scrape_interval` — как часто опрашивать цели (по умолчанию 1 минута; в примере 2 с, чтобы быстро увидеть данные).
- `scrape_configs` — список заданий (`job_name`), у каждого свои цели.
- `static_configs` — цели прямо в файле; `file_sd_configs` читает их из файла, который можно менять без перезапуска.
- `rule_files` — файлы с правилами.

Файл целей:

```json
[{"targets": ["learn-exp:8000"], "labels": {"team": "shop", "env": "dev"}}]
```

Метки из файла (`team`, `env`) попадают на все ряды этой цели.

## Проверка перед запуском

```console
$ promtool check config prometheus.yml
Checking prometheus.yml
  FAILED: "/etc/prometheus/rules.yml" does not point to an existing file

$ promtool check config prom2c.yml            # after fixing the path
Checking prom2c.yml
  SUCCESS: 1 rule files found
 SUCCESS: prom2c.yml is valid prometheus config file syntax

$ promtool check rules bad.yml                # a broken expression
Checking bad.yml
  FAILED:
bad.yml: 5:11: group "x", rule 1, "bad": could not parse expression: 1:18: parse error: unclosed left parenthesis
```

`promtool check config` проверяет синтаксис и существование файлов правил, `promtool check rules` — выражения в правилах.

## Состояние целей

```console
$ curl -s localhost:9090/api/v1/targets | jq -c '.data.activeTargets[] | [.labels, .health]'
[{"env":"dev","instance":"learn-exp:8000","job":"file-sd","team":"shop"},"up"]
[{"instance":"learn-exp2:8001","job":"hist"},"up"]
$ curl -s localhost:9090/api/v1/label/job/values
{"status":"success","data":["file-sd","hist"]}
$ curl -s localhost:9090/api/v1/status/buildinfo | jq -r .data.version
3.17.0
```

- `targets` показывает каждую цель с метками и здоровьем (`up` или `down`, при ошибке — `lastError`).
- Метки `job` и `instance` добавляет Prometheus; остальные пришли из конфигурации.
- Обычно ту же информацию показывает веб-интерфейс (страница Status → Targets).

## Экспортеры

Если приложение само не умеет отдавать метрики, ставят экспортер — отдельный процесс, который переводит данные системы в формат Prometheus. `node_exporter` отдаёт метрики машины: `node_cpu_seconds_total` (счётчик), `node_memory_MemAvailable_bytes` и `node_filesystem_avail_bytes` (датчики). Экспортеры есть для баз данных, брокеров и железа.

## Ошибки новичка

- ❌ Не проверить конфигурацию перед перезапуском → ✅ `promtool check config`.
- ❌ Ожидать, что изменение файла применится само → ✅ перезагрузите конфигурацию (`/-/reload` или сигнал SIGHUP); файл целей `file_sd` подхватывается сам.
- ❌ Доступность цели принять за здоровье сервиса → ✅ смотрите RED-метрики (см. [01 · Основы](../01-fundamentals/advanced.ru.md)).

## Сценарий: новые цели без перезапуска, метки и отбрасывание ненужных рядов

Два экземпляра сервиса работают в контейнерах `learn-obs-a` и `learn-obs-b`. Prometheus настроен двумя заданиями: `workers` читает цели из файла `targets.json` (с метками `team`), `lean` опрашивает один экземпляр напрямую и отбрасывает ряды `job_duration_seconds_sum` и `_created`. Сначала в файле одна цель; затем в файл добавляется вторая, а потом второй экземпляр останавливается. Состояние целей читается из HTTP API `/api/v1/targets`. Параметр `refresh_interval: 2s` заставляет Prometheus перечитывать файл каждые две секунды: на настоящих серверах изменения файла обычно подхватываются сразу, но для проверки в контейнерах на Windows периодическое чтение надёжнее.

`app.py`:

```python
import os
import time
from prometheus_client import Counter, Histogram, start_http_server

JOBS = Counter("jobs_processed", "Jobs processed.")
LAT = Histogram("job_duration_seconds", "Job duration.", buckets=(0.1, 1.0))
JOBS.inc(int(os.environ.get("JOBS", "5")))
for _ in range(3):
    LAT.observe(0.2)
start_http_server(8000)
while True:
    time.sleep(1)
```

`prometheus.yml`:

```yaml
global:
  scrape_interval: 1s
scrape_configs:
  - job_name: workers
    file_sd_configs:
      - files: ["/targets/targets.json"]
        refresh_interval: 2s
  - job_name: lean
    static_configs:
      - targets: ["learn-obs-a:8000"]
    metric_relabel_configs:
      - source_labels: [__name__]
        regex: "job_duration_seconds_(sum|created)"
        action: drop
```

`queries.py`:

```python
import sys
import time
import requests

API = "http://learn-obs-prom:9090/api/v1"

def targets():
    rows = requests.get(f"{API}/targets", timeout=5).json()["data"]["activeTargets"]
    return sorted((r["scrapePool"], r["labels"]["instance"], r["labels"].get("team", "-"), r["health"])
                  for r in rows)

def query(expr):
    return requests.get(f"{API}/query", params={"query": expr}, timeout=5).json()["data"]["result"]

phase = sys.argv[1]
if phase == "first":
    for _ in range(30):
        try:
            if any(h == "up" for *_, h in targets()):
                break
        except requests.RequestException:
            pass
        time.sleep(1)
time.sleep(4)
print(f"--- {phase} ---")
for pool, instance, team, health in targets():
    print(f"{pool:8} {instance:18} team={team:8} {health}")
if phase == "first":
    names = sorted({r["metric"]["__name__"] for r in query('{job="lean"}')} - {"up"})
    print("series kept for job lean:", [n for n in names if n.startswith("job_")])
    names = sorted({r["metric"]["__name__"] for r in query('{job="workers"}')} - {"up"})
    print("series kept for job workers:", [n for n in names if n.startswith("job_")])
```

```console
mkdir targets
echo '[{"targets": ["learn-obs-a:8000"], "labels": {"team": "shop"}}]' > targets/targets.json
docker network create learn-obsnet
docker run -d --name learn-obs-a --network learn-obsnet -v "$PWD:/w" -w /w learn-lab-obs:py python app.py
docker run -d --name learn-obs-b --network learn-obsnet -v "$PWD:/w" -w /w learn-lab-obs:py python app.py
docker run -d --name learn-obs-prom --network learn-obsnet \
  -v "$PWD/prometheus.yml:/etc/prometheus/prometheus.yml:ro" -v "$PWD/targets:/targets" prom/prometheus:v3.17.0
docker run --rm --network learn-obsnet -v "$PWD:/w" -w /w learn-lab-obs:py python queries.py first
# add the second instance to the target file: no restart of Prometheus
echo '[{"targets": ["learn-obs-a:8000"], "labels": {"team": "shop"}}, {"targets": ["learn-obs-b:8000"], "labels": {"team": "billing"}}]' > targets/targets.json
docker run --rm --network learn-obsnet -v "$PWD:/w" -w /w learn-lab-obs:py python queries.py added
# stop the second instance
docker stop learn-obs-b
docker run --rm --network learn-obsnet -v "$PWD:/w" -w /w learn-lab-obs:py python queries.py stopped
# cleanup
docker rm -f learn-obs-a learn-obs-b learn-obs-prom
docker network rm learn-obsnet
```

```text
--- first ---
lean     learn-obs-a:8000   team=-        up
workers  learn-obs-a:8000   team=shop     up
series kept for job lean: ['job_duration_seconds_bucket', 'job_duration_seconds_count']
series kept for job workers: ['job_duration_seconds_bucket', 'job_duration_seconds_count', 'job_duration_seconds_created', 'job_duration_seconds_sum']
--- added ---
lean     learn-obs-a:8000   team=-        up
workers  learn-obs-a:8000   team=shop     up
workers  learn-obs-b:8000   team=billing  up
--- stopped ---
lean     learn-obs-a:8000   team=-        up
workers  learn-obs-a:8000   team=shop     up
workers  learn-obs-b:8000   team=billing  down
```

### Разбор

- Задание `workers` присвоило цели метку `team=shop` из файла, а `lean` метки не получило: метки целей задаются в конфигурации и попадают на все ряды цели, что позволяет потом группировать запросы по командам.
- Фильтр `metric_relabel_configs` сработал после опроса: у `lean` остались `_bucket` и `_count`, у `workers` — все четыре ряда гистограммы. Отбрасывание лишних рядов снижает расход памяти ([модуль 13](../13-scaling-and-cost/overview.ru.md)); отбрасывать нужно с оглядкой на запросы (без `_sum` нельзя посчитать среднее).
- После добавления второй цели в файл Prometheus начал опрашивать `learn-obs-b:8000` (`team=billing`, `up`) без перезапуска и без перезагрузки конфигурации: так работает обнаружение сервисов (service discovery) через файл. Для Kubernetes и облака используют обнаружение через их API ([модуль 12](../12-kubernetes-monitoring/overview.ru.md)).
- Когда второй контейнер остановили, цель осталась в списке со здоровьем `down`: Prometheus помнит, что цель должна быть, и показывает её недоступность (`up` равен 0), а не молча забывает. Это и есть сигнал для алерта «цель недоступна» ([модуль 06](../06-alerting/overview.ru.md)).

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| постоянно работающие сервисы | опрос (pull) | отправка (push) от каждого процесса |
| цели меняются (масштабирование, контейнеры) | обнаружение сервисов: файл, Kubernetes | список целей в конфиге вручную |
| метрики железа и ОС, баз данных, брокеров | готовые экспортеры | собственные скрипты без формата |
| короткие пакетные задания, живущие секунды | Pushgateway или запись в файл | опрос: задание завершится раньше |
| сократить расход памяти и места | `metric_relabel_configs`, отказ от лишних рядов | хранить всё «на всякий случай» |
| проверка перед выкладкой | `promtool check config`, `check rules` | перезапуск с ошибкой |

Сравнение с аналогами: Pull (опрос) даёт простую диагностику (цель недоступна — виден `up=0`), контроль нагрузки на стороне сервера и один центр настроек, но требует доступа сервера до цели; push подходит для короткоживущих заданий и закрытых сетей. Одиночный Prometheus не масштабируется неограниченно и не хранит данные годами: для этого используют удалённую запись (remote write) и долгосрочные хранилища ([модуль 13](../13-scaling-and-cost/overview.ru.md)). В Kubernetes обнаружение целей ведёт оператор ([модуль 12](../12-kubernetes-monitoring/overview.ru.md)). Метрики машины — те же понятия, что в [Linux](../../../linux/overview.ru.md).

## Попробуйте сами

1. Замените в задании `lean` регулярное выражение на `job_duration_seconds_.*`. Какие ряды `job_...` останутся у `lean`?
2. Удалите вторую цель из `targets.json` вместо остановки контейнера. Как отличается состояние от остановки?
3. Какой запрос найдёт все цели, недоступные сейчас?

<details>
<summary>Ответы</summary>

1. Ни одного ряда `job_duration_seconds_*`: останется только счётчик `jobs_processed_total` и служебный `up`. Фильтр действует на имена рядов после опроса, поэтому слишком широкое выражение стирает и нужное.
2. Цель исчезнет из списка совсем: она больше не обнаруживается. Остановленная цель остаётся в списке с `down`. Удаление — намеренное исключение, а остановка — сбой, который должен вызвать алерт.
3. `up == 0`: ряд `up` создаётся для каждой цели, и значение 0 означает неудачный последний опрос.

</details>

## Итоги

- Prometheus опрашивает цели по расписанию и хранит значения с метками `job` и `instance`.
- Список целей задают в конфигурации, файле или через обнаружение сервисов; изменения файла подхватываются без перезапуска.
- `up` показывает достижимость цели; остановленная цель остаётся в списке с `down`.
- Переразметка меняет метки до опроса, `metric_relabel_configs` — после; ненужные ряды отбрасывают, но учитывают запросы.
- Конфигурацию и правила проверяют `promtool` до запуска; для систем без метрик ставят экспортер.

**Дальше:** как задавать вопросы к собранным рядам — язык запросов PromQL в [модуле 03](../03-promql/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [01 · Основы наблюдаемости](../01-fundamentals/basics.ru.md)

## Источники

- [Prometheus: Configuration](https://prometheus.io/docs/prometheus/latest/configuration/configuration/)
- [Prometheus: Getting started](https://prometheus.io/docs/prometheus/latest/getting_started/)
- [Prometheus: HTTP API](https://prometheus.io/docs/prometheus/latest/querying/api/)
- [Node exporter](https://prometheus.io/docs/guides/node-exporter/)
