---
title: "Поведенческие паттерны, часть 2: экспертный уровень"
lang: ru
track: software-design
kind: module
doc: expert
slug: 06-behavioral-patterns-2
part: 2
tags: [gof,behavioral-patterns,iterator,chain-of-responsibility,mediator,memento,visitor,interpreter]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Поведенческие паттерны, часть 2: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую](advanced.ru.md) теорию. Эти шесть паттернов вместе с [пятью из части 1](../05-behavioral-patterns-1/overview.ru.md) завершают 11 поведенческих паттернов GoF. Всего каталог содержит 23 паттерна.

## Справочник

### Паттерны группы

| Паттерн | Назначение | Участники | Когда |
|---|---|---|---|
| **Iterator** | последовательный доступ к элементам | `Iterator`, `Aggregate` | обход своей структуры |
| **Chain of Responsibility** | передача запроса по цепочке | `Handler`, `ConcreteHandler` | несколько обработчиков |
| **Mediator** | централизованное взаимодействие | `Mediator`, `Colleague` | связи «каждый с каждым» |
| **Memento** | сохранение и восстановление состояния | `Originator`, `Memento`, `Caretaker` | откат, транзакции |
| **Visitor** | операции над структурой без изменения типов | `Visitor`, `Element` | стабильный набор типов |
| **Interpreter** | вычисление предложений языка | `Expression`, `Context` | маленькие грамматики |

### Сходства и различия

| Пара | Что общего | Что различает |
|---|---|---|
| Chain и Decorator | цепочка объектов с общим интерфейсом | цепочка выбирает обработчика, декоратор добавляет поведение |
| Mediator и Observer | развязывают участников | посредник знает всех и держит логику, источник не знает подписчиков |
| Memento и Command | оба нужны для Undo | снимок — состояние, команда — действие |
| Visitor и Interpreter | оба работают с деревом | интерпретатор вычисляет, посетитель — произвольная операция |
| Iterator и Composite | Composite часто обходят итератором | итератор — обход, композит — структура |

### Идиомы: C# и Python

| Паттерн | C# | Python |
|---|---|---|
| Iterator | `IEnumerable<T>`, `yield return` | `__iter__`, генераторы |
| Chain of Responsibility | middleware, цепочка обработчиков | список функций, middleware |
| Mediator | класс-посредник, библиотеки-посредники | объект-посредник, шина сообщений |
| Memento | `record` как снимок | `frozen` `dataclass` |
| Visitor | `Accept`, `switch` по типам | `functools.singledispatch`, `ast.NodeVisitor` |
| Interpreter | деревья `System.Linq.Expressions` | модуль `ast`, свои классы узлов |

## Внутреннее устройство

- **`yield return` превращается компилятором в конечный автомат**: итератор хранит локальные переменные и номер точки продолжения.
- **Изменение коллекции при обходе по-разному обнаруживается:** `List<T>` проверяет версию, словарь Python — размер, список Python — ничего (проверено).
- **Двойная диспетчеризация Visitor:** первый вызов (`Accept`) выбирается по типу элемента, второй (`Visit`) — по типу элемента при перегрузке; в Python это заменяет `singledispatch`.
- **`singledispatch` выбирает по типу первого аргумента во время выполнения** и откатывается к базовой реализации, если типа нет (проверено: `str` дал `TypeError` из базовой).
- **Interpreter — Composite с операцией `Eval`:** узлы дерева содержат узлы-потомки.

## Подвохи

### 1. Изменение списка во время обхода

Список Python молча пропускает элемент, а словарь и `List<T>` в C# бросают исключение (проверено в [продвинутой теории](advanced.ru.md#изменение-коллекции-во-время-обхода)):
```python
items = [1, 2, 3, 4]
for item in items:
    if item == 1:
        items.remove(item)                       # a list silently skips an element
    print("visited", item)

scores = {"a": 1, "b": 2}
try:
    for key in scores:
        scores["c"] = 3                          # a dict raises
except RuntimeError as e:
    print(f"dict: {e}")
```

```text
visited 1
visited 3
visited 4
dict: dictionary changed size during iteration
```

Элемент `2` не посещён, и никакой ошибки нет: именно такие баги трудно заметить.

### 2. Visitor ломается при добавлении типа

Новый тип фигуры требует нового метода `Visit` во всех посетителях. В C# компилятор пометит каждый (интерфейс изменился). В Python `singledispatch` не сообщит: пока не вызовут функцию для нового типа, ошибки нет, а затем будет `TypeError` из базовой реализации (проверено).

### 3. Посредник превращается в «божественный объект»

Если вся логика интерфейса переехала в посредника, он знает обо всех компонентах и меняется при каждой правке. Делите посредников по областям.

### 4. Снимок разделяет изменяемые вложенные объекты

Снимок `record` с полем-списком не защищает содержимое списка: изменение списка изменит и «снимок». Копируйте вложенные коллекции или используйте неизменяемые.

### 5. Цепочка без обработчика по умолчанию

Если ни одно звено не ответило, результат определяется концом цепочки (в примере — «approved»). Решите осознанно: разрешать или отклонять по умолчанию.

## Компромиссы и альтернативы

