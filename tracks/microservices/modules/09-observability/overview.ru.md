---
title: "Наблюдаемость"
lang: ru
track: microservices
kind: module
doc: overview
slug: 09-observability
part: 2
levels: [1, 2, 3, 4]
tags: [observability, logging, metrics, tracing, correlation-id, slo, health-check]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Наблюдаемость

🌐 **Русский** · [English](overview.en.md)

## Коротко

В монолите сбой ищут в одном логе. В микросервисах один запрос проходит через десяток процессов, и без инструментов причину не найти. Наблюдаемость строится на трёх сигналах: логи с общим идентификатором запроса, метрики с перцентилями и распределённая трассировка. Поверх них работают проверки здоровья и оповещения по целям уровня сервиса (SLO).

## Ключевые идеи

- Три сигнала: логи (что произошло), метрики (сколько и как быстро), трассировки (где потрачено время).
- Correlation id связывает логи разных сервисов одного запроса.
- Среднее скрывает медленный хвост: смотрят перцентили (p95, p99).
- Трассировка — дерево спанов с родительскими связями; видно, какой вызов медленный.
- Health check: liveness (жив ли процесс) и readiness (готов ли принимать запросы).
- SLI измеряет качество, SLO задаёт цель, оповещения строят по сгоранию бюджета ошибок.
- Структурные логи (JSON) удобнее для поиска, чем строки.

## Минимальный пример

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

## Когда применять, а когда нет

- ✅ Запрос проходит через несколько сервисов: нужен общий идентификатор и трассировка.
- ✅ Нужно знать, укладывается ли сервис в обещанное качество: SLO.
- ❌ Не собирать «всё подряд»: стоимость хранения и шум в оповещениях.
- ❌ Не оповещать по каждой ошибке: оповещать по симптомам для пользователя.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | correlation id, метрики и перцентили, трассировка на моделях |
| [2. Продвинутая](advanced.ru.md) | структурные логи, RED/USE, SLO и бюджет ошибок, health checks, семплирование |
| [3. Экспертная](expert.ru.md) | подвохи кардинальности, стоимость, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: событийная архитектура](../08-event-driven/overview.ru.md)
- Следующий модуль: [10 · Безопасность](../10-security/overview.ru.md)
- [Модуль «Наблюдаемость»](../../../observability/overview.ru.md)
- [Устойчивость](../06-resilience/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
