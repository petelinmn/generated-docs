---
title: "Prometheus: экспертная теория"
lang: ru
track: observability
kind: module
doc: expert
slug: 02-prometheus
part: 1
tags: [observability, prometheus, scrape, tsdb, exporter, pushgateway, service-discovery, relabeling, recording-rules]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# Prometheus: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Prometheus — один процесс. Менеджер сбора (scrape manager) по расписанию запрашивает цели, разбирает ответ и пишет значения в TSDB. Свежие данные лежат в «голове» (head block) в памяти и защищены журналом упреждающей записи (WAL); примерно каждые два часа голова сбрасывается в неизменяемый блок на диске, блоки периодически объединяются (compaction). Запросы читают и голову, и блоки.

Обработчик правил вычисляет группы с заданным `interval`; записывающее правило сохраняет результат обратно в TSDB, алертинг-правила (см. модуль об алертинге) создают оповещения. Prometheus не кластеризуется: для отказоустойчивости запускают две одинаковые копии, для масштаба — шардируют цели или используют удалённую запись.

Метка времени у значения — это момент сбора (не время события у приложения). Если сбор не удался, Prometheus записывает `up 0`, а значения метрики за этот интервал пропадают.

## Справочник

### Разделы конфигурации

| Раздел | Назначение |
|---|---|
| `global` | `scrape_interval`, `scrape_timeout`, `evaluation_interval`, `external_labels` |
| `scrape_configs` | задания и цели |
| `rule_files` | файлы правил |
| `alerting` | адреса Alertmanager |
| `remote_write`, `remote_read` | внешнее хранилище |
| `storage` | параметры хранилища |

### Параметры задания

| Параметр | Значение |
|---|---|
| `job_name` | имя задания (метка `job`) |
| `scrape_interval`, `scrape_timeout` | переопределяют глобальные |
| `metrics_path` | путь (по умолчанию `/metrics`) |
| `scheme` | `http` или `https` |
| `honor_labels` | какие метки главнее — цели или Prometheus |
| `static_configs`, `file_sd_configs`, `kubernetes_sd_configs` | откуда цели |
| `relabel_configs`, `metric_relabel_configs` | преобразование меток |
| `sample_limit`, `label_limit` | защита от взрыва кардинальности |

### Флаги

| Флаг | Назначение |
|---|---|
| `--config.file` | файл конфигурации |
| `--storage.tsdb.path` | каталог данных |
| `--storage.tsdb.retention.time` | срок хранения (15d по умолчанию) |
| `--storage.tsdb.retention.size` | предел размера |
| `--web.enable-lifecycle` | включает `/-/reload` и `/-/quit` |
| `--web.enable-remote-write-receiver` | приём удалённой записи |

## Подвохи

### Конфигурация с ошибкой не применяется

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

Неверный путь к файлу правил делает конфигурацию недействительной. При запуске Prometheus не стартует, при `reload` оставляет старую конфигурацию и пишет ошибку в лог. Проверяйте `promtool` до применения.

### Метка отброшена, но ряд остался

`metric_relabel_configs` с `drop` удаляет ряд полностью, а `labeldrop` только метку. Если после удаления метки два ряда совпали, остаётся «последний выигрывает», а значения перемешиваются и результат бессмыслен.

### Pushgateway не забывает

```console
$ curl -s -X PUT --data-binary @metrics.txt http://pushgateway:9091/metrics/job/nightly_backup
$ curl -s http://pushgateway:9091/metrics | grep ^backup
backup_last_success_timestamp_seconds{instance="",job="nightly_backup"} 1.797326e+09
```

Значение остаётся, пока его не удалят (`DELETE`). Если задание перестало работать, шлюз продолжает отдавать старое время успеха, и алерты на «давно не было успеха» нужно строить по значению метки времени.

### Гистограмма и границы корзин

```text
# HELP http_request_duration_seconds Request latency.
# TYPE http_request_duration_seconds histogram
http_request_duration_seconds_bucket{le="0.1"} 6
http_request_duration_seconds_bucket{le="0.5"} 9
http_request_duration_seconds_bucket{le="1"} 10
http_request_duration_seconds_bucket{le="+Inf"} 10
http_request_duration_seconds_sum 2.5
http_request_duration_seconds_count 10
```

