---
title: "Порождающие паттерны: основы"
lang: ru
track: software-design
kind: module
doc: basics
slug: 03-creational-patterns
part: 1
tags: [gof,creational-patterns,singleton,factory-method,abstract-factory,builder,prototype]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: draft
updated: 2026-12-24
---

# Порождающие паттерны: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Создание объекта — тоже место, где код становится жёстким: `new ConcreteClass()` в десяти местах привязывает их к одному классу, конструктор с восемью параметрами непонятен, а общий экземпляр незаметно связывает тесты. Порождающие паттерны выносят создание в отдельное место. Модуль разбирает простую фабрику, фабричный метод, абстрактную фабрику, строитель, прототип и одиночку (Singleton), а в сквозном сценарии на отчётах заказов показывает фабрику экспортёров, строитель отчёта, копирование шаблона и вред общего состояния. Опирается на [модуль 01](../01-solid/basics.ru.md) (зависимость от абстракций и открытость для расширения) и [модуль 02](../02-core-principles/basics.ru.md) (композиция вместо наследования).

К концу модуля читатель умеет:

- выбрать подходящий порождающий паттерн под задачу;
- построить фабрику, которая отказывает на неизвестный вид, а не создаёт «что-нибудь»;
- собрать неизменяемый объект строителем с проверкой в конце;
- отличить поверхностное копирование от глубокого;
- объяснить, чем плох Singleton и чем его заменить.

## Как проверялся код

Все фрагменты запускались: C# — .NET 11 (C# 15), Python — 3.15; выводы скопированы из запусков.

## Зачем нужны порождающие паттерны

