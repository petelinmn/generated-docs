---
title: "Структурные паттерны: экспертный уровень"
lang: ru
track: software-design
kind: module
doc: expert
slug: 04-structural-patterns
part: 1
tags: [gof,structural-patterns,adapter,bridge,composite,decorator,facade,flyweight,proxy]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Структурные паттерны: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую](advanced.ru.md) теорию. В каталоге GoF семь структурных паттернов.

## Справочник

### Паттерны группы

| Паттерн | Назначение | Участники | Когда |
|---|---|---|---|
| **Adapter** | привести интерфейс к ожидаемому | `Target`, `Adaptee`, `Adapter` | интеграция чужого кода |
| **Bridge** | разделить абстракцию и реализацию | `Abstraction`, `Implementor` | две оси изменений |
| **Composite** | единый интерфейс листа и составного объекта | `Component`, `Leaf`, `Composite` | деревья «часть—целое» |
| **Decorator** | добавить поведение динамически | `Component`, `Decorator` | комбинируемое поведение |
| **Facade** | упростить доступ к подсистеме | `Facade`, классы подсистемы | граница модуля |
| **Flyweight** | разделять мелкие объекты | `Flyweight`, `FlyweightFactory` | очень много объектов |
| **Proxy** | контролировать доступ к объекту | `Subject`, `RealSubject`, `Proxy` | лень, кэш, права, удалённый вызов |

### Сходства и различия

| Пара | Что общего | Что различает |
|---|---|---|
| Adapter и Decorator | оба оборачивают объект | адаптер меняет интерфейс, декоратор сохраняет |
| Decorator и Proxy | тот же интерфейс, оболочка | декоратор добавляет поведение, прокси контролирует доступ |
| Adapter и Bridge | оба разделяют клиента и реализацию | адаптер применяют постфактум, мост проектируют заранее |
| Decorator и Composite | рекурсивная композиция | декоратор оборачивает один объект, композит содержит много |
| Facade и Adapter | оба упрощают использование | фасад упрощает подсистему, адаптер согласует интерфейс |

### Идиомы: C# и Python

| Паттерн | C# | Python |
|---|---|---|
| Adapter | класс, реализующий целевой интерфейс | класс-обёртка, `functools.partial` для функций |
| Bridge | интерфейс реализации внедряется в конструктор | объект реализации передаётся в `__init__` |
| Composite | интерфейс с рекурсивным `Size` | общий метод у листа и композита, `dataclass` |
| Decorator | класс-обёртка, `Stream`-цепочки | класс-обёртка и синтаксис `@decorator` для функций |
| Facade | сервисный класс | модуль-фасад (`__init__.py` реэкспортирует API) |
| Flyweight | `record` и словарь-кэш, `string.Intern` | `frozen` `dataclass`, `sys.intern`, `__slots__` |
| Proxy | класс, `DispatchProxy` | класс, `__getattr__`, `functools.lru_cache` |

## Внутреннее устройство

- **Decorator и Proxy устроены одинаково:** класс хранит ссылку на объект с тем же интерфейсом и вызывает его метод. Различие — намерение, не код.
- **Цепочка декораторов — вложенные вызовы:** при глубине N стек содержит N кадров; порядок «внешний—внутренний» определяет, кто выполнит действие до и после.
- **Flyweight — это пул неизменяемых объектов с поиском по ключу** (словарь; проверено в примере: 10 000 деревьев — 2 общих типа).
- **`DispatchProxy` создаёт тип во время выполнения** и направляет все методы интерфейса в `Invoke` (проверено).
- **В Python `__getattr__` вызывается только когда обычный поиск атрибута не нашёл имя** — поэтому специальные методы (`__len__`, `__iter__`) через него не перехватываются (проверено ниже).

## Подвохи

### 1. Порядок декораторов меняет результат

Скидка 10% и комиссия 5 при цене 100: «скидка, потом комиссия» даёт 95.00, «комиссия, потом скидка» — 94.50 (проверено, см. [продвинутую теорию](advanced.ru.md)).

### 2. Общий изменяемый Flyweight

