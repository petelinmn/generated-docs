---
title: "Основы наблюдаемости: продвинутая теория"
lang: ru
track: observability
kind: module
doc: advanced
slug: 01-fundamentals
part: 1
tags: [observability, monitoring, metrics, logs, traces, red-method, use-method, golden-signals, cardinality]
versions: "Prometheus 3.17"
status: draft
updated: 2026-12-15
---

# Основы наблюдаемости: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Методы: RED, USE, золотые сигналы

| Метод | Для чего | Что измеряют |
|---|---|---|
| RED | сервисы, обрабатывающие запросы | Rate (скорость запросов), Errors (доля ошибок), Duration (задержка) |
| USE | ресурсы (CPU, диск, сеть) | Utilization (занятость), Saturation (очередь, ожидание), Errors |
| Четыре золотых сигнала | любая пользовательская система | latency, traffic, errors, saturation |

RED и USE дополняют друг друга: RED показывает, что видит пользователь, USE — почему ресурс не справляется. Для сервиса из примера:

```console
$ curl -s localhost:19090/api/v1/query --data-urlencode 'query=up'
{"status":"success","data":{"resultType":"vector","result":[{"metric":{"__name__":"up","instance":"learn-exp:8000","job":"demo"},"value":[1797326089.410,"1"]}]}}
$ # error ratio (RED: Errors) = 5xx rate / all requests rate
$ curl -s localhost:19090/api/v1/query --data-urlencode 'query=sum(rate(http_requests_total{code=~"5.."}[10s])) / sum(rate(http_requests_total[10s]))'
...  "value":[...,"0.1"]
```

## Pull и push

| Модель | Как | Плюсы | Минусы |
|---|---|---|---|
| Pull (Prometheus) | сервер сам опрашивает `/metrics` | `up` показывает, что цель недоступна; легко проверить руками (`curl`) | нужна сетевая доступность целей |
| Push (OTLP, StatsD) | приложение отправляет данные | подходит для коротких задач и закрытых сетей | пропажа данных сложнее заметить |

Для коротких заданий Prometheus использует Pushgateway (подробнее — в модуле о Prometheus).

## Кардинальность

Каждая уникальная комбинация меток — отдельный ряд в памяти и на диске. Метрика `http_requests_total{method, code}` даёт пару десятков рядов, а с меткой `user_id` — миллионы. Правила:

- метка принимает ограниченное, заранее известное множество значений;
- идентификаторы пользователей, заказов, полные URL — в логи и трассы, а не в метки;
- оценивайте число рядов как произведение числа значений каждой метки.

## Логи и корреляция

Идентификатор трассы (`trace_id`) в каждой записи позволяет перейти от лога к трассе и обратно. Вторая связь — одинаковые метки у метрик и логов (`service`, `env`, `instance`).

## Лучшие практики

- Начинайте с RED для каждого сервиса и USE для узлов.
- Называйте метрики по конвенции: `<что>_<единица>_total`, секунды и байты — в базовых единицах.
- Проверяйте эндпоинты `promtool check metrics`.
- Логи — JSON в stdout, а доставкой занимается платформа.
- Три сигнала не противоречат друг другу: стройте дашборд от метрик к логам.

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [Трек Observability](../../overview.ru.md)

## Источники

- [Google SRE Book: Monitoring Distributed Systems](https://sre.google/sre-book/monitoring-distributed-systems/)
- [Prometheus: Metric and label naming](https://prometheus.io/docs/practices/naming/)
- [Prometheus: Instrumentation practices](https://prometheus.io/docs/practices/instrumentation/)
- [The RED Method (Grafana)](https://grafana.com/blog/the-red-method-how-to-instrument-your-services/)
