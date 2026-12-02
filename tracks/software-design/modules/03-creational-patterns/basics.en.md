---
title: "Creational patterns: basics"
lang: en
track: software-design
kind: module
doc: basics
slug: 03-creational-patterns
part: 1
tags: [gof,creational-patterns,singleton,factory-method,abstract-factory,builder,prototype]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Creational patterns: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## How the code was verified

All fragments were run: C# on .NET 11 (C# 15), Python on 3.15; the outputs are copied from the runs.

## Why creational patterns exist

While an object is created with `new` in ten places, changing the implementation, adding a parameter or substituting it in a test needs edits in all ten. Creational patterns move creation into one place behind an abstraction. This is a concrete application of [DIP](../01-solid/basics.en.md#d--depend-on-abstractions) and [SRP](../01-solid/basics.en.md#s--one-reason-to-change): creation is a separate responsibility.

| Pattern | The question it answers |
|---|---|
| Singleton | how to guarantee a single instance |
| Factory Method | how to let subclasses choose which product to create |
| Abstract Factory | how to create a matching family of products |
| Builder | how to assemble a complex object step by step |
| Prototype | how to create a new object by copying a ready one |

## A simple factory (not GoF)

The most common "factory" is a function or a registry that chooses a class by a parameter. The caller gets an object through an abstraction and does not know which class was used:
```csharp
public interface IExporter { string Export(IEnumerable<string> rows); }
public class CsvExporter : IExporter { public string Export(IEnumerable<string> rows) => string.Join(",", rows); }
public class JsonExporter : IExporter { public string Export(IEnumerable<string> rows) => "[" + string.Join(",", rows.Select(r => $"\"{r}\"")) + "]"; }

// Not a GoF pattern, but the most common "factory" in practice: a registry of creators.
public static class Exporters
{
    private static readonly Dictionary<string, Func<IExporter>> _creators = new()
    {
        ["csv"] = () => new CsvExporter(),
        ["json"] = () => new JsonExporter(),
    };

    public static IExporter Create(string format) =>
        _creators.TryGetValue(format, out var create) ? create() : throw new ArgumentException($"unknown format '{format}'");
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine(Exporters.Create("json").Export(new[] { "x", "y" }));
        try { Exporters.Create("xml"); } catch (ArgumentException e) { Console.WriteLine(e.Message); }
    }
}
```

```python
class CsvExporter:
    def export(self, rows):
        return ",".join(rows)


class JsonExporter:
    def export(self, rows):
        return "[" + ",".join(f'"{r}"' for r in rows) + "]"


# Not a GoF pattern, but the most common "factory" in practice: a registry of creators.
_creators = {"csv": CsvExporter, "json": JsonExporter}


def create_exporter(fmt: str):
    try:
        return _creators[fmt]()
    except KeyError:
        raise ValueError(f"unknown format '{fmt}'") from None


print(create_exporter("json").export(["x", "y"]))
try:
    create_exporter("xml")
except ValueError as e:
    print(e)
```

```text
["x","y"]
unknown format 'xml'
```

## Singleton — a single instance

It guarantees that a class has no more than one instance and gives global access to it. A counter-example first: a static counter is shared mutable state that "leaks" between tests:
```csharp
public class Counter
{
    public static int Value;                               // global mutable state
}

public static class Demo
{
    static void Increment() => Counter.Value++;

    public static void Run()
    {
        Increment(); Increment();
        Console.WriteLine($"after test A: {Counter.Value}");
        // "Test B" expects a fresh counter but inherits the leftovers of test A.
        Console.WriteLine($"test B starts with: {Counter.Value}");
    }
}
```

```python
class Counter:
    value = 0                                             # global mutable state


def increment():
    Counter.value += 1


increment()
increment()
print("after test A:", Counter.value)
# "Test B" expects a fresh counter but inherits the leftovers of test A.
print("test B starts with:", Counter.value)
```

```text
after test A: 2
test B starts with: 2
```

A classic Singleton with lazy creation and protection against races; next to it is shown that in an application it is better to pass the object (or its interface) than to reach for static access:
```csharp
// A classic thread-safe lazy Singleton: Lazy<T> does the locking for us.
public sealed class AppClock
{
    private static readonly Lazy<AppClock> _instance = new(() => new AppClock());
    public static AppClock Instance => _instance.Value;

    public int Created { get; } = Interlocked.Increment(ref _count);
    private static int _count;
    private AppClock() { }

    public string Now() => "12:00";
}

// In applications, prefer one instance managed by the container, not a static: easy to replace in tests.
public interface IClock { string Now(); }
public class FixedClock : IClock { public string Now() => "12:00"; }

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine($"same instance: {ReferenceEquals(AppClock.Instance, AppClock.Instance)}");
        var results = new bool[8];
        Parallel.For(0, 8, i => results[i] = ReferenceEquals(AppClock.Instance, AppClock.Instance));
        Console.WriteLine($"created once under 8 threads: {AppClock.Instance.Created == 1}");
    }
}
```

```python
import threading


class AppClock:
    _instance = None
    _lock = threading.Lock()

    def __new__(cls):
        if cls._instance is None:                         # double-checked locking
            with cls._lock:
                if cls._instance is None:
                    cls._instance = super().__new__(cls)
        return cls._instance

    def now(self):
        return "12:00"


print("same instance:", AppClock() is AppClock())

# In Python the simplest singleton is a module: it is imported once, and `import` is thread-safe.
# For tests, pass the object in instead of importing the global.
class FixedClock:
    def now(self):
        return "12:00"


def report(clock):
    return f"report at {clock.now()}"


print(report(FixedClock()))
```

```text
same instance: True
created once under 8 threads: True
```

In C# thread-safe lazy creation is done by `Lazy<T>`; in Python a module is the simplest singleton (it is executed once, at the first import). Details and criticism are in the [advanced theory](advanced.en.md#singleton-against-dependency-injection).

## Factory Method — a subclass chooses the product

The base class describes an algorithm (`Build`), and which exporter to create is decided by a subclass:
```csharp
public interface IExporter { string Export(IEnumerable<string> rows); }
public class CsvExporter : IExporter { public string Export(IEnumerable<string> rows) => string.Join(",", rows); }
public class JsonExporter : IExporter { public string Export(IEnumerable<string> rows) => "[" + string.Join(",", rows.Select(r => $"\"{r}\"")) + "]"; }

// Factory Method: the base class fixes the algorithm, subclasses choose the product.
public abstract class Report
{
    protected abstract IExporter CreateExporter();

    public string Build(IEnumerable<string> rows) => "report: " + CreateExporter().Export(rows);
}

public class CsvReport : Report { protected override IExporter CreateExporter() => new CsvExporter(); }
public class JsonReport : Report { protected override IExporter CreateExporter() => new JsonExporter(); }

public static class Demo
{
    public static void Run()
    {
        var rows = new[] { "a", "b", "c" };
        Console.WriteLine(new CsvReport().Build(rows));
        Console.WriteLine(new JsonReport().Build(rows));
    }
}
```

```python
from abc import ABC, abstractmethod


class Exporter(ABC):
    @abstractmethod
    def export(self, rows): ...


class CsvExporter(Exporter):
    def export(self, rows):
        return ",".join(rows)


class JsonExporter(Exporter):
    def export(self, rows):
        return "[" + ",".join(f'"{r}"' for r in rows) + "]"


class Report(ABC):                                        # Factory Method: subclasses choose the product
    @abstractmethod
    def create_exporter(self) -> Exporter: ...

    def build(self, rows):
        return "report: " + self.create_exporter().export(rows)


class CsvReport(Report):
    def create_exporter(self):
        return CsvExporter()


class JsonReport(Report):
    def create_exporter(self):
        return JsonExporter()


rows = ["a", "b", "c"]
print(CsvReport().build(rows))
print(JsonReport().build(rows))
```

```text
report: a,b,c
report: ["a","b","c"]
```

The pattern is useful when a general algorithm is fixed and the created step varies. If subclasses are needed only for choosing a product, a simple factory or a function is enough.

## Abstract Factory — a family of matching products

A factory creates a whole set of related objects: a button and a checkbox of one theme. The client does not mention concrete classes, so elements of different families cannot be mixed:
```csharp
public interface IButton { string Render(); }
public interface ICheckbox { string Render(); }

// Abstract Factory: one factory creates a whole family of matching products.
public interface IThemeFactory
{
    IButton CreateButton();
    ICheckbox CreateCheckbox();
}

public class LightButton : IButton { public string Render() => "[ light button ]"; }
public class LightCheckbox : ICheckbox { public string Render() => "[ ] light checkbox"; }
public class DarkButton : IButton { public string Render() => "[ dark button ]"; }
public class DarkCheckbox : ICheckbox { public string Render() => "[x] dark checkbox"; }

public class LightTheme : IThemeFactory
{
    public IButton CreateButton() => new LightButton();
    public ICheckbox CreateCheckbox() => new LightCheckbox();
}

public class DarkTheme : IThemeFactory
{
    public IButton CreateButton() => new DarkButton();
    public ICheckbox CreateCheckbox() => new DarkCheckbox();
}

public static class Demo
{
    // The client never mentions a concrete class, so products of different families cannot be mixed.
    static void RenderForm(IThemeFactory theme)
    {
        Console.WriteLine(theme.CreateButton().Render());
        Console.WriteLine(theme.CreateCheckbox().Render());
    }

    public static void Run()
    {
        RenderForm(new LightTheme());
        RenderForm(new DarkTheme());
    }
}
```

```python
from typing import Protocol


class Button(Protocol):
    def render(self) -> str: ...


class Checkbox(Protocol):
    def render(self) -> str: ...


class ThemeFactory(Protocol):                             # Abstract Factory: a family of matching products
    def create_button(self) -> Button: ...
    def create_checkbox(self) -> Checkbox: ...


class LightButton:
    def render(self): return "[ light button ]"


class LightCheckbox:
    def render(self): return "[ ] light checkbox"


class DarkButton:
    def render(self): return "[ dark button ]"


class DarkCheckbox:
    def render(self): return "[x] dark checkbox"


class LightTheme:
    def create_button(self): return LightButton()
    def create_checkbox(self): return LightCheckbox()


class DarkTheme:
    def create_button(self): return DarkButton()
    def create_checkbox(self): return DarkCheckbox()


def render_form(theme: ThemeFactory) -> None:             # never mentions a concrete class
    print(theme.create_button().render())
    print(theme.create_checkbox().render())


render_form(LightTheme())
render_form(DarkTheme())
```

```text
[ light button ]
[ ] light checkbox
[ dark button ]
[x] dark checkbox
```

## Builder — step-by-step assembly

When an object has many parameters, some are optional and there are validity rules, a constructor with ten arguments is unreadable. A builder accumulates values, validates them at `Build()` and yields an immutable object:
```csharp
public record HttpRequest(string Method, string Url, IReadOnlyDictionary<string, string> Headers, string? Body, int TimeoutSeconds);

public class HttpRequestBuilder
{
    private string _method = "GET", _url = "";
    private readonly Dictionary<string, string> _headers = new();
    private string? _body;
    private int _timeout = 30;

    public HttpRequestBuilder Method(string method) { _method = method; return this; }
    public HttpRequestBuilder Url(string url) { _url = url; return this; }
    public HttpRequestBuilder Header(string name, string value) { _headers[name] = value; return this; }
    public HttpRequestBuilder Body(string body) { _body = body; return this; }
    public HttpRequestBuilder Timeout(int seconds) { _timeout = seconds; return this; }

    public HttpRequest Build()                              // validate once, produce an immutable object
    {
        if (_url == "") throw new InvalidOperationException("url is required");
        if (_method == "GET" && _body is not null) throw new InvalidOperationException("GET cannot have a body");
        return new HttpRequest(_method, _url, new Dictionary<string, string>(_headers), _body, _timeout);
    }
}

public static class Demo
{
    public static void Run()
    {
        var request = new HttpRequestBuilder()
            .Method("POST").Url("https://api.example.com/orders")
            .Header("Content-Type", "application/json").Body("{\"id\":1}").Timeout(10)
            .Build();
        Console.WriteLine($"{request.Method} {request.Url} timeout={request.TimeoutSeconds}s body={request.Body}");

        try { new HttpRequestBuilder().Method("GET").Url("https://x").Body("oops").Build(); }
        catch (InvalidOperationException e) { Console.WriteLine($"rejected: {e.Message}"); }
    }
}
```

```python
from dataclasses import dataclass, field


@dataclass(frozen=True)
class HttpRequest:
    method: str
    url: str
    headers: dict = field(default_factory=dict)
    body: str | None = None
    timeout: int = 30


class HttpRequestBuilder:
    def __init__(self):
        self._method, self._url, self._headers, self._body, self._timeout = "GET", "", {}, None, 30

    def method(self, value):
        self._method = value
        return self

    def url(self, value):
        self._url = value
        return self

    def header(self, name, value):
        self._headers[name] = value
        return self

    def body(self, value):
        self._body = value
        return self

    def timeout(self, seconds):
        self._timeout = seconds
        return self

    def build(self) -> HttpRequest:                       # validate once, produce an immutable object
        if not self._url:
            raise ValueError("url is required")
        if self._method == "GET" and self._body is not None:
            raise ValueError("GET cannot have a body")
        return HttpRequest(self._method, self._url, dict(self._headers), self._body, self._timeout)


request = (HttpRequestBuilder().method("POST").url("https://api.example.com/orders")
           .header("Content-Type", "application/json").body('{"id":1}').timeout(10).build())
print(f"{request.method} {request.url} timeout={request.timeout}s body={request.body}")

try:
    HttpRequestBuilder().method("GET").url("https://x").body("oops").build()
except ValueError as e:
    print("rejected:", e)

# In Python keyword arguments with defaults often replace a builder:
print(HttpRequest("POST", "https://api.example.com/orders", body="{}", timeout=10))
```

```text
POST https://api.example.com/orders timeout=10s body={"id":1}
rejected: GET cannot have a body
```

Validation is in one place and the object is immutable after the build. In Python the last line shows a common replacement: named arguments with defaults.

## Prototype — copying a specimen

A new object is obtained by copying an existing one. The main decision is what to copy deeply. A shallow copy shares nested objects with the original:
```csharp
public class Address { public string City = ""; }

public class Document : ICloneable
{
    public string Title = "";
    public List<string> Tags = new();
    public Address Address = new();

    public Document ShallowCopy() => (Document)MemberwiseClone();           // shares Tags and Address

    public Document DeepCopy() => new()                                     // copies what must not be shared
    {
        Title = Title,
        Tags = new List<string>(Tags),
        Address = new Address { City = Address.City },
    };

    public object Clone() => DeepCopy();
}

public static class Demo
{
    public static void Run()
    {
        var original = new Document { Title = "Template", Tags = { "draft" }, Address = { City = "Riga" } };

        var shallow = original.ShallowCopy();
        shallow.Tags.Add("shared?");
        shallow.Address.City = "Oslo";
        Console.WriteLine($"after editing the shallow copy: original tags=[{string.Join(",", original.Tags)}], city={original.Address.City}");

        var deep = (Document)new Document { Title = "Template", Tags = { "draft" }, Address = { City = "Riga" } }.Clone();
        deep.Tags.Add("own");
        Console.WriteLine($"deep copy tags=[{string.Join(",", deep.Tags)}]");
    }
}
```

```python
import copy
from dataclasses import dataclass, field


@dataclass
class Address:
    city: str = ""


@dataclass
class Document:
    title: str = ""
    tags: list = field(default_factory=list)
    address: Address = field(default_factory=Address)


original = Document("Template", ["draft"], Address("Riga"))

shallow = copy.copy(original)                             # shares tags and address
shallow.tags.append("shared?")
shallow.address.city = "Oslo"
print(f"after editing the shallow copy: original tags={original.tags}, city={original.address.city}")

deep = copy.deepcopy(Document("Template", ["draft"], Address("Riga")))
deep.tags.append("own")
print("deep copy tags:", deep.tags)
```

```text
after editing the shallow copy: original tags=[draft,shared?], city=Oslo
deep copy tags=[draft,own]
```

After editing the shallow copy the original was "spoiled": the tags and the address are the same objects. A deep copy is independent. This is the most common mistake with Prototype ([advanced theory](advanced.en.md#prototype-shallow-and-deep-copy)).

## Common beginner mistakes

- ❌ Using Singleton as convenient global access → ✅ pass the dependency and give the one instance to a container.
- ❌ Creating a factory for a class created in one place → ✅ wait for a reason.
- ❌ A builder with no validation at `Build()` → ✅ check the validity rules in one place.
- ❌ A shallow copy instead of a deep one → ✅ decide explicitly what to copy.
- ❌ Mixing products of different families → ✅ create everything through one family factory.

## Related materials

- Next: [advanced theory](advanced.en.md) — thread safety, Singleton and DI, deep copying
- Before: [02 · Core design principles](../02-core-principles/basics.en.md), [01 · SOLID](../01-solid/basics.en.md)
- Next module: [04 · Structural GoF patterns](../04-structural-patterns/overview.en.md)
- In C#: [Dependency injection](../../../csharp/modules/13-di-config-logging/basics.en.md)

## Sources

- [Design Patterns (Wikipedia)](https://en.wikipedia.org/wiki/Design_Patterns)
- [`Lazy<T>` — .NET API](https://learn.microsoft.com/en-us/dotnet/api/system.lazy-1)
- [copy — Shallow and deep copy operations](https://docs.python.org/3/library/copy.html)
- [dataclasses — Data Classes](https://docs.python.org/3/library/dataclasses.html)
