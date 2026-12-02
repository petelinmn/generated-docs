---
title: "Запахи кода и рефакторинг"
lang: ru
track: software-design
kind: module
doc: overview
slug: 08-code-smells-and-refactoring
part: 2
levels: [1, 2, 3, 4]
tags: [code-smells,refactoring,characterization-test,extract-method,primitive-obsession,technical-debt]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Запахи кода и рефакторинг

🌐 **Русский** · [English](overview.en.md)

> Как распознать плохой дизайн по признакам («запахам кода») и безопасно исправить его маленькими шагами, не меняя поведения.

## Коротко

**Запах кода** (code smell) — поверхностный признак, что в дизайне, возможно, есть проблема: длинный метод, большой класс, переключатель по типу, одна и та же пара параметров повсюду. Запах — не ошибка, а повод посмотреть внимательнее. **Рефакторинг** — изменение структуры кода без изменения его наблюдаемого поведения, маленькими проверяемыми шагами. Главное условие безопасности — тесты, которые фиксируют текущее поведение (в старом коде — «характеризующие» тесты). Рефакторинг применяет принципы [SOLID](../01-solid/overview.ru.md) и [базовые принципы проектирования](../02-core-principles/overview.ru.md) к уже написанному коду.

## Ключевые идеи

- **Запах — гипотеза, а не приговор**: контекст решает, исправлять ли.
- **Рефакторинг не меняет поведение**: добавление функций и рефакторинг не смешивают в одном шаге.
- **Сначала тесты**: без них нельзя знать, что поведение сохранилось.
- **Маленькие шаги и частые коммиты**: каждый шаг проверяется и откатывается.
- **Названия приёмов** (Extract Method, Move Method, Introduce Parameter Object) — общий язык команды.
- **Паттерны — цель рефакторинга, а не его начало**: сначала устраняют запах, потом, если нужно, приходят к паттерну.
- **Технический долг растёт, если запахи копятся**: их исправляют по ходу работы.

## Минимальный пример

Длинная функция разделена на небольшие с понятными именами, результат не изменился:

```python
def receipt_before(items, member):               # a long function doing three things
    total = 0
    for name, price, qty in items:
        total += price * qty
    if member:
        total *= 0.9
    lines = [f"{name} x{qty} = {price * qty:.2f}" for name, price, qty in items]
    lines.append(f"TOTAL {total:.2f}")
    return "\n".join(lines)


def subtotal(items):
    return sum(price * qty for _, price, qty in items)


def total(items, member):
    return subtotal(items) * 0.9 if member else subtotal(items)


def lines(items):
    return [f"{name} x{qty} = {price * qty:.2f}" for name, price, qty in items]


def receipt_after(items, member):                # reads like a table of contents
    return "\n".join([*lines(items), f"TOTAL {total(items, member):.2f}"])


items = [("pen", 1.5, 4), ("book", 12, 1)]
print(receipt_after(items, member=True))
print(f"same as before: {receipt_before(items, True) == receipt_after(items, True)}")
```

```text
pen x4 = 6.00
book x1 = 12.00
TOTAL 16.20
same as before: True
```

Все примеры запускались на C# (.NET 11) и Python 3.15. Подробности — в [базовой теории](basics.ru.md).

## Когда применять и когда нет

| Ситуация | Что делать |
|---|---|
| Нужно изменить код, который трудно читать | сначала рефакторинг, потом изменение |
| Код работает, не меняется и не мешает | не трогать |
| Нет тестов | сначала характеризующие тесты |
| Одновременно нужно и исправить поведение, и почистить | два отдельных шага |

- ❌ Не переписывайте всё с нуля, если можно улучшать по частям.
- ❌ Не рефакторьте «заодно» без тестов.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | основные запахи и приёмы рефакторинга с кодом на C# и Python |
| [2. Продвинутая теория](advanced.ru.md) | процесс рефакторинга, характеризующие тесты, технический долг, как выбрать приём |
| [3. Экспертная теория](expert.ru.md) | каталог запахов, подвохи рефакторинга, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn software-design 08-code-smells-and-refactoring level 5` |
| 6. Тесты | пока не созданы — `/learn software-design 08-code-smells-and-refactoring level 6` |

## Связанные материалы

- Пререквизиты: [01 · SOLID](../01-solid/overview.ru.md), [02 · Базовые принципы проектирования](../02-core-principles/overview.ru.md)
- Дальше: [09 · Паттерны доступа к данным](../09-data-access-patterns/overview.ru.md)
- Аналоги: [12 · Антипаттерны](../12-anti-patterns/overview.ru.md)
- Раньше: [07 · Внедрение зависимостей](../07-dependency-injection/overview.ru.md)
- В C#: [Основы ООП](../../../csharp/modules/04-oop-basics/overview.ru.md), [Архитектура приложений](../../../csharp/modules/21-architecture/overview.ru.md)
- В Python: [трек Python](../../../python/overview.ru.md)
