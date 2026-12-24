---
title: "Саги и согласованность"
lang: ru
track: microservices
kind: module
doc: overview
slug: 07-sagas-and-consistency
part: 2
levels: [1, 2, 3, 4]
tags: [saga, outbox, inbox, compensation, choreography, orchestration, idempotency]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Саги и согласованность

🌐 **Русский** · [English](overview.en.md)

## Коротко

Операция, которая меняет данные в нескольких сервисах, не может быть одной транзакцией. Сага разбивает её на локальные транзакции с компенсирующими действиями: при отказе шага выполненные шаги отменяются в обратном порядке. Хореография строит сагу на событиях без центра, оркестрация — на координаторе. Transactional outbox гарантирует, что событие не потеряется между записью в базу и публикацией; идемпотентные потребители гасят дубликаты.

## Ключевые идеи

- Сага — последовательность локальных транзакций; отказ шага запускает компенсации выполненных шагов.
- Компенсация — новое бизнес-действие (отмена, возврат), а не откат: промежуточные состояния видны.
- Хореография: сервисы реагируют на события друг друга; оркестрация: координатор управляет шагами.
- Двойная запись (база и брокер) теряет события; transactional outbox записывает событие в той же транзакции.
- Публикация из outbox даёт «не менее раза»: потребитель обязан быть идемпотентным (inbox).
- Двухфазный коммит между сервисами почти не применяют: он блокирует и плохо переносит сбои.
- Саги дают итоговую согласованность, а не изоляцию: нужны семантические защиты.

## Минимальный пример

```python
class SagaFailed(Exception): pass

def run_saga(steps, log):
    """steps: list of (name, action, compensation). On failure undo completed steps in reverse order."""
    done = []
    for name, action, compensate in steps:
        try:
            action()
            log.append(f"do   {name}")
            done.append((name, compensate))
        except Exception as e:
            log.append(f"FAIL {name}: {e}")
            for done_name, comp in reversed(done):
                comp()
                log.append(f"undo {done_name}")
            raise SagaFailed(name) from e
    return "completed"

state = {"stock": 5, "order": None, "paid": False}
def reserve():   state["stock"] -= 1
def release():   state["stock"] += 1
def create():    state["order"] = "created"
def cancel():    state["order"] = "cancelled"
def charge():    raise RuntimeError("card declined")
def refund():    state["paid"] = False

steps = [("reserve stock", reserve, release), ("create order", create, cancel), ("charge card", charge, refund)]
log = []
try:
    run_saga(steps, log)
except SagaFailed as e:
    print("saga failed at:", e)
print("\n".join(log))
print("final state:", state)
```

Вывод:

```text
saga failed at: charge card
do   reserve stock
do   create order
FAIL charge card: card declined
undo create order
undo reserve stock
final state: {'stock': 5, 'order': 'cancelled', 'paid': False}
```

## Когда применять, а когда нет

- ✅ Операция затрагивает несколько сервисов, и каждый шаг можно отменить действием.
- ✅ Нужно надёжно публиковать события после изменения данных: outbox.
- ❌ Если операция должна быть строго атомарной и изолированной: оставьте её в одном сервисе.
- ❌ Двухфазный коммит для обычных микросервисов: блокировки и зависимость от координатора.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | сага с компенсациями, outbox и идемпотентность на моделях |
| [2. Продвинутая](advanced.ru.md) | хореография и оркестрация, inbox, изоляция, зависшие саги |
| [3. Экспертная](expert.ru.md) | сбои компенсаций, семантические блокировки, подвохи, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: устойчивость](../06-resilience/overview.ru.md)
- Следующий модуль: [08 · Событийная архитектура](../08-event-driven/overview.ru.md)
- [Распределённые транзакции в system design](../../../system-design/modules/10-distributed-transactions/overview.ru.md)
- [Распределённые транзакции (теория)](../../../distributed-systems/modules/10-distributed-transactions/overview.ru.md)
- [Kafka](../../../kafka/overview.ru.md), [RabbitMQ](../../../rabbitmq/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