Если разделяемый объект изменяем, «перекраска» одного дерева перекрашивает все:
```csharp
public class TreeType(string name, string color)             // BUG: mutable shared state
{
    public string Name { get; } = name;
    public string Color { get; set; } = color;
}

public record Tree(int X, TreeType Type);

public static class Demo
{
    public static void Run()
    {
        var oak = new TreeType("oak", "green");
        var forest = new List<Tree> { new(1, oak), new(2, oak) };

        forest[0].Type.Color = "red";                          // meant to repaint only one tree
        Console.WriteLine($"second tree: {forest[1].Type.Color}");
    }
}
```

```python
from dataclasses import dataclass


@dataclass
class TreeType:                                  # BUG: mutable shared state (no frozen=True)
    name: str
    color: str


oak = TreeType("oak", "green")
forest = [(1, oak), (2, oak)]

forest[0][1].color = "red"                       # meant to repaint only one tree
print(f"second tree: {forest[1][1].color}")
```

```text
second tree: red
```

Вывод одинаков в C# и Python: `second tree: red`. Лечение — неизменяемый общий объект (`record`, `frozen=True`) и хранение внешнего состояния (цвета конкретного дерева) в самом дереве.

### 3. Python-прокси не перехватывает специальные методы
```python
class Proxy:
    def __init__(self, target) -> None:
        self._target = target

    def __getattr__(self, name):                 # only for regular attribute lookup
        return getattr(self._target, name)


proxy = Proxy([1, 2, 3])
print(proxy.count(2))                            # works: a regular method lookup
try:
    print(len(proxy))                            # special methods are looked up on the type, not the instance
except TypeError as e:
    print("TypeError:", e)
```

```text
1
TypeError: object of type 'Proxy' has no len()
```

Обычный метод (`count`) прошёл через `__getattr__`, а `len(proxy)` — нет: специальные методы ищутся у **типа**, а не у экземпляра. Чтобы прокси поддерживал `len`, определите `__len__` явно. Динамический прокси в Python, таким образом, не полностью прозрачен.

### 4. Адаптер скрывает потерю информации

Фаренгейт в Цельсий — преобразование без потерь (кроме округления), но адаптеры часто «обрезают» богатый интерфейс до бедного: недостающие возможности исчезают молча. Документируйте, что адаптер не поддерживает.

### 5. Рекурсия Composite и циклы

`Size()` по дереву, где узел (прямо или косвенно) содержит сам себя, рекурсивно вызывает себя бесконечно. Дерево должно быть деревом: проверяйте это при построении или храните детей неизменяемыми.

## Компромиссы и альтернативы

- **Decorator против наследования:** декоратор гибче (комбинации во время выполнения), но порождает много мелких объектов и порядок становится частью контракта.
- **Facade против прямого доступа:** фасад упрощает, но добавляет слой; если подсистема проста, он не нужен.
- **Proxy против `lru_cache` и middleware:** для функций в Python кэш встроен; для HTTP-обработки в .NET — конвейер обработчиков.
- **Flyweight против обычных объектов:** выигрыш есть только при очень большом числе объектов с общим состоянием.
- **Bridge против Strategy:** структура почти одинакова; мост проектируют для двух иерархий, стратегия подменяет один алгоритм ([05 · Поведенческие паттерны](../05-behavioral-patterns-1/overview.ru.md)).

## Вопросы с собеседований

<details><summary>1. Какие структурные паттерны вы знаете?</summary>

Adapter, Bridge, Composite, Decorator, Facade, Flyweight, Proxy — семь из 23 паттернов GoF.

