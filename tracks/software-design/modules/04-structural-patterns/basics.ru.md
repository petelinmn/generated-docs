---
title: "Структурные паттерны: основы"
lang: ru
track: software-design
kind: module
doc: basics
slug: 04-structural-patterns
part: 1
tags: [gof,structural-patterns,adapter,bridge,composite,decorator,facade,flyweight,proxy]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: draft
updated: 2026-12-24
---

# Структурные паттерны: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Готовые классы редко подходят друг к другу: у библиотеки платежей другой интерфейс, к вызову нужно добавить журнал и повторы, несколько подсистем хочется скрыть за одним входом. Структурные паттерны решают такие задачи композицией. Модуль разбирает адаптер, мост, компоновщик, декоратор, фасад, приспособленец и заместитель; сквозной сценарий на заказах показывает адаптер платёжного SDK, цепочку декораторов, набор товаров как компоновщик, фасад оформления заказа и ленивый заместитель. Опирается на [модуль 01](../01-solid/basics.ru.md) (открытость для расширения, зависимость от абстракций) и [модуль 02](../02-core-principles/basics.ru.md) (композиция вместо наследования).

К концу модуля читатель умеет:

- выбрать структурный паттерн по задаче;
- подключить чужой класс через адаптер к собственному интерфейсу;
- собрать цепочку декораторов и объяснить значение порядка;
- обращаться к дереву и к листу одинаково (компоновщик);
- отличить фасад от адаптера и заместителя.

## Как проверялся код

Все фрагменты запускались: C# — .NET 11 (C# 15), Python — 3.15; выводы скопированы из запусков. Различие «37 C» в C# и «37.0 C» в Python — это форматирование чисел в языках, а не расхождение в логике.

## Зачем нужны структурные паттерны

Классы почти никогда не подходят друг к другу «из коробки»: у библиотеки другой интерфейс, нужно добавить поведение, не трогая класс, дерево объектов хочется обходить одним вызовом. Структурные паттерны решают такие задачи **композицией**, а не наследованием. Они опираются на [принцип открытости/закрытости](../01-solid/basics.ru.md) и [«композицию вместо наследования»](../02-core-principles/basics.ru.md).

| Паттерн | Вопрос, на который отвечает |
|---|---|
| Adapter | как использовать класс с неподходящим интерфейсом |
| Bridge | как менять абстракцию и реализацию независимо |
| Composite | как работать с деревом так же, как с одним объектом |
| Decorator | как добавить поведение, не меняя класс и не плодя подклассы |
| Facade | как скрыть сложную подсистему за простым входом |
| Flyweight | как хранить много объектов, не тратя память |
| Proxy | как подставить объект, который контролирует доступ к настоящему |

## Adapter — приведение интерфейса

Приложение ожидает интерфейс `ITemperatureSensor` с градусами Цельсия, а сторонний класс отдаёт Фаренгейты. Адаптер реализует нужный интерфейс и внутри вызывает чужой класс:
```csharp
public class LegacySensor                        // third-party code we cannot change
{
    public double ReadFahrenheit() => 98.6;
}

public interface ITemperatureSensor              // the interface our application expects
{
    double Celsius();
}

public class SensorAdapter(LegacySensor legacy) : ITemperatureSensor
{
    public double Celsius() => Math.Round((legacy.ReadFahrenheit() - 32) * 5 / 9, 1);
}

public static class Demo
{
    public static void Run()
    {
        ITemperatureSensor sensor = new SensorAdapter(new LegacySensor());
        Console.WriteLine($"{sensor.Celsius()} C");
    }
}
```

```python
class LegacySensor:                              # third-party code we cannot change
    def read_fahrenheit(self) -> float:
        return 98.6


class SensorAdapter:                             # exposes the interface our application expects
    def __init__(self, legacy: LegacySensor) -> None:
        self._legacy = legacy

    def celsius(self) -> float:
        return round((self._legacy.read_fahrenheit() - 32) * 5 / 9, 1)


sensor = SensorAdapter(LegacySensor())
print(f"{sensor.celsius()} C")
```

```text
37 C
```

Это **адаптер объекта**: он хранит чужой объект (композиция). «Адаптер класса» через множественное наследование возможен в Python, но не в C#, где у класса один базовый класс.

