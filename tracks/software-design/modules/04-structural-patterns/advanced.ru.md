---
title: "Структурные паттерны: продвинутый уровень"
lang: ru
track: software-design
kind: module
doc: advanced
slug: 04-structural-patterns
part: 1
tags: [gof,structural-patterns,adapter,bridge,composite,decorator,facade,flyweight,proxy]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Структурные паттерны: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Decorator, Proxy и Adapter: три «обёртки»

Все три хранят другой объект и делегируют ему вызовы. Различает их **намерение**:

| | Интерфейс обёртки | Намерение | Кто создаёт обёрнутый объект |
|---|---|---|---|
| Adapter | **другой**, чем у оборачиваемого | согласовать несовместимые интерфейсы | клиент передаёт готовый |
| Decorator | **тот же** | добавить поведение, их можно складывать цепочкой | клиент передаёт готовый |
| Proxy | **тот же** | контролировать доступ: лениво, с кэшем, с проверкой прав | прокси часто создаёт сам или управляет временем жизни |

Практический признак: если можно выстроить цепочку из нескольких обёрток — это декоратор; если обёртка отвечает за *доступ* к одному конкретному объекту — прокси.

## Порядок декораторов важен

Декораторы часто воспринимают как коммутативные, но это верно не всегда. Скидка в процентах и фиксированная комиссия дают разный результат в зависимости от порядка:
```csharp
public interface IPrice { decimal Total(); }
public class BasePrice(decimal amount) : IPrice { public decimal Total() => amount; }
public class Discount(IPrice inner, decimal percent) : IPrice { public decimal Total() => inner.Total() * (1 - percent / 100); }
public class Fee(IPrice inner, decimal amount) : IPrice { public decimal Total() => inner.Total() + amount; }   // a fixed fee

public static class Demo
{
    public static void Run()
    {
        IPrice price = new BasePrice(100m);
        Console.WriteLine($"discount, then fee: {new Fee(new Discount(price, 10), 5).Total():0.00}");   // 100*0.9 + 5
        Console.WriteLine($"fee, then discount: {new Discount(new Fee(price, 5), 10).Total():0.00}");   // (100+5)*0.9
    }
}
```

```python
class BasePrice:
    def __init__(self, amount): self.amount = amount
    def total(self): return self.amount


class Discount:
    def __init__(self, inner, percent): self.inner, self.percent = inner, percent
    def total(self): return self.inner.total() * (1 - self.percent / 100)


class Fee:                                       # a fixed fee
    def __init__(self, inner, amount): self.inner, self.amount = inner, amount
    def total(self): return self.inner.total() + self.amount


price = BasePrice(100)
print(f"discount, then fee: {Fee(Discount(price, 10), 5).total():.2f}")   # 100*0.9 + 5
print(f"fee, then discount: {Discount(Fee(price, 5), 10).total():.2f}")   # (100+5)*0.9
```

```text
discount, then fee: 95.00
fee, then discount: 94.50
```

В примере из [основ](basics.ru.md) скидка и налог в процентах коммутируют (умножение), поэтому результат совпал; с фиксированной суммой — нет. Если порядок существенен, фиксируйте его в одном месте (фабрика или контейнер) и покройте тестом.

## Composite: прозрачность или безопасность

Где объявить методы управления детьми (`Add`, `Remove`)?

| Вариант | Плюс | Минус |
|---|---|---|
| в общем интерфейсе («прозрачность») | клиент не различает лист и ветвь | у листа методы не имеют смысла: бросают исключение или молчат |
| только в составном классе («безопасность») | нельзя вызвать `Add` у листа: ошибка при компиляции | клиенту иногда нужна проверка типа |

В примерах выше выбрана безопасность: дети передаются в конструктор, у листа нет метода добавления. Для неизменяемых деревьев это самый чистый вариант. Ещё два замечания: рекурсия по дереву с циклами (узел содержит сам себя) бесконечна, а при очень глубоких деревьях стоит обходить итеративно ([Iterator](../06-behavioral-patterns-2/overview.ru.md)).

## Динамические прокси

Писать класс-прокси вручную для каждого интерфейса утомительно, особенно если нужно одно и то же сквозное поведение (логирование, замер времени, транзакции). Среды предлагают **динамический прокси**: один класс перехватывает вызовы любого интерфейса.