→ [Основы](basics.ru.md#зачем-нужны-структурные-паттерны)

</details>

<details><summary>2. Чем Adapter отличается от Facade?</summary>

Адаптер приводит интерфейс одного класса к ожидаемому; фасад предоставляет простой интерфейс к набору классов (подсистеме).

→ [Основы](basics.ru.md#adapter--приведение-интерфейса)

</details>

<details><summary>3. Чем Decorator отличается от Proxy?</summary>

Структура одинакова (тот же интерфейс, ссылка на объект). Декоратор добавляет поведение и обычно образует цепочку; прокси контролирует доступ к объекту (ленивое создание, кэш, права, удалённый вызов).

→ [Продвинутая теория](advanced.ru.md#decorator-proxy-и-adapter-три-обёртки)

</details>

<details><summary>4. Подвох: всегда ли порядок декораторов не важен?</summary>

Нет. Процентная скидка и фиксированная комиссия дают 95.00 или 94.50 в зависимости от порядка.

→ [Продвинутая теория](advanced.ru.md#порядок-декораторов-важен)

</details>

<details><summary>5. Когда нужен Bridge?</summary>

Когда есть две независимые оси вариантов (например, тип уведомления и канал отправки), и подклассы на каждую комбинацию дали бы взрыв классов.

→ [Основы](basics.ru.md#bridge--две-независимые-оси)

</details>

<details><summary>6. Что такое «прозрачность против безопасности» в Composite?</summary>

Управление детьми в общем интерфейсе делает лист и ветвь взаимозаменяемыми, но у листа методы бессмысленны. Только в составном классе — безопаснее, но клиенту иногда нужна проверка типа.

→ [Продвинутая теория](advanced.ru.md#composite-прозрачность-или-безопасность)

</details>

<details><summary>7. Что такое внутреннее и внешнее состояние во Flyweight?</summary>

Внутреннее — общее неизменяемое состояние, хранится в разделяемом объекте. Внешнее — уникальное для каждого использования, хранится снаружи или передаётся параметром.

→ [Основы](basics.ru.md#flyweight--общее-состояние)

</details>

<details><summary>8. Подвох: почему общий объект Flyweight должен быть неизменяемым?</summary>

Он разделяется многими владельцами: изменение через одного изменит его для всех (в примере «перекраска» одного дерева перекрасила второе).

→ [Экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>9. Какие бывают виды Proxy?</summary>

Виртуальный (ленивое создание), защищающий (права), удалённый (скрывает сетевой вызов), кэширующий, логирующий.

→ [Основы](basics.ru.md#proxy--заместитель)

</details>

<details><summary>10. Подвох: почему `len(proxy)` падает у прокси на `__getattr__`?</summary>

Специальные методы Python ищутся на типе, а не на экземпляре, поэтому `__getattr__` не вызывается. Нужно определить `__len__` в классе прокси.

→ [Экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>11. Где в .NET встречаются Decorator и Chain?</summary>

Потоки (`GZipStream` оборачивает другой `Stream`) и конвейер `HttpClient` из `DelegatingHandler`.

→ [Продвинутая теория](advanced.ru.md#лучшие-практики)

</details>

<details><summary>12. Является ли декоратор Python (`@logged`) паттерном Decorator?</summary>

Идея похожа (обёртка вокруг вызываемого), но это синтаксис языка для функций. Паттерн GoF оборачивает объекты с общим интерфейсом; в Python можно реализовать оба.

→ [Основы](basics.ru.md#decorator--обёртка-с-тем-же-интерфейсом)

</details>

## Шпаргалка

| Паттерн | В одной фразе |
|---|---|
| Adapter | другой интерфейс для того же объекта |
| Bridge | абстракция держит реализацию |
| Composite | лист и ветвь — один интерфейс |
| Decorator | тот же интерфейс + новое поведение |
| Facade | простой вход в сложную подсистему |
| Flyweight | общие неизменяемые объекты |
| Proxy | тот же интерфейс + контроль доступа |

## Связанные материалы

- Раньше: [базовая](basics.ru.md) и [продвинутая теория](advanced.ru.md)
- Следующий модуль: [05 · Поведенческие паттерны GoF, часть 1](../05-behavioral-patterns-1/overview.ru.md)
- Раньше по треку: [03 · Порождающие паттерны](../03-creational-patterns/expert.ru.md)

## Источники

- [Design Patterns (Wikipedia)](https://en.wikipedia.org/wiki/Design_Patterns)
- [DispatchProxy — .NET API](https://learn.microsoft.com/en-us/dotnet/api/system.reflection.dispatchproxy)
- [Data model — special method lookup](https://docs.python.org/3/reference/datamodel.html#special-method-lookup)
- [Stream class — .NET API](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream)