## Bridge — две независимые оси

Уведомления бывают обычными и срочными, а отправляются по почте или SMS. Подклассы «срочное по почте», «срочное по SMS» и т. д. дают произведение числа вариантов. Bridge разделяет оси: абстракция (`Notification`) хранит ссылку на реализацию (`IChannel`):
```csharp
public interface IChannel { string Send(string text); }          // implementation side
public class Email : IChannel { public string Send(string text) => $"email: {text}"; }
public class Sms : IChannel { public string Send(string text) => $"sms: {text}"; }

public abstract class Notification(IChannel channel)             // abstraction side
{
    protected IChannel Channel { get; } = channel;
    public abstract string Notify(string message);
}

public class Normal(IChannel channel) : Notification(channel)
{
    public override string Notify(string message) => Channel.Send(message);
}

public class Urgent(IChannel channel) : Notification(channel)
{
    public override string Notify(string message) => Channel.Send($"URGENT! {message}");
}

public static class Demo
{
    public static void Run()
    {
        // 2 abstractions x 2 channels = 4 combinations, but only 4 classes (not 2 x 2 subclasses)
        foreach (IChannel channel in new IChannel[] { new Email(), new Sms() })
        {
            Console.WriteLine(new Normal(channel).Notify("backup done"));
            Console.WriteLine(new Urgent(channel).Notify("disk full"));
        }
    }
}
```

```python
class Email:
    def send(self, text: str) -> str:
        return f"email: {text}"


class Sms:
    def send(self, text: str) -> str:
        return f"sms: {text}"


class Normal:
    def __init__(self, channel) -> None:
        self.channel = channel

    def notify(self, message: str) -> str:
        return self.channel.send(message)


class Urgent(Normal):
    def notify(self, message: str) -> str:
        return self.channel.send(f"URGENT! {message}")


# 2 abstractions x 2 channels = 4 combinations, but only 4 classes (not 2 x 2 subclasses)
for channel in (Email(), Sms()):
    print(Normal(channel).notify("backup done"))
    print(Urgent(channel).notify("disk full"))
```

```text
email: backup done
email: URGENT! disk full
sms: backup done
sms: URGENT! disk full
```

Добавить третий канал — один новый класс, а не по подклассу на каждый тип уведомления.

## Composite — дерево как один объект

Файл и папка — «часть» и «целое». Если у обоих один интерфейс (`Size`), клиенту не нужно проверять тип, чтобы получить размер любого узла:
```csharp
public interface INode
{
    string Name { get; }
    long Size();
}

public class FileNode(string name, long size) : INode
{
    public string Name { get; } = name;
    public long Size() => size;
}

public class Folder(string name, params INode[] children) : INode
{
    public string Name { get; } = name;
    public long Size() => children.Sum(c => c.Size());           // the same call for a leaf and a composite

    public void Print(string indent = "")
    {
        Console.WriteLine($"{indent}{Name}/ ({Size()} B)");
        foreach (var child in children)
        {
            if (child is Folder folder) folder.Print(indent + "  ");
            else Console.WriteLine($"{indent}  {child.Name} ({child.Size()} B)");
        }
    }
}

public static class Demo
{
    public static void Run()
    {
        var root = new Folder("src",
            new FileNode("main.cs", 1200),
            new Folder("lib", new FileNode("a.cs", 300), new FileNode("b.cs", 450)));
        root.Print();
    }
}
```

```python
from dataclasses import dataclass, field


@dataclass
class File:
    name: str
    size_bytes: int

    def size(self) -> int:
        return self.size_bytes


@dataclass
class Folder:
    name: str
    children: list = field(default_factory=list)

    def size(self) -> int:                       # the same call for a leaf and a composite
        return sum(child.size() for child in self.children)

    def print(self, indent: str = "") -> None:
        print(f"{indent}{self.name}/ ({self.size()} B)")
        for child in self.children:
            if isinstance(child, Folder):
                child.print(indent + "  ")
            else:
                print(f"{indent}  {child.name} ({child.size()} B)")


root = Folder("src", [File("main.py", 1200), Folder("lib", [File("a.py", 300), File("b.py", 450)])])
root.print()
```

```text
src/ (1950 B)
  main.cs (1200 B)
  lib/ (750 B)
    a.cs (300 B)
    b.cs (450 B)
```

