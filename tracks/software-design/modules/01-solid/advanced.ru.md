---
title: "SOLID: продвинутый уровень"
lang: ru
track: software-design
kind: module
doc: advanced
slug: 01-solid
part: 1
tags: [solid,srp,ocp,lsp,isp,dip,design-principles]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# SOLID: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Код запускался на C# (.NET 11) и Python 3.15.

## LSP: контракт важнее наследования

Принцип подстановки Лисков формулируют через **контракт**: наследник может ослаблять предусловия и усиливать постусловия, но не наоборот, и обязан сохранять инварианты. Простейшее нарушение — усиленное предусловие: базовый класс принимает любое имя, наследник — только `*.pdf`:
```csharp
public class Storage
{
    public virtual void Save(string name, string data)      // contract: any non-empty name is accepted
    {
        if (string.IsNullOrEmpty(name)) throw new ArgumentException("name is required");
        Console.WriteLine($"saved {name}");
    }
}

public class PdfStorage : Storage
{
    public override void Save(string name, string data)      // a stronger precondition: only *.pdf names
    {
        if (!name.EndsWith(".pdf")) throw new ArgumentException("only .pdf names");
        base.Save(name, data);
    }
}

public static class Demo
{
    static void Archive(Storage storage) => storage.Save("report.txt", "...");   // fine for any Storage

    public static void Run()
    {
        Archive(new Storage());
        try { Archive(new PdfStorage()); }
        catch (ArgumentException e) { Console.WriteLine($"PdfStorage broke the caller: {e.Message}"); }
    }
}
```

```python
class Storage:
    def save(self, name: str, data: str) -> None:        # contract: any non-empty name is accepted
        if not name:
            raise ValueError("name is required")
        print("saved", name)


class PdfStorage(Storage):
    def save(self, name: str, data: str) -> None:        # a stronger precondition: only *.pdf names
        if not name.endswith(".pdf"):
            raise ValueError("only .pdf names")
        super().save(name, data)


def archive(storage: Storage) -> None:                    # fine for any Storage
    storage.save("report.txt", "...")


archive(Storage())
try:
    archive(PdfStorage())
except ValueError as e:
    print("PdfStorage broke the caller:", e)
```

```text
saved report.txt
PdfStorage broke the caller: only .pdf names
```

Функция `Archive` корректна для любого `Storage`, но ломается на `PdfStorage`. Правила для подтипа (Лисков и Винг, 1994):

| Часть контракта | Что можно в наследнике |
|---|---|
| предусловия | не усиливать (допускать не меньше входов) |
| постусловия | не ослаблять (обещать не меньше) |
| инварианты | сохранять |
| исключения | не бросать новых типов, не являющихся подтипами известных |
| «история» | не добавлять изменения состояния, которых нет у предка (изменяемая точка не подтип неизменяемой) |

## Ковариантность и безопасность типов

Ковариантность допустима там, где данные только читаются. Массивы в C# ковариантны, и это даёт ошибку уже на выполнении, а `IReadOnlyList<T>` — безопасная ковариантность:
```csharp
public class Animal { }
public class Cat : Animal { }
public class Dog : Animal { }

public static class Demo
{
    public static void Run()
    {
        Animal[] animals = new Cat[2];                       // arrays are covariant: this compiles
        try { animals[0] = new Dog(); }                      // ...but a Dog is not a Cat
        catch (ArrayTypeMismatchException) { Console.WriteLine("ArrayTypeMismatchException at run time"); }

        IReadOnlyList<Animal> safe = new List<Cat>();        // covariant and read-only: safe by construction
        Console.WriteLine($"IReadOnlyList<Animal> from List<Cat>: {safe.Count} items");
        // List<Animal> bad = new List<Cat>();               // does not compile: List<T> is invariant
    }
}
```

```text
ArrayTypeMismatchException at run time
IReadOnlyList<Animal> from List<Cat>: 0 items
```

`List<T>` инвариантен (присвоить `List<Cat>` переменной `List<Animal>` нельзя), а `IReadOnlyList<out T>` ковариантен: читать `Cat` как `Animal` безопасно, записывать — нет. Это та же идея LSP на уровне типов.

## SOLID в Python: протоколы, ABC и утиная типизация

В Python принципы реализуются иначе, чем в C#, потому что интерфейсы **не обязательны**:

| Подход | Что даёт | Когда |
|---|---|---|
| утиная типизация | любой объект с нужными методами подходит | скрипты, маленькие модули |
| `abc.ABC` с `@abstractmethod` | ошибка при создании объекта без обязательных методов | иерархия с общим кодом в базе |
| `typing.Protocol` | структурная типизация: проверяет статический анализатор | интерфейс «роль» (ISP), внедрение зависимостей (DIP) |

