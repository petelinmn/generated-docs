---
title: "Основы наблюдаемости: экспертная теория"
lang: ru
track: observability
kind: module
doc: expert
slug: 01-fundamentals
part: 1
tags: [observability, monitoring, metrics, logs, traces, red-method, use-method, golden-signals, cardinality]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# Основы наблюдаемости: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Временной ряд — это уникальная комбинация имени метрики и набора меток. Prometheus хранит ряды в собственной базе TSDB: данные за недавнее время держатся в памяти и пишутся в журнал (WAL), затем каждые два часа сбрасываются в блоки на диске. Память растёт с числом **активных** рядов, а не с числом запросов; поэтому кардинальность — главный фактор стоимости.

Сбор происходит так: Prometheus по расписанию (`scrape_interval`) делает HTTP-запрос к цели, разбирает текст и сохраняет значения с меткой времени сбора. Он добавляет метки `job` и `instance` и служебные ряды (`up`, `scrape_duration_seconds`).

## Справочник

### Сигналы и их свойства

| Свойство | Метрики | Логи | Трассы |
|---|---|---|---|
| Единица | ряд чисел | событие | span в дереве |
| Объём | зависит от кардинальности | зависит от трафика | зависит от сэмплирования |
| Лучше всего | алерты, тренды | детали события | где тормозит запрос |
| Слабое место | нет деталей конкретного запроса | дорогие и шумные | нужен контекст через все сервисы |

### Типы метрик Prometheus

| Тип | Поведение | Пример |
|---|---|---|
| counter | только растёт (сбрасывается при перезапуске) | `http_requests_total` |
| gauge | растёт и падает | `app_queue_length` |
| histogram | счётчики по корзинам значений | задержки запросов |
| summary | квантили на стороне приложения | устаревающий вариант histogram |

### Служебные ряды сбора

| Ряд | Смысл |
|---|---|
| `up` | 1, если последний сбор успешен |
| `scrape_duration_seconds` | время сбора |
| `scrape_samples_scraped` | сколько значений получено |

## Подвохи

### Нет `_total` — нет конвенции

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

Метрика-счётчик без `_total` и без `# HELP` проходит сбор, но `promtool` предупреждает: имена влияют на читаемость запросов.

### Счётчик сбрасывается

После перезапуска приложения значение счётчика возвращается к нулю. Поэтому значение берут через `rate()`, которая корректно обрабатывает сброс, а не как «текущее значение».

### `up` равен 1, а приложение сломано

`up` показывает только доступность эндпоинта. Приложение может отдавать метрики и при этом не обрабатывать запросы. Для проверки нужны метрики самой работы (RED).

### Логи без структуры

```json
{"duration_ms": 87, "level": "INFO", "msg": "order created", "order_id": 42, "trace_id": "4bf92f3577b34da6a3ce929d0e0e4736", "user": "ann"}
{"level": "ERROR", "msg": "payment failed", "order_id": 42, "reason": "card_declined", "trace_id": "4bf92f3577b34da6a3ce929d0e0e4736"}
```

Запись с полями можно фильтровать по `order_id` или `trace_id`; запись-строка — только полнотекстовым поиском.

### Высокая кардинальность

Метка `user_id` с миллионом значений даёт миллион рядов на каждую метрику и может переполнить память Prometheus. Прямых ошибок при этом не будет: система просто замедлится.

## Компромиссы и альтернативы

| Подход | Плюс | Минус |
|---|---|---|
| Метрики + логи + трассы | полная картина | три системы, много данных |
| Только метрики | дёшево | нет деталей |
| Логи как метрики (подсчёт по логам) | не нужно менять код | дорого и медленно |
| Платные SaaS | не нужно эксплуатировать | цена, привязка к поставщику |
| OpenTelemetry | один стандарт для всех сигналов | зрелость отличается по сигналам |

## Вопросы с собеседований

**1. Чем наблюдаемость отличается от мониторинга?**

<details><summary>Ответ</summary>

Мониторинг отвечает на заранее известные вопросы; наблюдаемость позволяет исследовать неожиданные, по богатым данным о работе системы.

</details>

**2. Три основных сигнала и роль каждого?**

<details><summary>Ответ</summary>

Метрики — что не так (агрегаты), трассы — где (путь запроса), логи — почему (детали события).

</details>

**3. Что такое RED?**

<details><summary>Ответ</summary>

Rate, Errors, Duration — метрики для сервиса, обрабатывающего запросы.

</details>

**4. Что такое USE?**

<details><summary>Ответ</summary>

Utilization, Saturation, Errors — метрики для ресурсов.

</details>

**5. В чём разница pull и push?**

<details><summary>Ответ</summary>

В pull сервер сам опрашивает цель; в push приложение отправляет данные. Pull удобен проверкой доступности (`up`), push — для коротких задач.

</details>

**6. Что такое кардинальность и почему она важна?**

<details><summary>Ответ</summary>

Число уникальных комбинаций меток. Каждая даёт отдельный ряд, поэтому память и стоимость растут с ней.

</details>

**7. Почему счётчик читают через `rate`?**

<details><summary>Ответ</summary>

Абсолютное значение сбрасывается при перезапуске и мало говорит; `rate` даёт скорость и учитывает сброс.

</details>

**8. Подвох: `up == 1`. Значит ли это, что сервис здоров?**

<details><summary>Ответ</summary>

Нет. Это лишь успех сбора метрик; здоровье покажут RED-метрики.

</details>

**9. Какие данные нельзя класть в метки?**

<details><summary>Ответ</summary>

С неограниченным числом значений: идентификаторы пользователей и заказов, полные URL, сообщения об ошибках.

</details>

**10. Зачем `trace_id` в логах?**

<details><summary>Ответ</summary>

Чтобы перейти от записи лога к трассе того же запроса и обратно.

</details>

**11. Чем gauge отличается от counter?**

<details><summary>Ответ</summary>

Gauge может уменьшаться (память, очередь), counter только растёт.

</details>

**12. Назовите четыре золотых сигнала.**

<details><summary>Ответ</summary>

Задержка (latency), трафик (traffic), ошибки (errors), насыщение (saturation).

</details>

## Шпаргалка

```bash
curl -s localhost:8000/metrics               # посмотреть метрики
promtool check metrics < metrics.txt         # проверить формат
promtool check config prometheus.yml         # проверить конфигурацию
# запросы: up; rate(http_requests_total[5m]); sum by (code) (rate(...))
```

## Связанные материалы

- [Квиз](quiz.ru.md)
- [Трек Observability](../../overview.ru.md)

## Источники

- [Prometheus: Concepts](https://prometheus.io/docs/concepts/data_model/)
- [Prometheus: Storage](https://prometheus.io/docs/prometheus/latest/storage/)
- [Prometheus: Jobs and instances](https://prometheus.io/docs/concepts/jobs_instances/)
- [OpenTelemetry: Signals](https://opentelemetry.io/docs/concepts/signals/)