Размер папки — сумма размеров детей, и это рекурсивно. Так устроены меню, деревья интерфейса, выражения, файловые системы.

## Decorator — обёртка с тем же интерфейсом

Скидка и налог — «надстройки» над базовой ценой. Каждый декоратор реализует тот же интерфейс и оборачивает другой объект, поэтому их можно комбинировать:
```csharp
public interface IPrice { decimal Total(); }

public class BasePrice(decimal amount) : IPrice
{
    public decimal Total() => amount;
}

public abstract class PriceDecorator(IPrice inner) : IPrice    // same interface, wraps another IPrice
{
    protected IPrice Inner { get; } = inner;
    public abstract decimal Total();
}

public class Discount(IPrice inner, decimal percent) : PriceDecorator(inner)
{
    public override decimal Total() => Inner.Total() * (1 - percent / 100);
}

public class Tax(IPrice inner, decimal percent) : PriceDecorator(inner)
{
    public override decimal Total() => Inner.Total() * (1 + percent / 100);
}

public static class Demo
{
    public static void Run()
    {
        IPrice price = new BasePrice(200m);
        Console.WriteLine($"base:             {price.Total():0.00}");
        Console.WriteLine($"discount, tax:    {new Tax(new Discount(price, 10), 20).Total():0.00}");
        Console.WriteLine($"tax, discount:    {new Discount(new Tax(price, 20), 10).Total():0.00}");   // same result here
    }
}
```

```python
import functools


class BasePrice:
    def __init__(self, amount: float) -> None:
        self.amount = amount

    def total(self) -> float:
        return self.amount


class Discount:                                  # same interface, wraps another price object
    def __init__(self, inner, percent: float) -> None:
        self.inner, self.percent = inner, percent

    def total(self) -> float:
        return self.inner.total() * (1 - self.percent / 100)


class Tax:
    def __init__(self, inner, percent: float) -> None:
        self.inner, self.percent = inner, percent

    def total(self) -> float:
        return self.inner.total() * (1 + self.percent / 100)


price = BasePrice(200)
print(f"base:             {price.total():.2f}")
print(f"discount, tax:    {Tax(Discount(price, 10), 20).total():.2f}")


# Python also has the language-level decorator: a function that wraps a function
def logged(func):
    @functools.wraps(func)
    def wrapper(*args):
        result = func(*args)
        print(f"{func.__name__}{args} -> {result}")
        return result
    return wrapper


@logged
def add(a: int, b: int) -> int:
    return a + b


add(2, 3)
```

```text
base:             200.00
discount, tax:    216.00
tax, discount:    216.00
```

Вывод Python (в нём есть ещё язык-уровневый декоратор функции):

```text
base:             200.00
discount, tax:    216.00
add(2, 3) -> 5
```

В Python слово «декоратор» означает ещё и синтаксис `@logged` над функцией — это похожая идея (обёртка вокруг вызываемого объекта), но не тот же паттерн GoF: паттерн оборачивает **объекты** с общим интерфейсом. В .NET классический пример — потоки: `GZipStream` и `BufferedStream` принимают другой `Stream` и сами являются `Stream`.

## Facade — простой вход в подсистему

Чтобы оформить заказ, нужно вызвать склад, оплату и доставку в правильном порядке. Фасад прячет эту последовательность за одним методом:
```csharp
public class Inventory { public bool Reserve(string sku) { Console.WriteLine($"  inventory: reserved {sku}"); return true; } }
public class Payment { public bool Charge(decimal amount) { Console.WriteLine($"  payment: charged {amount}"); return true; } }
public class Shipping { public string Ship(string sku) { Console.WriteLine($"  shipping: sent {sku}"); return "TRACK-1"; } }

public class OrderFacade(Inventory inventory, Payment payment, Shipping shipping)
{
    // one simple call hides the order of calls and the subsystems
    public string Place(string sku, decimal price)
    {
        if (!inventory.Reserve(sku)) return "out of stock";
        if (!payment.Charge(price)) return "payment failed";
        return shipping.Ship(sku);
    }
}

public static class Demo
{
    public static void Run()
    {
        var facade = new OrderFacade(new Inventory(), new Payment(), new Shipping());
        Console.WriteLine(facade.Place("book", 12.5m));
    }
}
```

