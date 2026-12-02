---
title: "Антипаттерны"
lang: ru
track: software-design
kind: module
doc: overview
slug: 12-anti-patterns
part: 3
levels: [1, 2, 3, 4]
tags: [anti-pattern,god-object,anemic-model,service-locator,golden-hammer,over-engineering,inheritance,exception-handling]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Антипаттерны

🌐 **Русский** · [English](overview.en.md)

> Типичные «решения», которые выглядят разумно, но вредят: божественный объект, анемичная модель, Service Locator, «золотой молоток», избыточное проектирование.

## Коротко

**Антипаттерн** (anti-pattern) — часто повторяющееся решение, которое кажется полезным, но на практике приводит к проблемам; у него есть описанная причина вреда и способ исправления. Термин популяризовала книга «AntiPatterns» (1998). В отличие от [запаха кода](../08-code-smells-and-refactoring/overview.ru.md) (симптома в конкретном месте), антипаттерн — целая повторяющаяся конструкция: **божественный объект** (God Object), **анемичная модель** (anemic domain model), **Service Locator** ([модуль 07](../07-dependency-injection/overview.ru.md)), **золотой молоток** (golden hammer), **избыточное проектирование** (over-engineering), **наследование ради повторного использования кода**, **проглоченные исключения**. Знать их нужно, чтобы замечать на ревью и рефакторить ([08](../08-code-smells-and-refactoring/overview.ru.md)).

## Ключевые идеи

- **Антипаттерн правдоподобен:** его выбирают из лучших побуждений, поэтому он живуч.
- **Божественный объект** собирает много обязанностей и нарушает [SRP](../01-solid/overview.ru.md).
- **Анемичная модель** отделяет данные от правил, и инварианты можно обойти ([DDD](../11-domain-driven-design/overview.ru.md)).
- **Наследование ради кода** тянет в класс чужие операции; композиция безопаснее.
- **Проглоченное исключение** превращает сбой в «тихое» неверное значение.
- **Золотой молоток и избыточность** — это решение, которое сложнее задачи.
- **Лекарство — рефакторинг малыми шагами,** а не переписывание.

## Минимальный пример

Анемичная модель позволяет обойти правило; богатая защищает инвариант сама:

```python
# Anti-pattern: a bag of data, rules live in a service and can be bypassed
class AnemicAccount:
    def __init__(self, balance): self.balance = balance

# Better: the object guards its own invariant
class Account:
    def __init__(self, balance): self._balance = balance
    @property
    def balance(self): return self._balance
    def withdraw(self, amount):
        if amount > self._balance:
            raise ValueError("insufficient funds")
        self._balance -= amount

a = AnemicAccount(10)
a.balance -= 50                                   # nothing stops this
print(f"anemic balance after bypass: {a.balance}")
rich = Account(10)
try:
    rich.withdraw(50)
except ValueError as e:
    print(f"rich account: {e}, balance {rich.balance}")
```

```text
anemic balance after bypass: -40
rich account: insufficient funds, balance 10
```

Все примеры запускались на C# (.NET 11) и Python 3.15. Подробности — в [базовой теории](basics.ru.md).

## Когда применять и когда нет

| Ситуация | Что делать |
|---|---|
| На ревью видна знакомая конструкция | назвать антипаттерн и предложить исправление |
| Класс растёт и всё знает о системе | делить по причинам изменения |
| Логика в службах, а сущности — мешки данных | переносить правила к данным |
| Пара строк «на всякий случай» превратилась в фреймворк | упрощать до нужного |
| Единичный случай, не повторяется | не клеить ярлык «антипаттерн» |

- ❌ Не воспринимайте список как запрет: у каждого антипаттерна есть редкие оправданные случаи.
- ❌ Не переписывайте всё сразу: исправляйте по шагам с тестами.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | божественный объект, анемичная модель, наследование ради кода, проглоченные исключения |
| [2. Продвинутая теория](advanced.ru.md) | Service Locator, золотой молоток, избыточное проектирование, Singleton, как исправлять |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn software-design 12-anti-patterns level 5` |
| 6. Тесты | пока не созданы — `/learn software-design 12-anti-patterns level 6` |

## Связанные материалы

- Пререквизиты: [08 · Запахи кода и рефакторинг](../08-code-smells-and-refactoring/overview.ru.md), [01 · SOLID](../01-solid/overview.ru.md), [11 · DDD](../11-domain-driven-design/overview.ru.md)
- Аналоги: [07 · Внедрение зависимостей](../07-dependency-injection/overview.ru.md) (Service Locator)
- Дальше: [13 · Паттерны и идиомы языков](../13-patterns-and-language-idioms/overview.ru.md)
