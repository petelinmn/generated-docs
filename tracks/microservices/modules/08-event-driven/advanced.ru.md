---
title: "Событийно-ориентированная архитектура: продвинутая теория"
lang: ru
track: microservices
kind: module
doc: advanced
slug: 08-event-driven
part: 2
tags: [event-sourcing, cqrs, projection, event-driven, upcasting, snapshot]
versions: "Python 3.13"
status: draft
updated: 2026-12-25
---

# Событийно-ориентированная архитектура: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [Обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовый уровень](basics.ru.md): событие, event sourcing, CQRS, проекция, upcasting.

## Снимки

Длинный журнал дорого сворачивать целиком. **Снимок** (snapshot) сохраняет состояние на момент события N; для получения текущего состояния берут последний снимок и применяют события после него. Снимок — оптимизация: его можно выбросить и пересчитать.

## Идемпотентные проекции

Проекция может получить событие дважды (повторная доставка, перезапуск до записи checkpoint). Чтобы повтор не искажал данные, позицию и результат записывают в одной транзакции, а обновления делают идемпотентными (по идентификатору события).

## Виды событий

| Вид | Что несёт | Пример |
|---|---|---|
| доменное событие | факт бизнеса, внутренняя форма | `OrderPaid` |
| интеграционное событие | контракт для других сервисов, стабильная схема | `OrderPaid v1` |
| событие-уведомление | только факт, детали запрашивают | `OrderPaid(id)` |
| событие с состоянием | все нужные данные | `OrderPaid(id, items, amount)` |

Внутренние доменные события не публикуют наружу как есть: отдельный интеграционный контракт позволяет менять внутреннюю модель ([03 · Взаимодействие сервисов](../03-communication/overview.ru.md)).

## Версии событий

Приёмы: upcasting при чтении, добавление необязательных полей, новая версия события рядом со старой. Переименование и удаление полей ломает потребителей: сначала добавляют, потом убирают после миграции всех потребителей.

## Перестройка проекций

Новая проекция создаётся прогоном журнала с начала. Для больших журналов это долго, поэтому строят новую проекцию рядом со старой и переключают чтение, когда она догонит.

## Проекция, переживающая повторы и старые версии

Модель чтения строится из журнала, в котором лежат события разных лет, а доставка может повторяться. Проекции нужны две вещи: позиция и преобразование старой формы при чтении (upcasting).

```python
# A projection that survives redelivery and reads old event versions.
def upcast(event):
    if event["version"] == 1:               # v1 had no currency
        event = {**event, "version": 2, "currency": "EUR"}
    return event

class Totals:
    def __init__(self):
        self.position, self.by_currency = 0, {}

    def apply(self, position, event):
        if position <= self.position:       # already applied
            return False
        event = upcast(event)
        total = self.by_currency.get(event["currency"], 0)
        self.by_currency[event["currency"]] = total + event["amount"]
        self.position = position            # saved together with the data
        return True

log = [
    {"version": 1, "amount": 100},
    {"version": 2, "amount": 50, "currency": "USD"},
    {"version": 2, "amount": 30, "currency": "EUR"},
]

view = Totals()
for position, event in [(1, log[0]), (2, log[1]), (2, log[1]), (3, log[2])]:
    print(position, "applied" if view.apply(position, event) else "skipped")
print("view   :", view.by_currency)

rebuilt = Totals()
for position, event in enumerate(log, start=1):
    rebuilt.apply(position, event)
print("rebuilt:", rebuilt.by_currency)
print("stored v1 event is unchanged:", log[0])
```

Вывод:

```text
1 applied
2 applied
2 skipped
3 applied
view   : {'EUR': 130, 'USD': 50}
rebuilt: {'EUR': 130, 'USD': 50}
stored v1 event is unchanged: {'version': 1, 'amount': 100}
```

Повтор позиции 2 пропущен, поэтому сумма не удвоилась. Событие первой версии получило валюту при чтении, а в журнале осталось прежним. Перестроенная с нуля модель совпала с накопленной — это и есть проверка, которую стоит держать в тестах: если они расходятся, проекция зависит от чего-то, кроме журнала.

Позиция сохраняется в той же транзакции, что и данные модели. Иначе падение между двумя записями даст пропуск или двойной учёт. Значение по умолчанию в upcaster (`EUR`) — это утверждение о прошлом: оно должно быть правдой для всех старых событий.

## Когда использовать

| Ситуация | Подход |
|---|---|
| журнал велик, свёртка долгая | снимки |
| проекция получает повторы | идемпотентность по идентификатору события и checkpoint |
| события уходят другим сервисам | отдельный интеграционный контракт |
| нужна новая проекция | перестроить рядом и переключить |
| не подходит: публикация внутренних событий наружу «как есть» | потребители привязываются к внутренней модели |

## Попробуйте сами

1. Зачем снимок, если журнал и так хранит всё?
2. Как сделать проекцию устойчивой к повторам?
3. Чем интеграционное событие отличается от доменного?

<details><summary>Ответы</summary>

1. Чтобы не сворачивать весь журнал при каждом чтении: берут последний снимок и добавляют события после него.
2. Записывать checkpoint и результат в одной транзакции и делать обновления идемпотентными по идентификатору события.
3. Интеграционное — стабильный контракт для других сервисов, доменное — внутренняя форма, которую можно менять.

</details>

## Типичные ошибки

- ❌ Публиковать внутренние события как публичный контракт.
- ❌ Снимок как единственный источник правды.
- ❌ Переименование полей события без миграции потребителей.

## Связанные материалы

- [Предыдущий модуль: саги и согласованность](../07-sagas-and-consistency/overview.ru.md)
- Следующий модуль: [09 · Наблюдаемость](../09-observability/overview.ru.md)
- [Kafka](../../../kafka/overview.ru.md)
- [Архитектурные стили в system design](../../../system-design/modules/11-architecture-styles/overview.ru.md)

## Источники

- [Microsoft. Event Sourcing pattern](https://learn.microsoft.com/azure/architecture/patterns/event-sourcing)
- [Microsoft. CQRS pattern](https://learn.microsoft.com/azure/architecture/patterns/cqrs)
- [Martin Fowler. Event Sourcing](https://martinfowler.com/eaaDev/EventSourcing.html)
- [Martin Fowler. CQRS](https://martinfowler.com/bliki/CQRS.html)