- В .NET — `System.Reflection.DispatchProxy` (тип создаётся во время выполнения для интерфейса).
- В Python — `__getattr__` перехватывает обращение к атрибуту.
```csharp
using System.Reflection;

public interface IGreeter { string Greet(string name); }
public class Greeter : IGreeter { public string Greet(string name) => $"hello, {name}"; }

// A dynamic proxy: one class intercepts every method of any interface (System.Reflection.DispatchProxy)
public class LoggingProxy : DispatchProxy
{
    private object _target = null!;

    public static T Create<T>(T target) where T : class
    {
        var proxy = Create<T, LoggingProxy>();
        ((LoggingProxy)(object)proxy)._target = target;
        return proxy;
    }

    protected override object? Invoke(MethodInfo? method, object?[]? args)
    {
        Console.WriteLine($"call {method!.Name}({string.Join(", ", args!)})");
        return method.Invoke(_target, args);
    }
}

public static class Demo
{
    public static void Run()
    {
        var greeter = LoggingProxy.Create<IGreeter>(new Greeter());
        Console.WriteLine(greeter.Greet("Ann"));
    }
}
```

```python
class Greeter:
    def greet(self, name: str) -> str:
        return f"hello, {name}"


class LoggingProxy:
    """Intercepts every method of any object through __getattr__."""

    def __init__(self, target) -> None:
        self._target = target

    def __getattr__(self, name):                 # called only for attributes not found on the proxy itself
        attr = getattr(self._target, name)
        if not callable(attr):
            return attr

        def wrapper(*args):
            print(f"call {name}({', '.join(map(str, args))})")
            return attr(*args)
        return wrapper


print(LoggingProxy(Greeter()).greet("Ann"))
```

```text
call Greet(Ann)
hello, Ann
```

Вывод Python: `call greet(Ann)`, затем `hello, Ann` — то же поведение. Динамический прокси удобен, но медленнее прямого вызова и теряет проверку типов на этапе компиляции; ограничения Python — в [экспертной теории](expert.ru.md).

## Flyweight: когда он оправдан

Паттерн экономит память только тогда, когда выполнены **все** условия: объектов очень много, значительная часть их состояния одинакова и неизменяема, а внешнее состояние можно передавать снаружи. Иначе накладные расходы на фабрику и поиск превысят выигрыш. Сначала измерьте потребление памяти профилировщиком: преждевременный Flyweight усложняет код ни за чем. В .NET встроенный пример — интернирование строк (`string.Intern`), в Python — `sys.intern`.

## Facade и слои

Фасад удобен на границе слоёв и модулей: сервис приложения для UI, клиент SDK над набором HTTP-вызовов. Он не должен накапливать бизнес-логику: тогда это уже не фасад, а ещё один «управляющий» класс. Если у подсистемы несколько клиентов с разными потребностями, делайте несколько небольших фасадов, а не один универсальный.

## Как выбрать

| Ситуация | Паттерн |
|---|---|
| Сторонний код с чужим интерфейсом | Adapter |
| Два измерения вариантов (тип × способ) | Bridge |
| Иерархия «часть—целое» | Composite |
| Комбинируемое поведение (логи, кэш, сжатие) | Decorator |
| Много шагов в нескольких подсистемах для одного сценария | Facade |
| Миллионы объектов с общим состоянием | Flyweight |
| Лень, кэш, права, удалённый доступ | Proxy |

## Лучшие практики

- Держите обёртку тонкой: она делегирует, а не дублирует логику.
- Для сквозного поведения (логи, повторы, метрики) предпочитайте декораторы или перехватчики, а не код внутри бизнес-классов.
- В .NET конвейер `HttpClient` строится из `DelegatingHandler` — это Decorator/Chain: добавляйте поведение обработчиком, а не наследованием.
- Для Flyweight делайте общие объекты неизменяемыми (`record`, `frozen=True`).
- Документируйте порядок цепочки декораторов, если он важен.

## Частые ошибки

- ❌ Цепочка из десяти декораторов, которую невозможно отлаживать → ✅ ограничьте глубину и называйте обёртки понятно.
- ❌ Прокси, который меняет смысл операции (скрытые побочные эффекты) → ✅ прокси не должен менять контракт объекта.
- ❌ Фасад, который знает бизнес-правила → ✅ вынесите правила в доменные классы.
- ❌ Динамический прокси там, где хватило бы простого класса → ✅ динамика — для сквозного поведения.

## Связанные материалы

- Раньше: [базовая теория](basics.ru.md), [01 · SOLID](../01-solid/advanced.ru.md), [02 · Базовые принципы проектирования](../02-core-principles/advanced.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- Соседние паттерны: [03 · Порождающие паттерны](../03-creational-patterns/advanced.ru.md), [05 · Поведенческие паттерны, часть 1](../05-behavioral-patterns-1/overview.ru.md)
- В C#: [Внедрение зависимостей](../../../csharp/modules/13-di-config-logging/advanced.ru.md)

## Источники

- [DispatchProxy — .NET API](https://learn.microsoft.com/en-us/dotnet/api/system.reflection.dispatchproxy)
- [String.Intern — .NET API](https://learn.microsoft.com/en-us/dotnet/api/system.string.intern)
- [sys.intern — Python documentation](https://docs.python.org/3/library/sys.html#sys.intern)
- [Design Patterns (Wikipedia)](https://en.wikipedia.org/wiki/Design_Patterns)
