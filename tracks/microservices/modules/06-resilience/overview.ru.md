---
title: "Устойчивость"
lang: ru
track: microservices
kind: module
doc: overview
slug: 06-resilience
part: 2
levels: [1, 2, 3, 4]
tags: [resilience, timeout, retry, circuit-breaker, bulkhead, fallback, backoff]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Устойчивость

🌐 **Русский** · [English](overview.en.md)

## Коротко

В распределённой системе вызов может не удаться, зависнуть или ответить медленно, и это норма. Паттерны устойчивости ограничивают ущерб: таймаут не даёт ждать вечно, повтор лечит случайные сбои, circuit breaker перестаёт бить по упавшей зависимости, bulkhead изолирует ресурсы, fallback возвращает запасной ответ. Неправильно применённые, они усугубляют сбой: повторы без ограничений устраивают шторм.

## Ключевые идеи

- Таймаут обязателен для любого вызова по сети: без него медленная зависимость исчерпывает ресурсы вызывающего.
- Повтор лечит кратковременные сбои, но умножает нагрузку на упавший сервис: нужны предел, экспоненциальная задержка и jitter.
- Circuit breaker размыкается после серии отказов и мгновенно отказывает, давая зависимости восстановиться.
- Bulkhead выделяет каждой зависимости собственный пул ресурсов: медленная не съедает всё.
- Fallback — запасной ответ (кэш, значение по умолчанию, упрощённый режим) вместо ошибки.
- Повторять можно только идемпотентные операции.
- Паттерны работают вместе: таймаут, повтор, breaker, bulkhead и fallback в нужном порядке.

## Минимальный пример

```python
import random

def call_with_retries(p_fail, retries, rnd):
    for attempt in range(1 + retries):
        if rnd.random() >= p_fail:
            return True, attempt + 1
    return False, 1 + retries

rnd = random.Random(1)
for retries in (0, 1, 3):
    results = [call_with_retries(0.3, retries, rnd) for _ in range(10_000)]
    ok = sum(r[0] for r in results) / len(results)
    attempts = sum(r[1] for r in results) / len(results)
    print(f"retries={retries}: success {ok:.1%}, attempts per request {attempts:.2f}")

# When the dependency is completely down, retries only multiply the load.
rnd = random.Random(1)
total = sum(call_with_retries(1.0, 3, rnd)[1] for _ in range(1000))
print("dependency down, 1000 requests with 3 retries ->", total, "calls hit the dependency")
```

Вывод:

```text
retries=0: success 69.8%, attempts per request 1.00
retries=1: success 91.1%, attempts per request 1.30
retries=3: success 99.2%, attempts per request 1.42
dependency down, 1000 requests with 3 retries -> 4000 calls hit the dependency
```

## Когда применять, а когда нет

- ✅ Каждый сетевой вызов: таймаут обязателен, остальное — по ситуации.
- ✅ Повторы для идемпотентных операций и коротких сбоев.
- ✅ Circuit breaker, когда зависимость может падать на минуты.
- ❌ Повторы неидемпотентных операций без ключа идемпотентности.
- ❌ Бесконечные повторы без задержки.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | таймаут, повтор, circuit breaker, bulkhead на моделях |
| [2. Продвинутая](advanced.ru.md) | порядок паттернов, ограничение нагрузки, fallback, бюджет повторов |
| [3. Экспертная](expert.ru.md) | шторм повторов, метастабильные сбои, подвохи, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: шлюз и обнаружение сервисов](../05-gateway-and-discovery/overview.ru.md)
- Следующий модуль: 07 · Саги и согласованность
- [Надёжность в system design](../../../system-design/modules/09-reliability-patterns/overview.ru.md)
- [Обнаружение сбоев](../../../distributed-systems/modules/04-failure-detection/overview.ru.md)
- [Коммуникация: таймауты и повторы](../../../distributed-systems/modules/03-communication/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
