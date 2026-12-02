---
title: "Поведенческие паттерны GoF, часть 2"
lang: ru
track: software-design
kind: module
doc: overview
slug: 06-behavioral-patterns-2
part: 2
levels: [1, 2, 3, 4]
tags: [gof,behavioral-patterns,iterator,chain-of-responsibility,mediator,memento,visitor,interpreter]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Поведенческие паттерны GoF, часть 2

🌐 **Русский** · [English](overview.en.md)

> Остальные шесть поведенческих паттернов «банды четырёх»: Iterator, Chain of Responsibility, Mediator, Memento, Visitor, Interpreter — обход, цепочки обработчиков, посредники, снимки, операции над структурой и языки.

## Коротко

Продолжение [первой части](../05-behavioral-patterns-1/overview.ru.md). **Iterator** обходит коллекцию, не раскрывая её устройство; **Chain of Responsibility** передаёт запрос по цепочке обработчиков; **Mediator** собирает общение многих объектов в одном посреднике; **Memento** сохраняет и восстанавливает состояние объекта, не нарушая инкапсуляцию; **Visitor** добавляет операции над набором типов, не меняя сами типы; **Interpreter** представляет предложения простого языка деревом объектов. Iterator встроен в языки (`foreach`, `for`), Chain почти везде встречается как middleware, а Interpreter и Visitor нужны реже.

## Ключевые идеи

- **Iterator отделяет обход от структуры**: `yield` и генераторы делают его почти бесплатным.
- **Chain of Responsibility развязывает отправителя запроса и обработчика**; порядок звеньев — часть логики.
- **Mediator сокращает связи «каждый с каждым» до «каждый с посредником»**, но рискует стать «божественным объектом».
- **Memento хранит неизменяемый снимок**: это основа Undo и транзакций.
- **Visitor выигрывает, когда добавляются операции, и проигрывает, когда добавляются типы.**
- **Interpreter оправдан для маленьких грамматик**: для больших нужны парсер-генераторы.
- **Паттерн — не цель**: многое в языках уже встроено (итераторы, `match`, `singledispatch`).

## Минимальный пример

Iterator: коллекция отдаёт элементы по одному, а потребитель не знает, как она устроена:

```python
class Countdown:
    def __init__(self, start: int) -> None:
        self.start = start

    def __iter__(self):                          # a generator function returns an iterator
        for i in range(self.start, 0, -1):
            yield i


for n in Countdown(3):
    print(n, end=" ")
print()
print(",".join(str(n) for n in Countdown(5) if n % 2 == 1))
```

```text
3 2 1 
5,3,1
```

Все примеры запускались на C# (.NET 11) и Python 3.15. Подробности — в [базовой теории](basics.ru.md).

## Когда применять и когда нет

| Нужно | Паттерн |
|---|---|
| Обойти структуру, не раскрывая её устройства | Iterator |
| Несколько проверок/обработчиков запроса по порядку | Chain of Responsibility |
| Разгрузить сеть связей между компонентами | Mediator |
| Откатить объект к прежнему состоянию | Memento |
| Добавлять операции над стабильным набором типов | Visitor |
| Вычислять выражения простого языка | Interpreter |

- ❌ Не пишите свой итератор там, где хватит генератора.
- ❌ Не делайте Visitor, если типы элементов часто добавляются.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | шесть паттернов с кодом на C# и Python |
| [2. Продвинутая теория](advanced.ru.md) | изменение коллекции при обходе, middleware, посредник и события, Visitor против `match`, как выбрать |
| [3. Экспертная теория](expert.ru.md) | справочник паттернов, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn software-design 06-behavioral-patterns-2 level 5` |
| 6. Тесты | пока не созданы — `/learn software-design 06-behavioral-patterns-2 level 6` |

## Связанные материалы

- Пререквизиты: [05 · Поведенческие паттерны, часть 1](../05-behavioral-patterns-1/overview.ru.md), [04 · Структурные паттерны](../04-structural-patterns/overview.ru.md)
- Дальше: [07 · Внедрение зависимостей](../07-dependency-injection/overview.ru.md)
- В C#: [Основы ООП](../../../csharp/modules/04-oop-basics/overview.ru.md)
- В Python: [трек Python](../../../python/overview.ru.md)
- Рецепт: [Undo/redo на Command и Memento](../../recipes/undo-redo/overview.ru.md)
- Рецепт: [Конвейер валидации](../../recipes/validation-pipeline/overview.ru.md)
