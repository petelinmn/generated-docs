---
title: "Типы и структуры данных"
lang: ru
track: python
kind: module
doc: overview
slug: 02-types-and-data-structures
part: 1
levels: [1, 2, 3, 4, 5, 6]
tags: [types, numbers, strings, list, tuple, dict, set, mutability, references]
versions: "Python 3.12+"
status: verified
updated: 2027-01-02
---

# Типы и структуры данных

🌐 **Русский** · [English](overview.en.md)

## Коротко

Python представляет данные объектами: у каждого объекта есть идентичность, тип и значение. Встроенные типы покрывают числа, строки, логические значения, последовательности, отображения и множества. Большинство контейнеров передаются по ссылке, а не копируются. Понимание изменяемости и идентичности помогает предсказывать поведение кода.

## Ключевые идеи

- **У переменной нет собственного фиксированного типа:** тип принадлежит объекту.
- **`is` сравнивает идентичность, `==` — значение.**
- **`int`, `float`, `str`, `tuple` и другие неизменяемые типы нельзя изменить после создания.**
- **`list`, `dict` и `set` изменяемы:** одна ссылка на них может увидеть изменения через другую.
- **Кортеж неизменяем, но может содержать изменяемые элементы.**
- **Срезы и копии создают новые контейнеры, но не всегда глубокие копии.**
- **Потеря ссылок приводит к сборке мусора, а не к немедленной гарантированной очистке памяти.**

## Минимальный пример

```python
numbers = [1, 2, 3]
alias = numbers
alias.append(4)

print(numbers)
print(numbers is alias)
print(numbers == alias)
print(type(numbers).__name__)
```

```text
[1, 2, 3, 4]
True
True
list
```

## Когда применять

- ✅ Используйте `list` для упорядоченной изменяемой коллекции.
- ✅ Используйте `tuple` для неизменяемой записи или ключа.
- ✅ Используйте `dict` для именованных пар ключ–значение.
- ✅ Используйте `set` для уникальных неупорядоченных элементов.
- ❌ Не используйте изменяемый объект как ключ словаря или элемента множества.
- ❌ Не храните деньги в `float`; берите `Decimal` или целые копейки.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | типы, числа, строки, списки, кортежи, словари, множества |
| [2. Продвинутая теория](advanced.ru.md) | срезы, сортировка по ключу, `collections`, стоимость операций, деньги, текст и байты, форматирование |
| [3. Экспертная теория](expert.ru.md) | справочник методов, устройство списка, словаря и строки, новое в 3.15, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | примеры и [решения упражнений](code/solutions/) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- [Даты, время и часовые пояса](../11b-dates-and-time/overview.ru.md)
- Пререквизиты: [01 · Окружение и инструменты](../01-environment/overview.ru.md).
- Дальше: [03 · Управление потоком и функции](../03-control-flow-and-functions/overview.ru.md).
- Аналог в JavaScript: [02 · Типы и значения](../../../javascript/modules/02-types-and-values/overview.ru.md).
- Аналог в C#: типы и переменные в треке [.NET](../../../csharp/overview.ru.md).
- [Основы Go](../../../golang/modules/01-basics-and-toolchain/overview.ru.md)
- [Срезы, словари, строки в Go](../../../golang/modules/02-slices-maps-strings/overview.ru.md)
- Как устроены эти структуры: [стеки, очереди и хеш-таблицы](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.ru.md)
- Очередь с приоритетом поверх списка: [Кучи и очереди с приоритетом](../../../algorithms/modules/07-heaps-and-priority-queues/overview.ru.md)
- как устроены алгоритмы поиска в строках: [Строковые алгоритмы](../../../algorithms/modules/13-string-algorithms/overview.ru.md)
- как числа и текст хранятся в битах: [Представление данных](../../../computer-architecture/modules/01-data-representation/overview.ru.md)
- C#: [строки и текст в .NET](../../../csharp/modules/02a-strings-and-text/overview.ru.md)

## Источники

- [Python built-in types](https://docs.python.org/3/library/stdtypes.html)
- [Python data model](https://docs.python.org/3/reference/datamodel.html)
- [Python numeric types](https://docs.python.org/3/library/stdtypes.html#numeric-types-int-float-complex)
