---
title: "Внедрение зависимостей: основы"
lang: ru
track: software-design
kind: module
doc: basics
slug: 07-dependency-injection
part: 2
tags: [dependency-injection,inversion-of-control,ioc-container,composition-root,service-locator,lifetimes]
versions: "C# 15 (.NET 11, Microsoft.Extensions.DependencyInjection 11.0.0); Python 3.12+ (checked on 3.15)"
status: draft
updated: 2026-12-24
---

# Внедрение зависимостей: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Класс, который сам создаёт `SmtpMailer()` и читает `datetime.now()`, невозможно проверить без настоящей почты и настоящих часов, а замена зависимости требует правки класса. Внедрение зависимостей (dependency injection, DI) решает это: зависимости передаются снаружи. Модуль разбирает внедрение через конструктор, корень композиции, контейнер, время жизни служб и локатор служб как антипаттерн; сквозной сценарий на сервисе заказов показывает тест с подменами, простой контейнер и ошибку «захваченной» зависимости. Опирается на принцип инверсии зависимостей из [модуля 01](../01-solid/basics.ru.md) и на порождающие паттерны из [модуля 03](../03-creational-patterns/basics.ru.md): фабрики и Singleton, которые здесь заменяются контейнером и временем жизни.

К концу модуля читатель умеет:

- передать зависимости через конструктор и подменить их в тесте;
- указать корень композиции, где собирается граф объектов;
- различать время жизни singleton и transient;
- распознать локатор служб и объяснить его вред;
- найти захваченную зависимость.

## Как проверялся код

Все фрагменты запускались: C# — .NET 11 (C# 15) с пакетом `Microsoft.Extensions.DependencyInjection` 11.0.0, Python — 3.15; выводы скопированы из запусков. В сообщениях об ошибках убрано служебное пространство имён, в которое оборачивался каждый фрагмент.

## Зачем нужно внедрение зависимостей

Когда класс сам создаёт то, что ему нужно (`new SmtpMailer()`), он жёстко привязан к конкретному классу: в тесте нельзя подставить заглушку, а смена реализации требует правки класса. DI переворачивает это: класс **объявляет** потребность (параметр конструктора), а подставляет её внешний код. Это конкретное применение [DIP](../01-solid/basics.ru.md) и частный случай инверсии управления.

| Термин | Что означает |
|---|---|
| Инверсия зависимостей (DIP) | принцип: высокий уровень зависит от абстракции |
| Инверсия управления (IoC) | общая идея: поток управления у каркаса, а не у вашего кода |
| Внедрение зависимостей (DI) | приём: зависимости передаются снаружи |
| Контейнер (IoC-container) | инструмент автосборки графа объектов |

## Внедрение через конструктор

Слева — класс, который создаёт зависимость сам (в тесте всегда уйдёт настоящее письмо), справа — класс, получающий её снаружи:
```csharp
public class SmtpMailer { public string Send(string to) => $"smtp -> {to}"; }

public class SignupBad                                    // creates its own dependency: cannot be replaced
{
    private readonly SmtpMailer _mailer = new();
    public string Register(string email) => _mailer.Send(email);
}

public interface IMailer { string Send(string to); }
public class Smtp : IMailer { public string Send(string to) => $"smtp -> {to}"; }
public class FakeMailer : IMailer
{
    public List<string> Sent { get; } = new();
    public string Send(string to) { Sent.Add(to); return "fake"; }
}

public class SignupGood(IMailer mailer)                    // the dependency comes from outside (constructor injection)
{
    public string Register(string email) => mailer.Send(email);
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine(new SignupBad().Register("a@x.io"));          // always real SMTP, even in a test
        var fake = new FakeMailer();
        new SignupGood(fake).Register("a@x.io");                        // a test passes a fake
        Console.WriteLine($"fake got: {string.Join(",", fake.Sent)}");
        Console.WriteLine(new SignupGood(new Smtp()).Register("a@x.io"));
    }
}
```

```python
class Smtp:
    def send(self, to: str) -> str:
        return f"smtp -> {to}"


class SignupBad:
    def __init__(self) -> None:
        self._mailer = Smtp()                    # creates its own dependency: cannot be replaced

    def register(self, email: str) -> str:
        return self._mailer.send(email)


class FakeMailer:
    def __init__(self) -> None:
        self.sent = []

    def send(self, to: str) -> str:
        self.sent.append(to)
        return "fake"


class SignupGood:
    def __init__(self, mailer) -> None:          # the dependency comes from outside (constructor injection)
        self._mailer = mailer

    def register(self, email: str) -> str:
        return self._mailer.send(email)


print(SignupBad().register("a@x.io"))            # always real SMTP, even in a test
fake = FakeMailer()
SignupGood(fake).register("a@x.io")              # a test passes a fake
print(f"fake got: {','.join(fake.sent)}")
print(SignupGood(Smtp()).register("a@x.io"))
```