```python
class Inventory:
    def reserve(self, sku: str) -> bool:
        print(f"  inventory: reserved {sku}")
        return True


class Payment:
    def charge(self, amount: float) -> bool:
        print(f"  payment: charged {amount}")
        return True


class Shipping:
    def ship(self, sku: str) -> str:
        print(f"  shipping: sent {sku}")
        return "TRACK-1"


class OrderFacade:
    def __init__(self, inventory, payment, shipping) -> None:
        self._inventory, self._payment, self._shipping = inventory, payment, shipping

    def place(self, sku: str, price: float) -> str:
        # one simple call hides the order of calls and the subsystems
        if not self._inventory.reserve(sku):
            return "out of stock"
        if not self._payment.charge(price):
            return "payment failed"
        return self._shipping.ship(sku)


print(OrderFacade(Inventory(), Payment(), Shipping()).place("book", 12.5))
```

```text
  inventory: reserved book
  payment: charged 12.5
  shipping: sent book
TRACK-1
```

Фасад не скрывает подсистему принудительно: тот, кому нужен особый сценарий, может обратиться к `Inventory` напрямую.

## Flyweight — общее состояние

В лесу из 10 000 деревьев у многих одинаковые порода, цвет и текстура. Общее неизменяемое состояние («внутреннее») выносится в разделяемые объекты, а у каждого дерева остаются только координаты («внешнее»):
```csharp
public record TreeType(string Name, string Color, string Texture);       // shared, immutable state

public static class TreeTypes
{
    private static readonly Dictionary<string, TreeType> Cache = new();
    public static int Created => Cache.Count;

    public static TreeType Get(string name, string color) =>
        Cache.TryGetValue($"{name}/{color}", out var type)
            ? type
            : Cache[$"{name}/{color}"] = new TreeType(name, color, "texture of " + name);
}

public record Tree(int X, int Y, TreeType Type);                          // unique state + a shared reference

public static class Demo
{
    public static void Run()
    {
        var forest = new List<Tree>();
        for (int i = 0; i < 10_000; i++)
            forest.Add(new Tree(i, i * 2, TreeTypes.Get(i % 2 == 0 ? "oak" : "pine", "green")));

        Console.WriteLine($"trees: {forest.Count}, tree types created: {TreeTypes.Created}");
        Console.WriteLine($"same object: {ReferenceEquals(forest[0].Type, forest[2].Type)}");
    }
}
```

```python
from dataclasses import dataclass


@dataclass(frozen=True)
class TreeType:                                  # shared, immutable state
    name: str
    color: str
    texture: str


_cache: dict[tuple[str, str], TreeType] = {}


def tree_type(name: str, color: str) -> TreeType:
    key = (name, color)
    if key not in _cache:
        _cache[key] = TreeType(name, color, "texture of " + name)
    return _cache[key]


@dataclass
class Tree:                                      # unique state + a shared reference
    x: int
    y: int
    type: TreeType


forest = [Tree(i, i * 2, tree_type("oak" if i % 2 == 0 else "pine", "green")) for i in range(10_000)]
print(f"trees: {len(forest)}, tree types created: {len(_cache)}")
print(f"same object: {forest[0].type is forest[2].type}")
```

```text
trees: 10000, tree types created: 2
same object: True
```

Всего два объекта `TreeType` на 10 000 деревьев; `ReferenceEquals` подтверждает, что это один и тот же объект. Это фабрика с кэшем, как «простая фабрика» из [порождающих паттернов](../03-creational-patterns/basics.ru.md).

## Proxy — заместитель

Прокси имеет тот же интерфейс, что настоящий объект, и решает, **когда и как** к нему обращаться. Здесь кэширующий прокси не пускает повторные запросы к «медленному» сервису:
```csharp
public interface IWeather { string Forecast(string city); }

public class SlowWeather : IWeather
{
    public int Calls { get; private set; }
    public string Forecast(string city) { Calls++; return $"sunny in {city}"; }   // imagine a slow network call
}

public class CachingProxy(IWeather real) : IWeather             // same interface as the real service
{
    private readonly Dictionary<string, string> _cache = new();
    public string Forecast(string city)
    {
        if (!_cache.TryGetValue(city, out var value))
            _cache[city] = value = real.Forecast(city);
        return value;
    }
}

public static class Demo
{
    public static void Run()
    {
        var real = new SlowWeather();
        IWeather weather = new CachingProxy(real);
        weather.Forecast("Oslo"); weather.Forecast("Oslo"); weather.Forecast("Rome");
        Console.WriteLine($"calls to the real service: {real.Calls}");
    }
}
```