Пока объект создаётся оператором `new` в десяти местах, смена реализации, добавление параметра или подмена в тесте требует правок во всех десяти. Порождающие паттерны выносят создание в одно место, за абстракцию. Это конкретное применение принципов [DIP](../01-solid/basics.ru.md#d--зависеть-от-абстракций) и [SRP](../01-solid/basics.ru.md#s--одна-причина-для-изменения): создание — отдельная ответственность.

| Паттерн | Вопрос, на который отвечает |
|---|---|
| Singleton | как гарантировать единственный экземпляр |
| Factory Method | как дать подклассам выбрать, какой продукт создавать |
| Abstract Factory | как создавать согласованное семейство продуктов |
| Builder | как собирать сложный объект по шагам |
| Prototype | как создавать новый объект копированием готового |

## Простая фабрика (не GoF)

Самая частая «фабрика» — функция или реестр, выбирающие класс по параметру. Вызывающий код получает объект через абстракцию и не знает, какой класс использован:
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

## Singleton — единственный экземпляр

Гарантирует, что у класса не более одного экземпляра, и даёт к нему глобальный доступ. Пример-антипример: статический счётчик — общее изменяемое состояние, которое «протекает» между тестами:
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

Классический Singleton с ленивым созданием и защитой от гонок; рядом показано, что в приложении лучше передавать объект (или его интерфейс), а не обращаться к статическому доступу:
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

В C# потокобезопасное ленивое создание делает `Lazy<T>`; в Python модуль — самый простой синглтон (его выполняют один раз при первом импорте). Подробности и критика — в [продвинутой теории](advanced.ru.md#singleton-против-внедрения-зависимостей).

## Factory Method — подкласс выбирает продукт

Базовый класс описывает алгоритм (`Build`), а какой именно экспортёр создать, решает подкласс:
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

Паттерн полезен, когда общий алгоритм фиксирован, а создаваемый шаг меняется. Если подклассы нужны только ради выбора продукта, достаточно простой фабрики или функции.

## Abstract Factory — семейство согласованных продуктов

Фабрика создаёт сразу набор связанных объектов: кнопку и флажок одной темы. Клиент не упоминает конкретные классы, поэтому элементы разных семейств перемешать нельзя:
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

## Builder — пошаговая сборка

Когда у объекта много параметров, часть необязательна и есть правила допустимости, конструктор с десятью аргументами нечитаем. Строитель накапливает значения, проверяет их при `Build()` и выдаёт неизменяемый объект:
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

Проверка в одном месте, объект после сборки неизменяем. В Python последняя строка показывает частую замену: именованные аргументы с значениями по умолчанию.

## Prototype — копирование образца

Новый объект получается копированием существующего. Главное решение — что копировать глубоко. Неглубокая копия делит вложенные объекты с оригиналом:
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

После правки неглубокой копии «испортился» оригинал: теги и адрес — одни и те же объекты. Глубокая копия независима. Это самая частая ошибка с Prototype ([продвинутая теория](advanced.ru.md#prototype-неглубокая-и-глубокая-копия)).

## Типичные ошибки новичков

- ❌ Использовать Singleton как удобный глобальный доступ → ✅ передавать зависимость, а один экземпляр отдать контейнеру.
- ❌ Создавать фабрику для класса, который создаётся в одном месте → ✅ дождаться причины.
- ❌ Строитель без проверки при `Build()` → ✅ проверять правила допустимости в одном месте.
- ❌ Неглубокая копия вместо глубокой → ✅ явно решить, что копировать.
- ❌ Смешивать продукты разных семейств → ✅ создавать всё через одну фабрику семейства.

## Аналогия: заказ в ресторане

Гость называет блюдо, а не рецепт: «пасту» — фабрика сама знает, какой повар и какие ингредиенты нужны (фабрика). Сложный заказ собирают шаг за шагом — гарнир, соус, степень прожарки — и только потом отдают на кухню целиком (строитель). Для похожих блюд берут готовую заготовку и меняют одну деталь (прототип). А единая кухня на весь город (Singleton) удобна, пока к ней не придёт второй ресторан со своим меню.

```mermaid
flowchart TD
    N[need an object] --> Q{what is hard?}
    Q -->|which class| F[factory: by kind or by subclass]
    Q -->|family of related objects| AF[abstract factory]
    Q -->|many optional parts| B[builder]
    Q -->|expensive or complex copy| P[prototype]
    Q -->|exactly one instance| S[Singleton: prefer injection]
```

## Сценарий: отчёт по заказам

`make_exporter` — простая фабрика: по строке `csv` или `json` возвращает экспортёр и отказывает на неизвестный вид. `ReportBuilder` собирает неизменяемый `Report` по шагам и проверяет обязательные поля в `build`. Копирование шаблона показывает разницу между `copy.copy` и `copy.deepcopy` для вложенного списка. В конце общее состояние `Config.values` связывает два «теста», а передача экземпляра `Settings` изолирует их. Скрипт `creational.py` использует только стандартную библиотеку (Python 3.13):

```python
import copy
from dataclasses import dataclass, field

# Simple factory: callers ask for a kind, the factory knows the classes.
class CsvExporter:
    def export(self, rows): return "\n".join(",".join(map(str, r)) for r in rows)
class JsonExporter:
    def export(self, rows): return "[" + ", ".join(str(list(r)) for r in rows) + "]"

EXPORTERS = {"csv": CsvExporter, "json": JsonExporter}
def make_exporter(kind):
    try:
        return EXPORTERS[kind]()
    except KeyError:
        raise ValueError(f"unknown format: {kind}") from None

rows = [(1, "book", 12.5), (2, "pen", 1.5)]
print(make_exporter("csv").export(rows).replace("\n", " | "))
print(make_exporter("json").export(rows))
try:
    make_exporter("xml")
except ValueError as e:
    print("factory rejects:", e)

# Builder: a report with many optional parts, assembled step by step, validated at the end.
@dataclass(frozen=True)
class Report:
    title: str
    rows: tuple
    footer: str
    currency: str

class ReportBuilder:
    def __init__(self): self._title, self._rows, self._footer, self._currency = None, [], "", "EUR"
    def title(self, t): self._title = t; return self
    def row(self, *r): self._rows.append(r); return self
    def footer(self, f): self._footer = f; return self
    def currency(self, c): self._currency = c; return self
    def build(self):
        if not self._title:
            raise ValueError("title is required")
        return Report(self._title, tuple(self._rows), self._footer, self._currency)

r = ReportBuilder().title("Orders").row(1, "book").row(2, "pen").currency("USD").build()
print(r)
try:
    ReportBuilder().row(1, "x").build()
except ValueError as e:
    print("builder rejects incomplete:", e)

# Prototype: copy a template and change one field; deep copy protects nested data.
@dataclass
class Template:
    name: str
    tags: list = field(default_factory=list)

base = Template("order-mail", ["billing"])
shallow = copy.copy(base); shallow.name = "refund-mail"; shallow.tags.append("refund")
print("shallow copy shares the list:", base.tags)
base2 = Template("order-mail", ["billing"])
deep = copy.deepcopy(base2); deep.tags.append("refund")
print("deep copy keeps the original:", base2.tags, deep.tags)

# Singleton: a module-level instance is shared state that leaks between tests.
class Config:
    values = {"currency": "EUR"}
def test_one(): Config.values["currency"] = "USD"
def test_two(): return Config.values["currency"]
test_one()
print("test two sees test one's change:", test_two())
class Settings:
    def __init__(self, currency="EUR"): self.currency = currency
print("an injected instance is isolated:", Settings().currency, Settings("USD").currency)
```

```text
1,book,12.5 | 2,pen,1.5
[[1, 'book', 12.5], [2, 'pen', 1.5]]
factory rejects: unknown format: xml
Report(title='Orders', rows=((1, 'book'), (2, 'pen')), footer='', currency='USD')
builder rejects incomplete: title is required
shallow copy shares the list: ['billing', 'refund']
deep copy keeps the original: ['billing'] ['billing', 'refund']
test two sees test one's change: USD
an injected instance is isolated: EUR USD
```

### Разбор

- Фабрика: вызывающий не знает ни `CsvExporter`, ни `JsonExporter`, а называет формат; при `xml` выбрасывается понятная ошибка. Новый формат добавляется одной записью в `EXPORTERS`, вызывающий код не меняется (принцип O из [модуля 01](../01-solid/basics.ru.md)). Простая фабрика — не паттерн GoF, но самый частый вариант.
- Строитель: цепочка `title(...).row(...).currency("USD").build()` читается лучше, чем конструктор с шестью позиционными аргументами, а проверка обязательного заголовка выполняется в одном месте (`builder rejects incomplete`). Результат `Report` неизменяем (`frozen=True`): после сборки его нельзя испортить. Сам строитель изменяем и повторное `build()` после новых строк даст больше строк — строитель не нужно делить между потоками.
- Прототип: поверхностная копия `shallow` разделяет с оригиналом список `tags`, поэтому добавление «refund» изменило и `base` — частая тихая ошибка. `deepcopy` копирует вложенное, и оригинал остаётся `['billing']`. Прототип полезен, когда создание дорого, а отличается лишь деталь; для неизменяемых данных копировать не нужно.
- Singleton: `Config.values` — общее изменяемое состояние. `test_one` поменял валюту, и `test_two` увидел `USD`, хотя ничего не менял: тесты зависят от порядка. Если нужен один экземпляр на приложение, его создают в одном месте и передают зависимым ([внедрение зависимостей](../07-dependency-injection/basics.ru.md)): `Settings()` и `Settings("USD")` изолированы.

## Когда что использовать

| Паттерн | Подходит | Не подходит, лучше |
|---|---|---|
| простая фабрика | выбор класса по виду | вид известен и не меняется |
| фабричный метод | подкласс решает, что создавать | достаточно одного словаря |
| абстрактная фабрика | семейство согласованных объектов | один вид объекта |
| строитель | много необязательных частей, неизменяемый результат | два-три параметра: достаточно именованных аргументов |
| прототип | дорогое создание, шаблоны | неизменяемые данные |
| Singleton | действительно один ресурс (часто лучше внедрение) | любое изменяемое общее состояние |

Сравнение: в языках с именованными аргументами и значениями по умолчанию (Python, C# 4+) строитель часто не нужен; контейнер внедрения зависимостей ([модуль 07](../07-dependency-injection/basics.ru.md)) заменяет фабрики и Singleton «временем жизни» объектов. Паттерн — это способ решить проблему, а не обязательный элемент.

## Попробуйте сами

1. Попробуйте изменить поле у готового `Report`: `r.title = "x"`. Что произойдёт?
2. Вызовите `build()` дважды, добавив строку между вызовами. Сколько строк в двух отчётах?
3. Как добавить формат `xml` в фабрику без правки вызывающего кода?

<details>
<summary>Ответы</summary>

1. `FrozenInstanceError`: `frozen=True` запрещает присваивание. Неизменяемость результата — главная ценность строителя.
2. 1 и 2: каждый `build()` фиксирует состояние на момент вызова, а строитель продолжает накапливать строки.
3. Написать класс `XmlExporter` с методом `export` и добавить `"xml": XmlExporter` в `EXPORTERS`; `make_exporter` и вызывающие не меняются.

</details>

## Итоги

- Фабрика прячет выбор класса, строитель — сложную сборку, прототип — копирование шаблона.
- Фабрика должна отказывать на неизвестный вид, строитель — проверять обязательные поля в `build`.
- Копирование вложенных данных требует глубокой копии.
- Singleton хранит общее состояние и вредит тестам; предпочитайте передачу экземпляра.

**Дальше:** создание объектов решено; как объекты соединять между собой, не плодя связей, — в модуле [«Структурные паттерны»](../04-structural-patterns/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — потокобезопасность, Singleton и DI, глубокое копирование
- Раньше: [02 · Базовые принципы проектирования](../02-core-principles/basics.ru.md), [01 · SOLID](../01-solid/basics.ru.md)
- Следующий модуль: [04 · Структурные паттерны GoF](../04-structural-patterns/overview.ru.md)
- В C#: [Внедрение зависимостей](../../../csharp/modules/13-di-config-logging/basics.ru.md)

## Источники

- [Design Patterns (Wikipedia)](https://en.wikipedia.org/wiki/Design_Patterns)
- [`Lazy<T>` — .NET API](https://learn.microsoft.com/en-us/dotnet/api/system.lazy-1)
- [copy — Shallow and deep copy operations](https://docs.python.org/3/library/copy.html)
- [dataclasses — Data Classes](https://docs.python.org/3/library/dataclasses.html)