```text
smtp -> a@x.io
fake got: a@x.io
smtp -> a@x.io
```

Тест передаёт `FakeMailer` и проверяет, что письмо «отправлено», не трогая сеть. Конструктор — лучшее место для обязательных зависимостей: объект нельзя создать в неполном состоянии.

## Корень композиции

Конкретные классы нужно где-то выбрать и соединить. Это делается **один раз, у входа в приложение** — в корне композиции. Остальной код знает только интерфейсы:
```csharp
public interface IClock { DateTime Now { get; } }
public class FixedClock : IClock { public DateTime Now => new(2026, 1, 1); }

public interface IRepo { void Save(string item); }
public class ConsoleRepo(IClock clock) : IRepo
{
    public void Save(string item) => Console.WriteLine($"saved '{item}' at {clock.Now:yyyy-MM-dd}");
}

public class OrderService(IRepo repo)
{
    public void Place(string item) => repo.Save(item);
}

public static class Demo
{
    public static void Run()
    {
        // the composition root: the one place that knows concrete classes and wires the graph
        IClock clock = new FixedClock();
        IRepo repo = new ConsoleRepo(clock);
        var service = new OrderService(repo);

        service.Place("book");
    }
}
```

```python
from datetime import date


class FixedClock:
    def today(self) -> date:
        return date(2026, 1, 1)


class ConsoleRepo:
    def __init__(self, clock) -> None:
        self._clock = clock

    def save(self, item: str) -> None:
        print(f"saved '{item}' at {self._clock.today():%Y-%m-%d}")


class OrderService:
    def __init__(self, repo) -> None:
        self._repo = repo

    def place(self, item: str) -> None:
        self._repo.save(item)


def main() -> None:
    # the composition root: the one place that knows concrete classes and wires the graph
    clock = FixedClock()
    repo = ConsoleRepo(clock)
    service = OrderService(repo)
    service.place("book")


main()
```

```text
saved 'book' at 2026-01-01
```

Это «DI без контейнера» (pure DI): для небольших программ достаточно. Когда граф растёт, сборку поручают контейнеру.

## Контейнер

Контейнер получает регистрации «интерфейс → реализация» и сам строит граф, подставляя зависимости в конструкторы. Тот же граф через встроенный контейнер .NET:
```csharp
using Microsoft.Extensions.DependencyInjection;

public interface IClock { DateTime Now { get; } }
public class FixedClock : IClock { public DateTime Now => new(2026, 1, 1); }
public interface IRepo { void Save(string item); }
public class ConsoleRepo(IClock clock) : IRepo
{
    public void Save(string item) => Console.WriteLine($"saved '{item}' at {clock.Now:yyyy-MM-dd}");
}
public class OrderService(IRepo repo) { public void Place(string item) => repo.Save(item); }

public static class Demo
{
    public static void Run()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IClock, FixedClock>();
        services.AddScoped<IRepo, ConsoleRepo>();
        services.AddTransient<OrderService>();

        using var provider = services.BuildServiceProvider();
        using var scope = provider.CreateScope();
        scope.ServiceProvider.GetRequiredService<OrderService>().Place("book");   // the container builds the whole graph
    }
}
```

```text
saved 'book' at 2026-01-01
```

`GetRequiredService<OrderService>()` сам построил `OrderService → ConsoleRepo → FixedClock`. В Python стандартного контейнера нет; маленький пример со своей реализацией (одиночка и временная служба):

```python
class Container:
    """A tiny container: factories registered per name, singleton or transient."""

    def __init__(self) -> None:
        self._factories, self._singletons = {}, {}

    def register(self, name: str, factory, singleton: bool = False) -> None:
        self._factories[name] = (factory, singleton)

    def resolve(self, name: str):
        factory, singleton = self._factories[name]
        if not singleton:
            return factory(self)
        if name not in self._singletons:
            self._singletons[name] = factory(self)
        return self._singletons[name]


class Repo:
    created = 0

    def __init__(self) -> None:
        Repo.created += 1


class Service:
    def __init__(self, repo: Repo) -> None:
        self.repo = repo


c = Container()
c.register("repo", lambda c: Repo(), singleton=True)
c.register("service", lambda c: Service(c.resolve("repo")))      # transient: a new Service every time

a, b = c.resolve("service"), c.resolve("service")
print(f"services differ: {a is not b}, repo shared: {a.repo is b.repo}, repos created: {Repo.created}")
```