- **Iterator против генератора:** отдельный класс нужен только для сложного состояния; обычно хватает `yield`.
- **Chain против `if`-цепочки:** если звенья разрастаются и переставляются, цепочка лучше; для двух проверок — `if`.
- **Mediator против событий:** посредник проще отслеживать, события гибче, но запутаннее.
- **Memento против Command с Undo:** снимок проще, команда экономнее по памяти.
- **Visitor против `switch`:** при закрытом наборе типов `switch` короче.
- **Interpreter против парсер-библиотеки:** ручной интерпретатор для малой грамматики, библиотека — для настоящего языка.

## Вопросы с собеседований

<details><summary>1. Что делает Iterator и как он реализован в C# и Python?</summary>

Даёт последовательный доступ к элементам, не раскрывая структуры. В C# — `IEnumerable<T>` и `yield return`, в Python — `__iter__` и генераторы.

→ [Основы](basics.ru.md#iterator--обход-без-знания-устройства)

</details>

<details><summary>2. Что произойдёт, если изменить `List<T>` во время `foreach` в C#?</summary>

`InvalidOperationException` («Collection was modified») на следующем шаге обхода.

→ [Продвинутая теория](advanced.ru.md#изменение-коллекции-во-время-обхода)

</details>

<details><summary>3. Подвох: что делает Python при удалении из списка во время `for`?</summary>

Молча пропускает следующий элемент: элементы сдвигаются, а итератор идёт по индексу.

→ [Экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>4. Что такое Chain of Responsibility?</summary>

Запрос передаётся по цепочке обработчиков, пока один не обработает. Отправитель не знает, кто это сделает.

→ [Основы](basics.ru.md#chain-of-responsibility--цепочка-обработчиков)

</details>

<details><summary>5. Как связаны Chain of Responsibility и middleware?</summary>

Middleware — разновидность цепочки: каждый компонент обрабатывает запрос или вызывает следующий и может работать до и после него.

→ [Продвинутая теория](advanced.ru.md#chain-of-responsibility-и-middleware)

</details>

<details><summary>6. Чем Mediator отличается от Observer?</summary>

Посредник знает всех участников и держит логику взаимодействия; в Observer источник не знает подписчиков.

→ [Продвинутая теория](advanced.ru.md#посредник-и-события)

</details>

<details><summary>7. Какой главный риск Mediator?</summary>

Он становится «божественным объектом» со всей логикой.

→ [Экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>8. Как реализовать Memento корректно?</summary>

Неизменяемый снимок состояния; хранит историю отдельный объект. Вложенные изменяемые объекты копируют.

→ [Продвинутая теория](advanced.ru.md#memento-что-и-как-хранить)

</details>

<details><summary>9. Чем Memento отличается от Command с Undo?</summary>

Снимок хранит полное состояние на момент, команда — действие и данные для отката.

→ [Продвинутая теория](advanced.ru.md#memento-что-и-как-хранить)

</details>

<details><summary>10. Что такое двойная диспетчеризация в Visitor?</summary>

Выбор метода по типам двух объектов: элемент вызывает `visitor.Visit(this)`, и выбирается перегрузка для конкретного типа элемента.

→ [Основы](basics.ru.md#visitor--операции-над-набором-типов)

</details>

<details><summary>11. Когда Visitor — плохой выбор?</summary>

Когда типы элементов часто добавляются: придётся менять все посетители. Если набор закрыт, проще `switch`/`match`.

→ [Продвинутая теория](advanced.ru.md#visitor-против-match)

</details>

<details><summary>12. Подвох: заменяет ли `functools.singledispatch` Visitor в Python?</summary>

Да для большинства случаев: он выбирает функцию по типу первого аргумента. Но при добавлении типа ошибка проявится лишь при вызове (в базовой реализации).

→ [Экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>13. Что описывает Interpreter и что он не делает?</summary>

Он представляет предложения языка деревом объектов и вычисляет их. Разбор текста в дерево — задача парсера, паттерн её не решает.

→ [Основы](basics.ru.md#interpreter--предложения-языка-как-дерево)

</details>

## Шпаргалка

| Паттерн | В одной фразе |
|---|---|
| Iterator | обход без знания устройства (`yield`) |
| Chain of Responsibility | запрос идёт по звеньям |
| Mediator | общение через посредника |
| Memento | неизменяемый снимок для отката |
| Visitor | операции вне типов; `match` — альтернатива |
| Interpreter | выражения как дерево объектов |

## Связанные материалы

- Раньше: [базовая](basics.ru.md) и [продвинутая теория](advanced.ru.md)
- Предыдущий модуль: [05 · Поведенческие паттерны, часть 1](../05-behavioral-patterns-1/expert.ru.md)
- Дорожная карта: [трек «Проектирование ПО»](../../overview.ru.md)

## Источники

- [Design Patterns (Wikipedia)](https://en.wikipedia.org/wiki/Design_Patterns)
- [Iterators — C# programming guide](https://learn.microsoft.com/en-us/dotnet/csharp/iterators)
- [functools.singledispatch — Python documentation](https://docs.python.org/3/library/functools.html#functools.singledispatch)
- [Mapping and sequence iteration — Python documentation](https://docs.python.org/3/library/stdtypes.html#dict-views)
