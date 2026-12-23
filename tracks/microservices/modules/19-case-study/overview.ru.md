---
title: "Разбор целой системы"
lang: ru
track: microservices
kind: module
doc: overview
slug: 19-case-study
part: 3
levels: [1, 2, 3, 4]
tags: [case-study, architecture, saga, outbox, idempotency, modular-monolith]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Разбор целой системы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Итоговый модуль собирает паттерны трека в одну систему интернет-магазина: границы по возможностям, шлюз, сага с компенсациями, идемпотентность, outbox, проекция для чтения, сквозной идентификатор запроса. Затем показывает порядок введения паттернов и эвристику выбора: когда достаточно модульного монолита, когда нужна платформа, а когда оправданы микросервисы.

## Ключевые идеи

- Паттерны работают вместе: каждый закрывает риск, который создаёт другой.
- Начинают с границ по бизнес-возможностям, а не с технологий.
- Операция через несколько сервисов — это сага с компенсациями и идемпотентными шагами.
- События публикуют через outbox; чтение строят проекциями.
- Сквозной идентификатор запроса и метрики делают систему понятной.
- Паттерны вводят по мере нужды, а не все сразу.
- Эвристика выбора: сначала монолит с модулями, платформа, затем извлечение сервисов.

## Минимальный пример

```python
# End to end: gateway -> orders saga (stock, payment) with idempotency key, outbox events and a read model.
import itertools

stock = {"book": 3}
payments, orders, outbox, seen_keys, logs = {}, {}, [], {}, []
order_ids = itertools.count(1)
CARD_OK = True

def log(cid, msg): logs.append(f"[{cid}] {msg}")

def reserve(sku, cid):
    if stock[sku] <= 0:
        raise RuntimeError("out of stock")
    stock[sku] -= 1; log(cid, "stock reserved")

def release(sku, cid):
    stock[sku] += 1; log(cid, "stock released (compensation)")

def charge(oid, cid):
    if not CARD_OK:
        raise RuntimeError("card declined")
    payments[oid] = "paid"; log(cid, "payment taken")

def place_order(sku, idem_key):
    if idem_key in seen_keys:                          # idempotency: a retry returns the first result
        return seen_keys[idem_key]
    oid = next(order_ids)
    cid = f"req-{oid}"                                  # correlation id, passed to every step
    try:
        reserve(sku, cid)
        try:
            charge(oid, cid)
        except RuntimeError:
            release(sku, cid)                          # saga compensation
            raise
        orders[oid] = "confirmed"
        outbox.append({"event": "OrderConfirmed", "order": oid})   # same unit of work as the state change
        result = f"order {oid} confirmed"
    except RuntimeError as e:
        orders[oid] = "rejected"
        result = f"order {oid} rejected: {e}"
    seen_keys[idem_key] = result
    return result

print(place_order("book", "k1"))
print(place_order("book", "k1"), "(retry, same key)")
CARD_OK = False
print(place_order("book", "k2"))
CARD_OK = True
print(place_order("book", "k3"))
print(place_order("book", "k4"))
print(place_order("book", "k5"))
print("stock:", stock, "| orders:", orders)
read_model = {}                                        # projection built from the outbox events
for e in outbox:
    read_model[e["order"]] = "confirmed"
print("events published:", len(outbox), "| read model:", read_model)
print("log lines for req-2 (the declined one):")
print("\n".join("  " + l for l in logs if l.startswith("[req-2]")))
```

Вывод:

```text
order 1 confirmed
order 1 confirmed (retry, same key)
order 2 rejected: card declined
order 3 confirmed
order 4 confirmed
order 5 rejected: out of stock
stock: {'book': 0} | orders: {1: 'confirmed', 2: 'rejected', 3: 'confirmed', 4: 'confirmed', 5: 'rejected'}
events published: 3 | read model: {1: 'confirmed', 3: 'confirmed', 4: 'confirmed'}
log lines for req-2 (the declined one):
  [req-2] stock reserved
  [req-2] stock released (compensation)
```

## Когда применять, а когда нет

- ✅ Оценивать целую систему по рискам и паттернам, которые их закрывают.
- ✅ Вводить паттерны по порядку зрелости команды и платформы.
- ❌ Не копировать архитектуру крупной компании: её проблемы — не ваши.
- ❌ Не вводить паттерны без риска, который они закрывают.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | сквозная модель заказа, порядок введения паттернов, эвристика выбора |
| [2. Продвинутая](advanced.ru.md) | карта «риск → паттерн → модуль», этапы зрелости |
| [3. Экспертная](expert.ru.md) | решения и компромиссы целиком, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: несколько регионов и стоимость](../18-multi-region-and-cost/overview.ru.md)
- [Обзор трека](../../../microservices/overview.ru.md)
- [System design: архитектурные стили](../../../system-design/modules/11-architecture-styles/overview.ru.md)
- [Распределённые системы](../../../distributed-systems/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