```text
services differ: True, repo shared: True, repos created: 1
```

## Время жизни служб

| Время жизни | Экземпляр | Типичный пример |
|---|---|---|
| Singleton | один на всё приложение | кэш, конфигурация, клиент HTTP |
| Scoped | один на область (в вебе — на запрос) | контекст базы данных |
| Transient | новый при каждом запросе | лёгкие службы без состояния |
```csharp
using Microsoft.Extensions.DependencyInjection;

public class Counter { private static int _next; public int Id { get; } = ++_next; }
public class SingletonSvc : Counter;
public class ScopedSvc : Counter;
public class TransientSvc : Counter;

public static class Demo
{
    public static void Run()
    {
        var services = new ServiceCollection();
        services.AddSingleton<SingletonSvc>();
        services.AddScoped<ScopedSvc>();
        services.AddTransient<TransientSvc>();
        using var provider = services.BuildServiceProvider();

        for (int request = 1; request <= 2; request++)
        {
            using var scope = provider.CreateScope();          // one scope ~ one web request
            var sp = scope.ServiceProvider;
            Console.WriteLine($"request {request}: singleton={sp.GetRequiredService<SingletonSvc>().Id} " +
                $"scoped={sp.GetRequiredService<ScopedSvc>().Id}/{sp.GetRequiredService<ScopedSvc>().Id} " +
                $"transient={sp.GetRequiredService<TransientSvc>().Id}/{sp.GetRequiredService<TransientSvc>().Id}");
        }
    }
}
```

```text
request 1: singleton=1 scoped=2/2 transient=3/4
request 2: singleton=1 scoped=5/5 transient=6/7
```

Singleton получил номер 1 в обоих запросах. Scoped-служба внутри запроса одна (`2/2`, затем `5/5`), а в новом запросе новая. Transient каждый раз новый (`3/4`, `6/7`). Номера идут сквозные, потому что счётчик общий.

## Локатор служб — антипаттерн

Локатор служб — глобальный реестр, из которого класс сам достаёт нужное (`Locator.Get<IMailer>()`). Он выглядит как DI, но прячет зависимости:
```csharp
public interface IMailer { string Send(string to); }
public class Smtp : IMailer { public string Send(string to) => $"smtp -> {to}"; }

public static class Locator                                  // a static registry: the anti-pattern
{
    private static readonly Dictionary<Type, object> Items = new();
    public static void Register<T>(T item) where T : notnull => Items[typeof(T)] = item;
    public static T Get<T>() => (T)Items[typeof(T)];
}

public class SignupViaLocator
{
    public string Register(string email) => Locator.Get<IMailer>().Send(email);   // the dependency is invisible
}

public class SignupViaConstructor(IMailer mailer)
{
    public string Register(string email) => mailer.Send(email);                   // the dependency is explicit
}

public static class Demo
{
    public static void Run()
    {
        var service = new SignupViaLocator();                 // compiles and constructs without complaint...
        try { service.Register("a@x.io"); }
        catch (KeyNotFoundException) { Console.WriteLine("locator: fails only at run time, deep inside the method"); }

        Locator.Register<IMailer>(new Smtp());
        Console.WriteLine(service.Register("a@x.io"));
        // SignupViaConstructor cannot even be created without a mailer: the compiler enforces it
        Console.WriteLine(new SignupViaConstructor(new Smtp()).Register("b@x.io"));
    }
}
```

```python
class Smtp:
    def send(self, to: str) -> str:
        return f"smtp -> {to}"


_registry: dict[str, object] = {}                        # a global registry: the anti-pattern


class SignupViaLocator:
    def register(self, email: str) -> str:
        return _registry["mailer"].send(email)           # the dependency is invisible


class SignupViaConstructor:
    def __init__(self, mailer) -> None:
        self._mailer = mailer                            # the dependency is explicit

    def register(self, email: str) -> str:
        return self._mailer.send(email)


service = SignupViaLocator()                             # constructs without complaint...
try:
    service.register("a@x.io")
except KeyError:
    print("locator: fails only at run time, deep inside the method")

_registry["mailer"] = Smtp()
print(service.register("a@x.io"))
try:
    SignupViaConstructor()                               # ...while the explicit one reports it immediately
except TypeError as e:
    print(f"constructor: {e}")
```

```text
locator: fails only at run time, deep inside the method
smtp -> a@x.io
smtp -> b@x.io
```

Вывод Python:

```text
locator: fails only at run time, deep inside the method
smtp -> a@x.io
constructor: SignupViaConstructor.__init__() missing 1 required positional argument: 'mailer'
```

Класс с локатором **создаётся без ошибок** и падает лишь при вызове, глубоко внутри метода; из сигнатуры не видно, что ему нужен `IMailer`. Класс с конструктором сообщает о проблеме сразу (в C# — на этапе компиляции, в Python — при создании). Подробнее — в модуле об антипаттернах (запланирован в дорожной карте трека).

## Типичные ошибки новичков

- ❌ `new` зависимостей внутри бизнес-класса → ✅ параметр конструктора.
- ❌ Вызывать `GetService` из бизнес-кода или передавать контейнер в классы → ✅ получать готовые зависимости в конструкторе.
- ❌ Зарегистрировать службу с состоянием как singleton без потокобезопасности → ✅ выбрать подходящее время жизни.
- ❌ Конструктор с семью параметрами → ✅ разделить класс.
- ❌ Собирать граф в нескольких местах → ✅ один корень композиции.

## Аналогия: сборка компьютера

Материнская плата не выплавляет себе процессор, а принимает любой совместимый в разъём (внедрение через конструктор). Сборщик, который подбирает детали и вставляет их, — корень композиции. Склад деталей, выдающий новую или уже знакомую деталь по запросу, — контейнер. Если плата сама лезет на склад за видеокартой, когда ей понадобится, — это локатор служб: по виду платы не понять, что ей нужно.

```mermaid
flowchart TD
    R[composition root] --> C[container]
    C --> OS[OrderService]
    C --> CL[Clock: singleton]
    C --> M[Mailer: singleton]
    OS --> CL
    OS --> M
```

## Сценарий: сервис заказов и контейнер

`OrderService` получает `Clock` и `Mailer` в конструкторе; в тесте вместо них `FixedClock` и `FakeMailer`. Класс `Container` — минимальный контейнер с двумя временами жизни: `singleton` создаёт объект один раз, `transient` — при каждом запросе. `HiddenService` показывает локатор, а последняя строка — захваченную зависимость. Скрипт `di.py` использует только стандартную библиотеку (Python 3.13):

```python
from abc import ABC, abstractmethod
from itertools import count

class Clock(ABC):
    @abstractmethod
    def now(self) -> str: ...
class SystemClock(Clock):
    def now(self): return "2026-01-01"
class FixedClock(Clock):
    def __init__(self, v): self.v = v
    def now(self): return self.v

class Mailer(ABC):
    @abstractmethod
    def send(self, to, text): ...
class FakeMailer(Mailer):
    def __init__(self): self.sent = []
    def send(self, to, text): self.sent.append((to, text))

# Constructor injection: dependencies are visible in the signature.
class OrderService:
    def __init__(self, clock: Clock, mailer: Mailer):
        self._clock, self._mailer = clock, mailer
    def place(self, user):
        self._mailer.send(user, f"order placed {self._clock.now()}")

mailer = FakeMailer()
OrderService(FixedClock("2030-05-05"), mailer).place("ann")
print("test with fakes:", mailer.sent)

# Composition root + a minimal container with lifetimes.
class Container:
    def __init__(self): self._reg = {}; self._singletons = {}
    def singleton(self, key, factory): self._reg[key] = ("singleton", factory)
    def transient(self, key, factory): self._reg[key] = ("transient", factory)
    def get(self, key):
        kind, factory = self._reg[key]
        if kind == "transient":
            return factory(self)
        if key not in self._singletons:
            self._singletons[key] = factory(self)
        return self._singletons[key]

ids = count(1)
class RequestContext:
    def __init__(self): self.id = next(ids)

c = Container()
c.singleton(Clock, lambda c: SystemClock())
c.singleton(Mailer, lambda c: FakeMailer())
c.transient(OrderService, lambda c: OrderService(c.get(Clock), c.get(Mailer)))
c.transient(RequestContext, lambda c: RequestContext())
a, b = c.get(OrderService), c.get(OrderService)
print("transient differs:", a is not b, "| singleton shared:", c.get(Mailer) is c.get(Mailer))
a.place("bob")
print("shared mailer saw:", c.get(Mailer).sent)
print("request ids:", c.get(RequestContext).id, c.get(RequestContext).id)

# Service locator: the dependency is hidden inside the method.
LOCATOR = {}
class HiddenService:
    def place(self, user):
        LOCATOR["mailer"].send(user, "hi")
try:
    HiddenService().place("eve")
except KeyError as e:
    print("locator fails late:", e)
try:
    OrderService()
except TypeError as e:
    print("constructor fails early:", str(e)[:60])

# Captive dependency: a singleton holding a per-request object.
c.singleton("report", lambda c: c.get(RequestContext))
print("captive ids:", c.get("report").id, c.get("report").id)
```

```text
test with fakes: [('ann', 'order placed 2030-05-05')]
transient differs: True | singleton shared: True
shared mailer saw: [('bob', 'order placed 2026-01-01')]
request ids: 1 2
locator fails late: 'mailer'
constructor fails early: OrderService.__init__() missing 2 required positional argume
captive ids: 3 3
```

### Разбор

- Тест: сервис получил фиксированные часы и поддельную почту, поэтому результат детерминирован (`order placed 2030-05-05`) и письмо проверяется без сети. Это и есть выигрыш от DI.
- Контейнер и корень композиции: все регистрации стоят в одном месте, `OrderService` — transient (`transient differs: True`), а `Mailer` — singleton (`singleton shared: True`), поэтому письмо, отправленное через сервис, видно в общем почтовом ящике (`shared mailer saw`). Транзиентные `RequestContext` получили разные номера (`1 2`).
- Локатор: `HiddenService()` создаётся без ошибок и падает только в момент вызова (`locator fails late: 'mailer'`), а `OrderService()` без аргументов отвергается сразу (`constructor fails early`). По конструктору видно, что нужно классу; у локатора зависимость скрыта в теле метода.
- Захваченная зависимость: `report` зарегистрирован как singleton и держит `RequestContext`, который задуман на один запрос; оба обращения возвращают номер `3 3`, то есть устаревший контекст живёт всё время работы приложения. Правило: объект не должен жить дольше своих зависимостей.

## Когда что использовать

| Подход | Подходит | Не подходит, лучше |
|---|---|---|
| внедрение через конструктор | обязательные зависимости | необязательные: параметр со значением по умолчанию |
| контейнер | большой граф объектов | маленькая программа: ручная сборка в корне |
| singleton | дорогой общий объект без состояния запроса | объект хранит данные запроса |
| transient | лёгкий объект со своим состоянием | дорогое создание |
| локатор служб | почти никогда (унаследованный код) | во всех новых классах: внедрение |

Сравнение: ручная сборка в корне проще контейнера и годится для небольших приложений; готовые контейнеры (встроенный в ASP.NET Core, `dependency-injector` и `punq` в Python) добавляют области видимости и проверку графа. Паттерн «фабрика» из [модуля 03](../03-creational-patterns/basics.ru.md) нужен, когда объект создаётся по ходу работы, а не при старте.

## Попробуйте сами

1. Зарегистрируйте `Mailer` как `transient` и проверьте `c.get(Mailer).sent` после `place`. Что увидите?
2. Пусть `A` требует `B`, а `B` требует `A` (оба singleton). Что произойдёт при `get("A")`?
3. Как в тесте проверить, что письмо ушло ровно один раз?

<details>
<summary>Ответы</summary>

1. Пустой список `[]`: сервис получил один экземпляр почты, а вы запросили другой. Состояние, которое должно быть общим, нельзя делать transient.
2. `RecursionError`: цикл зависимостей не разрешается. Выход — выделить общую часть в третий класс или передавать событие вместо ссылки.
3. Передать `FakeMailer` и проверить `len(mailer.sent) == 1`: поддельная реализация записывает вызовы.

</details>

## Итоги

- Зависимости передаются снаружи, обычно через конструктор.
- Граф объектов собирается в одном месте — корне композиции.
- Контейнер управляет временем жизни: singleton и transient; объект не должен жить дольше зависимостей.
- Локатор служб скрывает зависимости и роняет программу поздно.

**Дальше:** код можно собирать и подменять; как узнать, что он пора менять, и безопасно улучшать — в модуле [«Запахи кода и рефакторинг»](../08-code-smells-and-refactoring/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — захваченные зависимости, циклы, несколько реализаций
- Раньше: [01 · SOLID](../01-solid/basics.ru.md), [03 · Порождающие паттерны](../03-creational-patterns/basics.ru.md)
- Следующий модуль: [08 · Запахи кода и рефакторинг](../08-code-smells-and-refactoring/overview.ru.md)
- В C#: [Внедрение зависимостей, конфигурация, логирование](../../../csharp/modules/13-di-config-logging/basics.ru.md)

## Источники

- [Dependency injection — .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection)
- [Dependency injection guidelines — .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/guidelines)
- [Inversion of Control Containers and the Dependency Injection pattern (Fowler)](https://martinfowler.com/articles/injection.html)