Абстрактный класс не позволит создать объект, если метод не реализован:
```python
from abc import ABC, abstractmethod


class Shape(ABC):
    @abstractmethod
    def area(self) -> float: ...


class Square(Shape):
    pass                                                  # forgot to implement area()


try:
    Square()
except TypeError as e:
    print("TypeError:", e)

# Duck typing needs no base class at all; a Protocol only describes the shape for type checkers.
class Circle:
    def area(self) -> float:
        return 3.14

print(Circle().area())
```

```text
TypeError: Can't instantiate abstract class Square without an implementation for abstract method 'area'
3.14
```

А протокол проверяется статически. Если в примере принципа ISP раскомментировать вызов `archive(CheapPrinter(), "x")`, статический анализатор `mypy` 2.4 сообщает:
```text
isp_check.py:33: error: Argument 1 to "archive" has incompatible type "CheapPrinter"; expected "Scanner"  [arg-type]
Found 1 error in 1 file (checked 1 source file)
```

Во время выполнения Python такую ошибку не заметит, пока объект не попытаются использовать: поэтому для Protocol важен статический анализ в CI ([связь с тестами](../../../python/overview.ru.md)).

## DIP на практике

- **Где собирать зависимости.** В одном месте при запуске приложения (composition root): там вызывается `new`, остальной код получает готовые объекты.
- **Кто владеет интерфейсом.** Абстракция лежит рядом с тем, кто её **использует** (`IMessageSender` — в модуле заказов), а не рядом с реализацией; иначе зависимость не инвертируется, а только прячется.
- **Контейнер DI** — удобство, а не принцип. Внедрение через конструктор работает и без него (как в примерах выше). В C# контейнер встроен ([Внедрение зависимостей](../../../csharp/modules/13-di-config-logging/basics.ru.md)).
- **Двойники в тестах.** Фальшивая реализация (`FakeSender`) проще и надёжнее подмены методов во время выполнения.

## Как принципы связаны

| Связка | Идея |
|---|---|
| S → O | когда ответственности разделены, новое поведение добавляется в одном месте |
| O → D | «закрытость» достигается зависимостью от абстракции |
| L → O | расширение через подтипы безопасно, только если подтипы честны |
| I → D | узкий интерфейс — удобная абстракция для внедрения |
| D → S | зависимости, переданные снаружи, не заставляют класс заниматься их созданием |

## Когда принципы вредят

- **Преждевременная абстракция.** Интерфейс с одной реализацией и без причин меняться добавляет косвенность и читаемость не повышает.
- **Раздробленность.** Десятки микроклассов с одним методом: разобраться, где что происходит, труднее, чем в одном понятном классе.
- **Хрупкие ожидания.** «Один актор» определяется бизнесом, а не размером класса: если требования меняются вместе, разделять их незачем.
- **Принципы как догма.** Критерий один: боль от изменений. Нет боли — нет причины усложнять.

## Лучшие практики

- Начинайте просто, разделяйте по факту второй причины для изменения («правило трёх» — [модуль 02](../02-core-principles/basics.ru.md)).
- Следите за симптомами: `switch` по типу, проверки `is`/`isinstance`, исключения «не поддерживается», `new` в бизнес-логике.
- Фиксируйте контракты (комментарии, типы, тесты на подтипы): LSP проверяется поведением, а не компилятором.
- Собирайте зависимости в одном месте; передавайте их через конструктор.
- Выбирайте минимальный интерфейс, который нужен клиенту.

## Частые ошибки

- ❌ Наследовать, чтобы «переиспользовать код» → ✅ композиция ([модуль 02](../02-core-principles/basics.ru.md)).
- ❌ Бросать `NotImplementedError`/`NotSupportedException` в наследнике → ✅ сузить интерфейс (ISP) или пересмотреть иерархию (LSP).
- ❌ Класть интерфейс рядом с реализацией → ✅ рядом с потребителем.
- ❌ Дробить класс по количеству методов → ✅ по причинам изменения.
- ❌ Решать LSP через `if (x is PdfStorage)` → ✅ перенести различие в контракт.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- [02 · Базовые принципы проектирования](../02-core-principles/overview.ru.md)
- В C#: [Архитектура приложений](../../../csharp/modules/21-architecture/overview.ru.md)

## Источники

- [Liskov substitution principle (Wikipedia)](https://en.wikipedia.org/wiki/Liskov_substitution_principle)
- [Covariance and contravariance — C#](https://learn.microsoft.com/en-us/dotnet/standard/generics/covariance-and-contravariance)
- [abc — Abstract Base Classes](https://docs.python.org/3/library/abc.html)
- [Static typing with protocols — mypy](https://mypy.readthedocs.io/en/stable/protocols.html)