Если границы корзин плохо подобраны (все значения в одной корзине), квантили будут приблизительными: Prometheus интерполирует линейно внутри корзины.

### Интервал сбора и окно `rate`

Окно в `rate(metric[w])` должно содержать как минимум две точки: правило практики — не меньше четырёх интервалов сбора. При 2-секундном сборе окно `[10s]` годится, окно `[1s]` вернёт пусто.

## Компромиссы и альтернативы

| Решение | Плюс | Минус |
|---|---|---|
| Prometheus один | просто, быстро | один узел, ограниченный срок |
| Две копии | отказоустойчивость | дублируются данные |
| Удалённая запись (Mimir, Thanos, VictoriaMetrics) | долгое хранение, масштаб | дополнительная система |
| Push (OTLP, StatsD) вместо pull | подходит закрытым сетям | меньше контроля над доступностью |
| Агент (Grafana Agent, OpenTelemetry Collector) | сбор и отправка вне сервера | ещё одно звено |

## Вопросы с собеседований

**1. Как Prometheus получает метрики?**

<details><summary>Ответ</summary>

Опрашивает цели по HTTP (`/metrics`) по расписанию (pull).

</details>

**2. Чем `relabel_configs` отличается от `metric_relabel_configs`?**

<details><summary>Ответ</summary>

Первое меняет метки цели до сбора (выбор целей, адрес); второе — метки и сами значения после сбора (можно отбросить метрики).

</details>

**3. Что такое записывающее правило и зачем?**

<details><summary>Ответ</summary>

Заранее вычисляет запрос и сохраняет результат как новый ряд: ускоряет дашборды и алерты.

</details>

**4. Для чего Pushgateway и в чём риск?**

<details><summary>Ответ</summary>

Для коротких заданий. Риск: данные не исчезают сами, а `up` отражает доступность шлюза.

</details>

**5. Как хранятся данные?**

<details><summary>Ответ</summary>

В локальной TSDB: свежие данные в памяти с WAL, затем блоки на диске; срок по умолчанию 15 дней.

</details>

**6. Как применить изменённую конфигурацию без перезапуска?**

<details><summary>Ответ</summary>

`POST /-/reload` (при `--web.enable-lifecycle`) или SIGHUP.

</details>

**7. Как посчитать 90-й процентиль задержки?**

<details><summary>Ответ</summary>

`histogram_quantile(0.9, sum by (le) (rate(..._bucket[5m])))`.

</details>

**8. Подвох: цель показывает `up 1`, а данных нет. Почему?**

<details><summary>Ответ</summary>

Метрики могли быть отброшены `metric_relabel_configs`, либо приложение не отдаёт нужных рядов; `up` говорит лишь об успехе сбора.

</details>

**9. Как масштабировать Prometheus?**

<details><summary>Ответ</summary>

Шардировать цели между несколькими серверами, объединять результаты (federation, удалённая запись в Mimir/Thanos/VictoriaMetrics).

</details>

**10. Что делает `honor_labels`?**

<details><summary>Ответ</summary>

Определяет, чьи метки главнее при конфликте: цели (`true`) или назначенные Prometheus (`false`).

</details>

**11. Зачем `sample_limit`?**

<details><summary>Ответ</summary>

Ограничивает число значений от цели: защищает от взрыва кардинальности.

</details>

**12. Что такое `file_sd_configs`?**

<details><summary>Ответ</summary>

Обнаружение целей из файлов JSON или YAML, которые перечитываются при изменении.

</details>

## Шпаргалка

```bash
promtool check config prometheus.yml
promtool check rules rules.yml
curl -X POST localhost:9090/-/reload
curl localhost:9090/api/v1/targets
curl 'localhost:9090/api/v1/query?query=up'
```

## Связанные материалы

- [Квиз](quiz.ru.md)
- [01 · Основы наблюдаемости](../01-fundamentals/expert.ru.md)

## Источники

- [Prometheus: Command-line flags](https://prometheus.io/docs/prometheus/latest/command-line/prometheus/)
- [Prometheus: Storage](https://prometheus.io/docs/prometheus/latest/storage/)
- [Prometheus: Configuration](https://prometheus.io/docs/prometheus/latest/configuration/configuration/)
- [Prometheus: Federation](https://prometheus.io/docs/prometheus/latest/federation/)