```python
import functools


class SlowWeather:
    def __init__(self) -> None:
        self.calls = 0

    def forecast(self, city: str) -> str:
        self.calls += 1                          # imagine a slow network call
        return f"sunny in {city}"


class CachingProxy:                              # same interface as the real service
    def __init__(self, real) -> None:
        self._real, self._cache = real, {}

    def forecast(self, city: str) -> str:
        if city not in self._cache:
            self._cache[city] = self._real.forecast(city)
        return self._cache[city]


real = SlowWeather()
weather = CachingProxy(real)
weather.forecast("Oslo"); weather.forecast("Oslo"); weather.forecast("Rome")
print(f"calls to the real service: {real.calls}")


# Python's own caching proxy for functions
calls = []


@functools.lru_cache(maxsize=None)
def forecast(city: str) -> str:
    calls.append(city)
    return f"sunny in {city}"


forecast("Oslo"); forecast("Oslo")
print(f"lru_cache calls: {len(calls)}")
```

```text
calls to the real service: 2
```

Вывод Python (в нём ещё встроенный кэш функций):

```text
calls to the real service: 2
lru_cache calls: 1
```

Виды прокси: **виртуальный** (откладывает создание дорогого объекта), **защищающий** (проверяет права), **удалённый** (скрывает сетевой вызов), **кэширующий** и **логирующий**. Подробности и отличие от Decorator — в [продвинутой теории](advanced.ru.md).

## Типичные ошибки новичков

- ❌ Использовать Adapter, когда достаточно переименовать метод в своём же классе → ✅ адаптер нужен для чужого кода, который менять нельзя.
- ❌ Строить иерархию подклассов «абстракция × реализация» вместо Bridge → ✅ вынести реализацию в отдельную иерархию.
- ❌ Делать Composite, в котором лист и ветвь ведут себя по-разному и клиент всё равно проверяет тип → ✅ общий интерфейс должен иметь смысл для обоих.
- ❌ Цеплять декораторы, не думая о порядке → ✅ порядок влияет на результат (см. [продвинутую теорию](advanced.ru.md)).
- ❌ Делать фасад «божественным объектом» со всей логикой → ✅ фасад только делегирует подсистемам.
- ❌ Разделять изменяемый объект как Flyweight → ✅ общее состояние неизменяемо.

## Аналогия: розетки и переходники

Вилка из другой страны не подходит к розетке — нужен переходник, не меняющий ни вилку, ни розетку (адаптер). Удлинитель с фильтром и таймером остаётся обычным удлинителем, но добавляет поведение (декоратор). Один выключатель на щитке включает свет во всей квартире (фасад). А охранник на входе пускает к настоящему офису не всех (заместитель).

```mermaid
flowchart LR
    C[client] --> I[PaymentGateway]
    I --> L[Logged decorator]
    L --> R[Retrying decorator]
    R --> A[LegacyAdapter]
    A --> S[LegacySdk]
```

## Сценарий: платёж и оформление заказа

Интерфейс `PaymentGateway` принадлежит магазину; `LegacySdk` — чужой класс с методом `make_payment(amount_eur, currency)`. `LegacyAdapter` переводит вызов `charge(cents)` в вызов SDK, `Logged` и `Retrying` — декораторы с тем же интерфейсом. `Bundle` и `Item` образуют компоновщик, `Checkout` — фасад над складом, оплатой и доставкой, `LazyReport` — ленивый заместитель. Скрипт `structural.py` использует только стандартную библиотеку (Python 3.13):

