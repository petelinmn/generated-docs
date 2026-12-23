---
title: "Наблюдаемость: базовая теория"
lang: ru
track: microservices
kind: module
doc: basics
slug: 09-observability
part: 2
tags: [observability, logging, metrics, tracing, correlation-id, slo, health-check]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Наблюдаемость: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [Обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Когда запрос оформления заказа проходит через шлюз, заказы, склад и оплату ([05 · Шлюз и обнаружение сервисов](../05-gateway-and-discovery/overview.ru.md)), а где-то возникает задержка или ошибка ([06 · Устойчивость](../06-resilience/overview.ru.md)), вопрос «где сломалось?» требует инструментов. К концу модуля читатель умеет:

- связывать записи логов разных сервисов одним идентификатором;
- читать метрики через перцентили, а не среднее;
- читать дерево трассировки и находить медленный вызов;
- различать liveness и readiness и понимать, что такое SLO.

Из прошлых модулей нужны границы сервисов ([02 · Декомпозиция](../02-decomposition/overview.ru.md)), вызовы между ними ([03 · Взаимодействие сервисов](../03-communication/overview.ru.md)) и устойчивость к сбоям ([06 · Устойчивость](../06-resilience/overview.ru.md)).

## Три сигнала

Аналогия: врач смотрит на пациента. Лог — история болезни («в 10:05 жалоба на боль»), метрика — показатели («пульс 80, температура 37»), трассировка — путь анализа через отделения. Один сигнал не даёт полной картины.

| Сигнал | Отвечает на вопрос | Пример |
|---|---|---|
| лог | что именно произошло | «charge started» |
| метрика | сколько и как быстро | p99 = 1165 мс |
| трассировка | где потрачено время | `payment.charge` 210 мс |

```mermaid
flowchart LR
    R[Запрос] --> GW[Шлюз] --> O[Заказы] --> S[Склад]
    O --> P[Оплата]
    GW -. correlation id .-> O
    O -. correlation id .-> P
```

## Correlation id

В монолите все логи одного запроса в одном файле подряд. В микросервисах записи разных сервисов перемешаны. **Correlation id** — идентификатор, который создаётся на входе и передаётся в каждый вызов (обычно заголовком); каждая запись лога его содержит.

```python
# Correlation id: one id travels through all services so logs can be joined.
logs = []

def log(service, cid, msg):
    logs.append((service, cid, msg))

def payment(cid):
    log("payment", cid, "charge started")

def orders(cid):
    log("orders", cid, "order received")
    payment(cid)                          # the id is passed along with the call
    log("orders", cid, "order done")

orders("req-1")
orders("req-2")
print("all logs   :", len(logs))
print("for req-1  :")
for s, c, m in logs:
    if c == "req-1":
        print(f"  {s:8} {m}")
```

Вывод:

```text
all logs   : 6
for req-1  :
  orders   order received
  payment  charge started
  orders   order done
```

### Разбор

- Две заявки (`req-1`, `req-2`) дали шесть записей, перемешанных между сервисами.
- Фильтр по `req-1` показывает всю историю одного запроса: `order received → charge started → order done`, включая запись сервиса оплаты.
- Это работает, потому что `orders` передал `cid` в `payment`. Если не передать, записи оплаты потеряются для этого запроса: именно передача идентификатора — главное правило.

## Метрики и перцентили

**Метрика** — число, меняющееся во времени: количество запросов, доля ошибок, длительность. Для длительности среднее вводит в заблуждение: небольшая доля очень медленных запросов почти не меняет среднее, но реальные пользователи страдают.

```python
# Metrics and percentiles: the average hides the slow tail.
import random
random.seed(7)
lat = [random.uniform(20, 60) for _ in range(980)] + [random.uniform(900, 1500) for _ in range(20)]
lat.sort()

def pct(p):
    return lat[int(len(lat) * p / 100) - 1]

print(f"avg  = {sum(lat) / len(lat):6.1f} ms")
print(f"p50  = {pct(50):6.1f} ms")
print(f"p99  = {pct(99):6.1f} ms")
```

Вывод:

```text
avg  =   61.4 ms
p50  =   39.0 ms
p99  = 1165.2 ms
```

### Разбор

- Из 1000 запросов 20 (2 %) очень медленные (0,9–1,5 с), остальные быстрые (20–60 мс).
- Среднее 61,4 мс выглядит приемлемо, медиана (p50) 39 мс — ещё лучше.
- p99 = 1165 мс показывает хвост: один из ста запросов ждёт больше секунды. **Перцентиль** pN — значение, не превышаемое N % запросов.
- p95 в этой выборке равно 58,8 мс и хвоста не показывает: доля медленных (2 %) меньше 5 %. Какой перцентиль смотреть, зависит от ожиданий пользователей; для критичных путей берут p99.

## Распределённая трассировка

**Трассировка** (distributed tracing) записывает путь одного запроса. Единица — **спан** (span): одна операция с названием, началом и длительностью. Спаны образуют дерево: у каждого есть родитель.

```python
# Distributed trace: spans with parent links show where the time went.
import itertools
spans = []
ids = itertools.count(1)

def span(trace, parent, name, start, dur):
    sid = next(ids)
    spans.append(dict(trace=trace, id=sid, parent=parent, name=name, start=start, dur=dur))
    return sid

root = span("t1", None, "POST /orders", 0, 300)
o = span("t1", root, "orders.create", 5, 280)
span("t1", o, "stock.reserve", 10, 40)
span("t1", o, "payment.charge", 60, 210)

def show(parent=None, depth=0):
    for s in spans:
        if s["parent"] == parent:
            print(f"{'  ' * depth}{s['name']:<20} {s['dur']:>4} ms")
            show(s["id"], depth + 1)

show()
slow = max((s for s in spans if s["name"] not in ("POST /orders", "orders.create")), key=lambda s: s["dur"])
print("slowest leaf:", slow["name"])
```

Вывод:

```text
POST /orders          300 ms
  orders.create         280 ms
    stock.reserve          40 ms
    payment.charge        210 ms
slowest leaf: payment.charge
```

### Разбор

- Корневой спан `POST /orders` занял 300 мс. Внутри него `orders.create` — 280 мс.
- Дочерние: `stock.reserve` 40 мс и `payment.charge` 210 мс. Наибольший вклад даёт оплата (`slowest leaf: payment.charge`).
- Без трассировки пришлось бы сопоставлять логи вручную. Дерево сразу показывает, куда ушло время и какой сервис оптимизировать.

## Проверки здоровья

Платформа должна знать состояние процесса.

- **Liveness**: процесс жив и не завис. При провале его перезапускают.
- **Readiness**: процесс готов принимать запросы (прогрел кэш, подключился к базе). При провале ему перестают направлять трафик, но не перезапускают.

Путать их опасно: если liveness проверяет внешнюю базу, при её сбое платформа начнёт перезапускать все экземпляры, усугубляя проблему.

## SLO

**SLI** (service level indicator) — измеряемый показатель качества (доля успешных запросов, p99). **SLO** (objective) — цель для него, например «99,9 % запросов успешны за 30 дней». Допустимая доля ошибок (0,1 %) называется **бюджетом ошибок**. Пока бюджет не исчерпан, команда выпускает новое; при исчерпании — стабилизирует.

## Когда использовать

| Ситуация | Что нужно |
|---|---|
| запрос идёт через несколько сервисов | correlation id и трассировка |
| «в среднем всё хорошо, но жалуются» | перцентили |
| процесс завис, но порт открыт | liveness |
| сервис стартует долго | readiness |
| нужны осмысленные оповещения | SLO и бюджет ошибок |

Сравнение подходов:

| Критерий | Только логи | Логи и метрики | Три сигнала |
|---|---|---|---|
| что произошло | да | да | да |
| тренды и пороги | нет | да | да |
| где потеряно время в цепочке | трудно | трудно | да (трассировка) |
| стоимость | низкая | средняя | выше |

Инструментарий и стек — в [треке наблюдаемости](../../../observability/overview.ru.md).

## Попробуйте сами

1. Что останется в логах `req-1`, если `orders` не передаст `cid` в `payment`?
2. Почему p95 в модели метрик не показал медленный хвост?
3. Какой спан в дереве трассировки стоит оптимизировать первым и почему?

<details><summary>Ответы</summary>

1. Только записи `orders`: записи оплаты окажутся без идентификатора и не попадут в фильтр.
2. Медленных запросов 2 %, а p95 игнорирует верхние 5 %; хвост виден лишь с p99.
3. `payment.charge` (210 мс из 300): он даёт наибольший вклад во время ответа.

</details>

## Типичные ошибки новичков

- ❌ Не передавать correlation id между сервисами.
- ❌ Смотреть только среднее время ответа.
- ❌ Оповещать по каждой ошибке, а не по симптомам.
- ❌ Проверять в liveness внешние зависимости.
- ❌ Логировать пароли и персональные данные.

## Итоги

- Три сигнала: логи, метрики, трассировки.
- Correlation id связывает записи одного запроса в разных сервисах.
- Среднее скрывает хвост: смотрят перцентили.
- Трассировка — дерево спанов; видно медленный вызов.
- Liveness и readiness различаются; цели качества задают SLO.

**Дальше:** как защитить такую систему — аутентификация, авторизация и доверие между сервисами — в модуле 10 · Безопасность.

## Связанные материалы

- [Предыдущий модуль: событийная архитектура](../08-event-driven/overview.ru.md)
- Следующий модуль: 10 · Безопасность
- [Модуль «Наблюдаемость»](../../../observability/overview.ru.md)
- [Устойчивость](../06-resilience/overview.ru.md)

## Источники

- [OpenTelemetry. Observability primer](https://opentelemetry.io/docs/concepts/observability-primer/)
- [OpenTelemetry. Traces](https://opentelemetry.io/docs/concepts/signals/traces/)
- [Google SRE Book. Service Level Objectives](https://sre.google/sre-book/service-level-objectives/)
- [Microsoft. Health Endpoint Monitoring pattern](https://learn.microsoft.com/azure/architecture/patterns/health-endpoint-monitoring)
