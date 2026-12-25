---
title: "Наблюдаемость: продвинутая теория"
lang: ru
track: microservices
kind: module
doc: advanced
slug: 09-observability
part: 2
tags: [observability, logging, metrics, tracing, correlation-id, slo, health-check]
versions: "Python 3.13"
status: draft
updated: 2026-12-25
---

# Наблюдаемость: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [Обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовый уровень](basics.ru.md): три сигнала, correlation id, перцентили, спаны, health checks, SLO.

## Структурные логи

Запись в формате JSON с полями (`service`, `level`, `trace_id`, `msg`) легко искать и агрегировать; свободную строку приходится разбирать регулярными выражениями. Уровни (`INFO`, `ERROR`) помогают фильтровать, а персональные данные и секреты в логи не пишут.

## Методы RED и USE

| Метод | Для чего | Сигналы |
|---|---|---|
| RED | сервисы, обрабатывающие запросы | Rate (частота), Errors (ошибки), Duration (длительность) |
| USE | ресурсы (CPU, диск, очередь) | Utilization, Saturation, Errors |

Для каждого сервиса начинают с RED: частота запросов, доля ошибок, перцентили длительности.

## Контекст трассировки

Трассировка работает, если идентификатор трассы и родительского спана передаются в каждый вызов (стандарт W3C Trace Context: заголовок `traceparent`) и через сообщения брокера. Библиотеки OpenTelemetry делают это автоматически для распространённых клиентов.

## Семплирование

Хранить все трассы дорого. **Семплирование**: сохранять часть. Головное решает на входе (например, 1 %), хвостовое — после завершения трассы (сохранять все с ошибками и медленные). Хвостовое информативнее, но требует буферизации.

## SLO и оповещения

Оповещение на «CPU > 80 %» шумит. Лучше оповещать, когда бюджет ошибок сгорает слишком быстро (**burn rate**): например, за час израсходована заметная доля месячного бюджета. Так оповещение связано с влиянием на пользователя.

## Объединение гистограмм и скорость расхода бюджета

Экземпляры отдают не готовые перцентили, а гистограммы: корзины с одинаковыми границами складываются. Та же модель считает скорость расхода бюджета ошибок (burn rate) в двух окнах.

```python
# Percentiles of two instances: merge histograms, do not average percentiles.
BOUNDS = [0.05, 0.1, 0.25, 0.5, 1, 2.5]     # seconds

def histogram(values):
    counts = [0] * len(BOUNDS)
    for v in values:
        counts[next(i for i, b in enumerate(BOUNDS) if v <= b)] += 1
    return counts

def quantile(counts, q):
    need, running = q * sum(counts), 0
    for bound, count in zip(BOUNDS, counts):
        running += count
        if running >= need:
            return bound

fast = histogram([0.04] * 990)
slow = histogram([2.0] * 10)
merged = [a + b for a, b in zip(fast, slow)]
print("p99 fast:", quantile(fast, 0.99), " p99 slow:", quantile(slow, 0.99))
print("average of p99:", (quantile(fast, 0.99) + quantile(slow, 0.99)) / 2)
print("merged p99    :", quantile(merged, 0.99), " merged p99.9:", quantile(merged, 0.999))

# Burn rate: how fast the error budget is spent. Page only if both windows agree.
def burn_rate(errors, total, slo=0.999):
    return (errors / total) / (1 - slo)

def page(long_window, short_window, threshold=14.4):
    return burn_rate(*long_window) > threshold and burn_rate(*short_window) > threshold

print("ongoing outage :", page((2_000, 100_000), (200, 10_000)))
print("already over   :", page((2_000, 100_000), (5, 10_000)))
print("short blip     :", page((300, 100_000), (300, 10_000)))
```

Вывод:

```text
p99 fast: 0.05  p99 slow: 2.5
average of p99: 1.275
merged p99    : 0.05  merged p99.9: 2.5
ongoing outage : True
already over   : False
short blip     : False
```

Среднее двух p99 равно 1,275 с — такой задержки не было ни у одного запроса. По объединённой гистограмме p99 равен 0,05 с, а медленный экземпляр виден только на p99.9: 1 % всех запросов. Результат известен с точностью до границы корзины, поэтому границы ставят около порога SLO.

Burn rate 1 означает, что бюджет кончится ровно к концу периода SLO; 14,4 за час — что израсходовано 2 % месячного бюджета. Длинное окно отсекает короткие всплески, а короткое быстро снимает оповещение, когда авария закончилась: в модели срабатывает только продолжающийся сбой.

## Когда использовать

| Ситуация | Подход |
|---|---|
| поиск по логам тормозит | структурные JSON-логи |
| трасса рвётся на брокере | передавать контекст в заголовках сообщений |
| хранение трасс дорого | семплирование (хвостовое для ошибок) |
| оповещения шумят | оповещать по burn rate SLO |
| не подходит: метка с идентификатором пользователя в метриках | взрыв кардинальности |

## Попробуйте сами

1. Какие три показателя входят в RED?
2. Почему trace context нужно передавать в сообщениях брокера?
3. В чём преимущество хвостового семплирования?

<details><summary>Ответы</summary>

1. Rate, Errors, Duration.
2. Иначе трасса оборвётся на брокере: потребитель не узнает родительский спан.
3. Оно сохраняет трассы с ошибками и медленные, о которых решение известно только после завершения.

</details>

## Типичные ошибки

- ❌ Метки метрик с неограниченным числом значений.
- ❌ Трасса, оборванная на асинхронной границе.
- ❌ Оповещения без привязки к влиянию на пользователя.

## Связанные материалы

- [Предыдущий модуль: событийная архитектура](../08-event-driven/overview.ru.md)
- Следующий модуль: [10 · Безопасность](../10-security/overview.ru.md)
- [Модуль «Наблюдаемость»](../../../observability/overview.ru.md)
- [Устойчивость](../06-resilience/overview.ru.md)

## Источники

- [OpenTelemetry. Observability primer](https://opentelemetry.io/docs/concepts/observability-primer/)
- [OpenTelemetry. Traces](https://opentelemetry.io/docs/concepts/signals/traces/)
- [Google SRE Book. Service Level Objectives](https://sre.google/sre-book/service-level-objectives/)
- [Microsoft. Health Endpoint Monitoring pattern](https://learn.microsoft.com/azure/architecture/patterns/health-endpoint-monitoring)