```python
from abc import ABC, abstractmethod

# Our port: what the shop needs from any payment provider.
class PaymentGateway(ABC):
    @abstractmethod
    def charge(self, cents: int) -> str: ...

# A third-party SDK with an incompatible interface (we cannot change it).
class LegacySdk:
    def make_payment(self, amount_eur: float, currency: str = "EUR") -> dict:
        return {"status": "OK", "amount": amount_eur, "cur": currency}

# Adapter: translate our call into the SDK's call.
class LegacyAdapter(PaymentGateway):
    def __init__(self, sdk): self._sdk = sdk
    def charge(self, cents):
        r = self._sdk.make_payment(cents / 100)
        return f"{r['status']}:{r['amount']:.2f}{r['cur']}"

# Decorators: same interface, extra behaviour, stackable.
class Logged(PaymentGateway):
    def __init__(self, inner, log): self._inner, self._log = inner, log
    def charge(self, cents):
        self._log.append(f"charge {cents}")
        result = self._inner.charge(cents)
        self._log.append(f"-> {result}")
        return result

class Retrying(PaymentGateway):
    def __init__(self, inner, attempts=3): self._inner, self._attempts = inner, attempts
    def charge(self, cents):
        for i in range(1, self._attempts + 1):
            try:
                return self._inner.charge(cents)
            except ConnectionError:
                if i == self._attempts:
                    raise
        raise AssertionError

class Flaky(PaymentGateway):
    def __init__(self, fail_times): self.calls, self._fail = 0, fail_times
    def charge(self, cents):
        self.calls += 1
        if self.calls <= self._fail:
            raise ConnectionError("network")
        return f"OK:{cents}"

log = []
gateway = Logged(Retrying(LegacyAdapter(LegacySdk())), log)
print("adapter+decorators:", gateway.charge(1999), "|", log)

flaky = Flaky(fail_times=2)
print("retry survives 2 failures:", Retrying(flaky).charge(500), "after", flaky.calls, "calls")
try:
    Retrying(Flaky(fail_times=5)).charge(500)
except ConnectionError as e:
    print("retry gives up:", e)

# Composite: a bundle is priced like a single item.
class Item:
    def __init__(self, name, price): self.name, self.price = name, price
    def total(self): return self.price
class Bundle:
    def __init__(self, name, parts, discount=0.0): self.name, self.parts, self.discount = name, parts, discount
    def total(self): return round(sum(p.total() for p in self.parts) * (1 - self.discount), 2)

kit = Bundle("desk kit", [Item("pen", 1.5), Item("ink", 4.0), Bundle("paper", [Item("a4", 3.0), Item("a5", 2.0)], 0.1)], 0.0)
print("composite total:", kit.total())

# Facade: one simple call over several subsystems.
class Stock:
    def reserve(self, sku): return f"reserved {sku}"
class Shipping:
    def book(self, sku): return f"shipment for {sku}"
class Checkout:
    def __init__(self, stock, shipping, gateway): self._s, self._sh, self._g = stock, shipping, gateway
    def buy(self, sku, cents): return [self._s.reserve(sku), self._g.charge(cents), self._sh.book(sku)]
print("facade:", Checkout(Stock(), Shipping(), Flaky(0)).buy("book-1", 1250))

# Proxy: lazy creation of an expensive object.
class ExpensiveReport:
    created = 0
    def __init__(self): ExpensiveReport.created += 1
    def render(self): return "report"
class LazyReport:
    def __init__(self): self._real = None
    def render(self):
        if self._real is None:
            self._real = ExpensiveReport()
        return self._real.render()
lazy = LazyReport()
print("created before use:", ExpensiveReport.created, "| render:", lazy.render(), lazy.render(), "| created after:", ExpensiveReport.created)
```

```text
adapter+decorators: OK:19.99EUR | ['charge 1999', '-> OK:19.99EUR']
retry survives 2 failures: OK:500 after 3 calls
retry gives up: network
composite total: 10.0
facade: ['reserved book-1', 'OK:1250', 'shipment for book-1']
created before use: 0 | render: report report | created after: 1
```

### Разбор

