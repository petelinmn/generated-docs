---
title: "Событийно-ориентированная архитектура"
lang: ru
track: microservices
kind: module
doc: overview
slug: 08-event-driven
part: 2
levels: [1, 2, 3, 4]
tags: [event-sourcing, cqrs, projection, event-driven, upcasting, snapshot]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Событийно-ориентированная архитектура

🌐 **Русский** · [English](overview.en.md)

## Коротко

Событие — факт, который уже произошёл. Система на событиях хранит и передаёт факты, а не только текущее состояние. Event sourcing записывает изменения как неизменяемый журнал событий, а состояние получает свёрткой журнала. CQRS разделяет модель записи и модель чтения: чтение строится проекциями из событий. Платой за гибкость становятся итоговая согласованность и работа с версиями событий.

## Ключевые идеи

- Событие — неизменяемый факт в прошедшем времени (OrderPaid), а команда — просьба что-то сделать.
- Event sourcing: состояние — это свёртка журнала событий; журнал только дополняется.
- Из журнала можно получить состояние на любой момент и перестроить любые представления.
- CQRS: запись и чтение — разные модели; чтение строят проекции событий.
- Проекция одноразова: её можно удалить и перестроить из журнала.
- События живут годами, поэтому нужна эволюция схем (upcasting).
- Event sourcing и CQRS — сложные паттерны: применять там, где нужна история и разные модели чтения.

## Минимальный пример

```python
# Event sourcing: state is a fold over an append-only event log.
events = []

def append(kind, **data):
    events.append({"seq": len(events) + 1, "kind": kind, **data})

def apply(state, e):
    if e["kind"] == "OrderPlaced":
        return {"status": "placed", "items": dict(e["items"])}
    if e["kind"] == "ItemAdded":
        items = dict(state["items"])
        items[e["sku"]] = items.get(e["sku"], 0) + e["qty"]
        return {**state, "items": items}
    if e["kind"] == "OrderPaid":
        return {**state, "status": "paid"}
    return state

def replay(upto=None):
    state = {}
    for e in events[:upto]:
        state = apply(state, e)
    return state

append("OrderPlaced", items={"book": 1})
append("ItemAdded", sku="pen", qty=2)
append("OrderPaid")
print("now      :", replay())
print("after 2  :", replay(2))
print("log size :", len(events))
```

Вывод:

```text
now      : {'status': 'paid', 'items': {'book': 1, 'pen': 2}}
after 2  : {'status': 'placed', 'items': {'book': 1, 'pen': 2}}
log size : 3
```

## Когда применять, а когда нет

- ✅ Нужна полная история изменений и аудит (платежи, заказы).
- ✅ Чтение и запись сильно различаются по нагрузке и форме данных.
- ❌ Простой справочник без истории: хватит обычной таблицы.
- ❌ Команда не готова к итоговой согласованности: чтение отстаёт от записи.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | событие и команда, event sourcing, CQRS-проекция на моделях |
| [2. Продвинутая](advanced.ru.md) | снимки, версии событий, идемпотентные проекции, типы событий |
| [3. Экспертная](expert.ru.md) | подвохи, GDPR и удаление, перестройка, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: саги и согласованность](../07-sagas-and-consistency/overview.ru.md)
- Следующий модуль: [09 · Наблюдаемость](../09-observability/overview.ru.md)
- [Kafka](../../../kafka/overview.ru.md)
- [Архитектурные стили в system design](../../../system-design/modules/11-architecture-styles/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
