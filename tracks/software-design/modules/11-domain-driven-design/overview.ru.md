---
title: "Предметно-ориентированное проектирование"
lang: ru
track: software-design
kind: module
doc: overview
slug: 11-domain-driven-design
part: 3
levels: [1, 2, 3, 4]
tags: [ddd,domain-driven-design,entity,value-object,aggregate,domain-event,bounded-context,ubiquitous-language]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Предметно-ориентированное проектирование

🌐 **Русский** · [English](overview.en.md)

> Подход к сложным предметным областям: единый язык с экспертами, ограниченные контексты и строительные блоки модели — сущности, объекты-значения, агрегаты, доменные события.

## Коротко

**Предметно-ориентированное проектирование** (domain-driven design, DDD, Эрик Эванс, 2003) строит программу вокруг модели предметной области, согласованной с экспертами. Оно делится на две части. **Стратегическое**: единый язык (ubiquitous language), поддомены и **ограниченные контексты** (bounded contexts) — границы, внутри которых термины однозначны. **Тактическое** — строительные блоки модели: **сущность** (есть идентичность), **объект-значение** (определяется значениями), **агрегат** (группа объектов с единой точкой входа и инвариантами), **доменная служба**, **репозиторий** и **доменное событие**. DDD окупается там, где сложна логика, а не техника; для простого CRUD он избыточен. Тактические блоки реализуют [паттерны доступа к данным](../09-data-access-patterns/overview.ru.md) и [архитектурные шаблоны](../10-architectural-patterns/overview.ru.md).

## Ключевые идеи

- **Единый язык**: слова в разговоре с экспертами, в тестах и в коде совпадают.
- **Ограниченный контекст**: одно слово («продукт») значит разное в продажах и доставке; у каждого контекста своя модель.
- **Сущность определяется идентичностью**, объект-значение — значениями и неизменяем.
- **Агрегат защищает инвариант**: изменения идут только через корень агрегата.
- **Ссылаются на другие агрегаты по идентификатору**, а одна транзакция меняет один агрегат.
- **Доменные события фиксируют факты** и связывают агрегаты и контексты.
- **DDD нужен для сложной логики**: для простого CRUD это лишний груз.

## Минимальный пример

Объект-значение сравнивается по значениям, сущность — по идентичности:

```python
from dataclasses import dataclass
from uuid import UUID, uuid4


@dataclass(frozen=True)                          # value object: no identity, equality by value, immutable
class Money:
    amount: float
    currency: str

    def add(self, other: "Money") -> "Money":
        if other.currency != self.currency:
            raise ValueError("different currencies")
        return Money(self.amount + other.amount, self.currency)


class Customer:                                  # entity: identity matters, state may change over time
    def __init__(self, id: UUID, name: str) -> None:
        self.id, self.name = id, name

    def __eq__(self, other) -> bool:             # equality by identity
        return isinstance(other, Customer) and other.id == self.id

    def __hash__(self) -> int:
        return hash(self.id)


print(Money(5, "EUR") == Money(5, "EUR"))        # two different objects, equal values

id = uuid4()
before = Customer(id, "Ann")
after = Customer(id, "Ann Smith")                # the same customer, renamed
print(f"same customer: {before == after}")
print(f"different customers: {Customer(uuid4(), 'Ann') != before}")
```

```text
True
same customer: True
different customers: True
```

Все примеры запускались на C# (.NET 11) и Python 3.15. Подробности — в [базовой теории](basics.ru.md).

## Когда применять и когда нет

| Ситуация | Подход |
|---|---|
| Сложные бизнес-правила, много терминов | DDD |
| Эксперты и разработчики говорят на разных языках | единый язык |
| Разные части системы по-разному понимают одно понятие | ограниченные контексты |
| Простой CRUD, мало правил | без DDD |
| Техническая сложность (производительность, интеграции) без сложной логики | другие подходы |

- ❌ Не применяйте DDD ради терминологии: без сложной логики он только добавляет слои.
- ❌ Не стройте «одну модель на всё»: она развалится на противоречиях.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | сущности, объекты-значения, агрегаты, события, контексты с кодом на C# и Python |
| [2. Продвинутая теория](advanced.ru.md) | границы агрегатов, согласованность, карта контекстов, поддомены, доменные службы |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи (равенство, хеш), вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn software-design 11-domain-driven-design level 5` |
| 6. Тесты | пока не созданы — `/learn software-design 11-domain-driven-design level 6` |

## Связанные материалы

- Пререквизиты: [09 · Паттерны доступа к данным](../09-data-access-patterns/overview.ru.md), [10 · Архитектурные шаблоны](../10-architectural-patterns/overview.ru.md)
- Дальше: [12 · Антипаттерны](../12-anti-patterns/overview.ru.md)
- В проектировании систем: [Event sourcing и CQRS](../../../system-design/modules/13-event-sourcing-and-cqrs/overview.ru.md), [Стили архитектуры](../../../system-design/modules/11-architecture-styles/overview.ru.md)
- В C#: [Архитектура приложений](../../../csharp/modules/21-architecture/overview.ru.md)
- В EF Core: [Паттерны и архитектура](../../../entity-framework-core/modules/17-patterns-and-architecture/overview.ru.md) — агрегаты DDD и EF Core