- Адаптер: магазин вызывает `charge(1999)` в центах, SDK получает `19.99` в евро; результат `OK:19.99EUR` собран из ответа SDK. Ни интерфейс магазина, ни чужой класс не менялись — изменение локализовано в `LegacyAdapter`.
- Декораторы: `Logged` и `Retrying` реализуют тот же `PaymentGateway`, поэтому вкладываются друг в друга. В журнале две записи — вызов и результат. `Retrying` пережил два сбоя (`after 3 calls`) и сдался на пятом (`retry gives up: network`), когда попыток оказалось недостаточно.
- Компоновщик: `Bundle` считает сумму так же, как `Item`, а вложенный набор «paper» со скидкой 10% входит в общую сумму: 1.5 + 4.0 + (3.0 + 2.0) × 0.9 = 10.0. Клиенту безразлично, лист перед ним или поддерево.
- Фасад: `buy` — один вызов вместо трёх; порядок «склад → оплата → доставка» известен только фасаду. Подсистемы остаются доступными напрямую. Заместитель: `ExpensiveReport` не создан до первого `render` (`created before use: 0`) и создан один раз после двух вызовов.

## Когда что использовать

| Паттерн | Подходит | Не подходит, лучше |
|---|---|---|
| адаптер | чужой интерфейс не совпадает с нужным | можно изменить сам класс |
| декоратор | поведение добавляется комбинациями | поведение одно: достаточно метода |
| компоновщик | иерархия «часть — целое» | плоский список |
| фасад | много подсистем, простой вход | нужен тонкий контроль каждой |
| заместитель | ленивость, доступ, кэш | поведение объекта нужно изменить, а не перехватить |
| мост | абстракция и реализация растут независимо | одна реализация |
| приспособленец | миллионы одинаковых объектов | мало объектов |

Сравнение: адаптер меняет интерфейс, декоратор сохраняет интерфейс и добавляет поведение, заместитель сохраняет интерфейс и контролирует доступ, фасад создаёт новый упрощённый интерфейс. Декораторы можно заменить наследованием, но тогда число подклассов растёт комбинаторно. В Python для функций есть декораторы `@`, а в ASP.NET Core ту же роль играет конвейер middleware.

## Попробуйте сами

1. Поменяйте порядок: `Retrying(Logged(flaky))`, где `flaky` падает дважды. Что окажется в журнале?
2. `Retrying(Flaky(3))` с `attempts=3`. Что произойдёт и как это исправить?
3. Чем `Checkout` отличается от `LegacyAdapter`, хотя оба оборачивают другие классы?

<details>
<summary>Ответы</summary>

1. Журнал будет `['charge 500', 'charge 500', 'charge 500', '-> OK:500']`: теперь `Logged` внутри и фиксирует каждую попытку, а при прежнем порядке — один внешний вызов. Порядок декораторов меняет смысл.
2. Все три попытки падают и выбрасывается `ConnectionError`. Увеличьте число попыток (`attempts=4` даёт `OK:1`) или исправьте причину сбоя; повторы без ограничения опасны.
3. Адаптер подгоняет один чужой интерфейс под известный, не добавляя логики; фасад объединяет несколько подсистем и задаёт новый, более простой интерфейс с собственным порядком шагов.

</details>

## Итоги

- Адаптер переводит интерфейс, декоратор добавляет поведение, заместитель контролирует доступ, фасад упрощает вход.
- Декораторы вкладываются, потому что имеют один интерфейс; порядок меняет результат.
- Компоновщик даёт одинаковую работу с деревом и листом.
- Мост и приспособленец решают редкие задачи: независимые иерархии и экономия памяти.

**Дальше:** структуру объектов мы собрали; как они обмениваются сообщениями и делят обязанности во времени — в модуле [«Поведенческие паттерны»](../05-behavioral-patterns-1/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — Decorator и Proxy, динамические прокси, выбор паттерна
- Раньше: [03 · Порождающие паттерны](../03-creational-patterns/basics.ru.md), [02 · Базовые принципы проектирования](../02-core-principles/basics.ru.md), [01 · SOLID](../01-solid/basics.ru.md)
- Следующий модуль: [05 · Поведенческие паттерны GoF, часть 1](../05-behavioral-patterns-1/overview.ru.md)
- В C#: [Основы ООП](../../../csharp/modules/04-oop-basics/basics.ru.md)

## Источники

- [Design Patterns (Wikipedia)](https://en.wikipedia.org/wiki/Design_Patterns)
- [Stream class — .NET API](https://learn.microsoft.com/en-us/dotnet/api/system.io.stream)
- [functools — Higher-order functions](https://docs.python.org/3/library/functools.html)
- [dataclasses — Data Classes](https://docs.python.org/3/library/dataclasses.html)
