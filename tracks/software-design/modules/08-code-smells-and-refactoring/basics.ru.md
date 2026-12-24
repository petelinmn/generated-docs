---
title: "Запахи кода и рефакторинг: основы"
lang: ru
track: software-design
kind: module
doc: basics
slug: 08-code-smells-and-refactoring
part: 2
tags: [code-smells,refactoring,characterization-test,extract-method,primitive-obsession,technical-debt]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: draft
updated: 2026-12-24
---

# Запахи кода и рефакторинг: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Работающий код со временем обрастает «запахами»: метод на сто строк, `if` по типу, голые числа и строки вместо понятий, одни и те же три параметра в каждой функции. Запах — признак, а не ошибка. Рефакторинг — изменение структуры без изменения поведения. Модуль разбирает четыре приёма: выделение метода, замену условного оператора полиморфизмом, замену примитива объектом и параметр-объект; сквозной сценарий на счёте заказа сравнивает версии «до» и «после» и показывает, что результат не изменился. Опирается на [модуль 01](../01-solid/basics.ru.md) (ответственность и открытость для расширения) и [модуль 02](../02-core-principles/basics.ru.md) (DRY, KISS).

К концу модуля читатель умеет:

- назвать запах кода и подобрать приём рефакторинга;
- заменить `if` по типу набором классов с одним методом;
- обернуть примитив в объект, проверяющий себя;
- убедиться, что поведение сохранилось, сравнением «до» и «после».

## Как проверялся код

Все фрагменты запускались: C# — .NET 11 (C# 15), Python — 3.15; выводы скопированы из запусков. Различия «4.00» и «4.0» — формат чисел в языках.

## Зачем нужен рефакторинг

Код читают гораздо чаще, чем пишут, а требования меняются. Если дизайн не улучшать, каждое изменение становится дороже. Запахи подсказывают, где дизайн «пахнет». Ниже — самые частые запахи и приём, который каждый из них лечит.

| Запах | Признак | Приём |
|---|---|---|
| Длинный метод | метод делает несколько вещей, нужны комментарии-разделители | Extract Method |
| `switch` по типу | растёт с каждым новым вариантом | Replace Conditional with Polymorphism |
| Одержимость примитивами | деньги — `decimal`, почта — `string` | Replace Primitive with Object |
| Группы данных | одни и те же 2–3 параметра ходят вместе | Introduce Parameter Object |
| Зависть к чужим данным | метод больше работает с данными другого класса | Move Method |
| Дублирование | один и тот же код в нескольких местах | Extract Method, подъём в базу |

## Extract Method — длинный метод

Три действия (подсчёт, скидка, форматирование) выделены в короткие методы, а общий метод читается как оглавление:
```csharp
public record Item(string Name, decimal Price, int Qty);

public static class Before
{
    public static string Receipt(List<Item> items, bool member)          // a long method doing three things
    {
        decimal total = 0;
        foreach (var i in items) total += i.Price * i.Qty;
        if (member) total *= 0.9m;
        var lines = new List<string>();
        foreach (var i in items) lines.Add($"{i.Name} x{i.Qty} = {i.Price * i.Qty:0.00}");
        lines.Add($"TOTAL {total:0.00}");
        return string.Join("\n", lines);
    }
}

public static class After
{
    public static string Receipt(List<Item> items, bool member) =>        // reads like a table of contents
        string.Join("\n", Lines(items).Append($"TOTAL {Total(items, member):0.00}"));

    private static decimal Subtotal(List<Item> items) => items.Sum(i => i.Price * i.Qty);
    private static decimal Total(List<Item> items, bool member) => member ? Subtotal(items) * 0.9m : Subtotal(items);
    private static IEnumerable<string> Lines(List<Item> items) => items.Select(i => $"{i.Name} x{i.Qty} = {i.Price * i.Qty:0.00}");
}

public static class Demo
{
    public static void Run()
    {
        var items = new List<Item> { new("pen", 1.5m, 4), new("book", 12m, 1) };
        Console.WriteLine(After.Receipt(items, member: true));
        Console.WriteLine($"same as before: {Before.Receipt(items, true) == After.Receipt(items, true)}");
    }
}
```

```python
def receipt_before(items, member):               # a long function doing three things
    total = 0
    for name, price, qty in items:
        total += price * qty
    if member:
        total *= 0.9
    lines = [f"{name} x{qty} = {price * qty:.2f}" for name, price, qty in items]
    lines.append(f"TOTAL {total:.2f}")
    return "\n".join(lines)


def subtotal(items):
    return sum(price * qty for _, price, qty in items)


def total(items, member):
    return subtotal(items) * 0.9 if member else subtotal(items)


def lines(items):
    return [f"{name} x{qty} = {price * qty:.2f}" for name, price, qty in items]


def receipt_after(items, member):                # reads like a table of contents
    return "\n".join([*lines(items), f"TOTAL {total(items, member):.2f}"])


items = [("pen", 1.5, 4), ("book", 12, 1)]
print(receipt_after(items, member=True))
print(f"same as before: {receipt_before(items, True) == receipt_after(items, True)}")
```

```text
pen x4 = 6.00
book x1 = 12.00
TOTAL 16.20
same as before: True
```

Последняя строка показывает главное свойство рефакторинга: результат до и после **совпадает**. Новые методы нужны не ради количества, а чтобы имя объясняло намерение.

## Replace Conditional with Polymorphism — `switch` по типу

Ветка в `switch` на каждый способ оплаты заставляет править одну функцию при каждом новом способе. Полиморфизм переносит каждую ветку в свой класс ([OCP](../01-solid/basics.ru.md)):
```csharp
public static class Before
{
    public static decimal Fee(string type, decimal amount) => type switch      // grows with every new type
    {
        "card" => amount * 0.02m,
        "transfer" => 1m,
        "cash" => 0m,
        _ => throw new ArgumentException($"unknown {type}")
    };
}

public interface IPayment { decimal Fee(decimal amount); }
public class Card : IPayment { public decimal Fee(decimal amount) => amount * 0.02m; }
public class Transfer : IPayment { public decimal Fee(decimal amount) => 1m; }
public class Cash : IPayment { public decimal Fee(decimal amount) => 0m; }

public static class Demo
{
    public static void Run()
    {
        IPayment[] payments = [new Card(), new Transfer(), new Cash()];
        string[] names = ["card", "transfer", "cash"];
        for (int i = 0; i < payments.Length; i++)
            Console.WriteLine($"{names[i]}: {payments[i].Fee(200m)} (before: {Before.Fee(names[i], 200m)})");
    }
}
```

```python
def fee_before(kind: str, amount: float) -> float:   # grows with every new type
    if kind == "card":
        return amount * 0.02
    if kind == "transfer":
        return 1
    if kind == "cash":
        return 0
    raise ValueError(f"unknown {kind}")


class Card:
    def fee(self, amount): return amount * 0.02


class Transfer:
    def fee(self, amount): return 1


class Cash:
    def fee(self, amount): return 0


for name, payment in [("card", Card()), ("transfer", Transfer()), ("cash", Cash())]:
    print(f"{name}: {payment.fee(200)} (before: {fee_before(name, 200)})")
```

```text
card: 4.00 (before: 4.00)
transfer: 1 (before: 1)
cash: 0 (before: 0)
```

Если вариантов два-три и они не растут, `switch` проще: полиморфизм оправдан, когда варианты множатся или с каждым связано своё поведение ([Strategy](../05-behavioral-patterns-1/overview.ru.md), [State](../05-behavioral-patterns-1/overview.ru.md)).

## Replace Primitive with Object — одержимость примитивами

Деньги — это не просто число: у них есть валюта и правила. Адрес почты — не любая строка. Маленький объект-значение хранит правило в одном месте и не даёт сложить евро с долларами:
```csharp
public record Money(decimal Amount, string Currency)         // instead of passing decimal and string separately
{
    public Money Add(Money other) =>
        Currency == other.Currency ? this with { Amount = Amount + other.Amount }
                                   : throw new InvalidOperationException($"cannot add {other.Currency} to {Currency}");
}

public record Email
{
    public string Value { get; }
    public Email(string value)
    {
        if (!value.Contains('@')) throw new ArgumentException($"not an email: {value}");   // validated once, at creation
        Value = value;
    }
}

public static class Demo
{
    public static void Run()
    {
        Console.WriteLine(new Money(10, "EUR").Add(new Money(5, "EUR")));
        try { new Money(10, "EUR").Add(new Money(5, "USD")); }
        catch (InvalidOperationException e) { Console.WriteLine(e.Message); }
        try { _ = new Email("not-an-email"); }
        catch (ArgumentException e) { Console.WriteLine(e.Message); }
    }
}
```

```python
from dataclasses import dataclass


@dataclass(frozen=True)
class Money:                                     # instead of passing a number and a string separately
    amount: float
    currency: str

    def add(self, other: "Money") -> "Money":
        if self.currency != other.currency:
            raise ValueError(f"cannot add {other.currency} to {self.currency}")
        return Money(self.amount + other.amount, self.currency)


@dataclass(frozen=True)
class Email:
    value: str

    def __post_init__(self) -> None:
        if "@" not in self.value:
            raise ValueError(f"not an email: {self.value}")   # validated once, at creation


print(Money(10, "EUR").add(Money(5, "EUR")))
for action in (lambda: Money(10, "EUR").add(Money(5, "USD")), lambda: Email("not-an-email")):
    try:
        action()
    except ValueError as e:
        print(e)
```

```text
Money { Amount = 15, Currency = EUR }
cannot add USD to EUR
not an email: not-an-email
```

Проверка выполняется один раз при создании, и объект с неверным значением не существует. Вывод различается форматом `record` в C# и `dataclass` в Python.

## Introduce Parameter Object — группы данных

Пара «начало, конец» путешествует по десяти методам. Её превращают в объект, куда переезжает и общее правило (конец не раньше начала):
```csharp
public record DateRange                                       // the data clump "from, to" becomes an object
{
    public DateOnly From { get; }
    public DateOnly To { get; }

    public DateRange(DateOnly from, DateOnly to)
    {
        if (to < from) throw new ArgumentException("end before start");   // the rule lives in one place
        (From, To) = (from, to);
    }

    public int Days => To.DayNumber - From.DayNumber + 1;
    public bool Contains(DateOnly day) => day >= From && day <= To;
}

public static class Demo
{
    // before: Report(DateOnly from, DateOnly to), Export(DateOnly from, DateOnly to), ... the pair travels everywhere
    public static string Report(DateRange range) => $"report for {range.Days} days";

    public static void Run()
    {
        var range = new DateRange(new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 10));
        Console.WriteLine(Report(range));
        Console.WriteLine(range.Contains(new DateOnly(2026, 3, 5)));
        try { _ = new DateRange(new DateOnly(2026, 3, 10), new DateOnly(2026, 3, 1)); }
        catch (ArgumentException e) { Console.WriteLine(e.Message); }
    }
}
```

```python
from dataclasses import dataclass
from datetime import date


@dataclass(frozen=True)
class DateRange:                                 # the data clump "start, end" becomes an object
    start: date
    end: date

    def __post_init__(self) -> None:
        if self.end < self.start:
            raise ValueError("end before start")

    @property
    def days(self) -> int:
        return (self.end - self.start).days + 1

    def contains(self, day: date) -> bool:
        return self.start <= day <= self.end


# before: report(start, end), export(start, end), ... the pair travels everywhere
def report(r: DateRange) -> str:
    return f"report for {r.days} days"


r = DateRange(date(2026, 3, 1), date(2026, 3, 10))
print(report(r))
print(r.contains(date(2026, 3, 5)))
try:
    DateRange(date(2026, 3, 10), date(2026, 3, 1))
except ValueError as e:
    print(e)
```

```text
report for 10 days
True
end before start
```

У объекта появились методы `Days` и `Contains`: логика, которая раньше размазывалась по вызывающим, теперь живёт рядом с данными ([Tell, Don't Ask](../02-core-principles/basics.ru.md)).

## Рефакторинг без потери поведения

Главный риск рефакторинга — незаметно изменить поведение. Поэтому сначала фиксируют текущее поведение тестом, и только потом меняют структуру (подробнее — в [продвинутой теории](advanced.ru.md#характеризующие-тесты)). Короткий порядок: тесты зелёные → маленький шаг → тесты зелёные → коммит.

## Типичные ошибки новичков

- ❌ Рефакторинг без тестов → ✅ сначала зафиксировать поведение.
- ❌ Совмещать рефакторинг с добавлением функции в одном коммите → ✅ два отдельных шага.
- ❌ Переименовывать и переносить всё сразу → ✅ маленькие шаги.
- ❌ Выделять метод, не дав ему хорошего имени → ✅ имя объясняет намерение.
- ❌ «Улучшать» код, который не мешает → ✅ чинить то, что трогаете.

## Аналогия: уборка на кухне

Кухня готовит и до, и после уборки, а блюда те же. Уборка не добавляет новых блюд: ножи разложены по ящикам, специи подписаны, а редкие инструменты убраны. Так и рефакторинг: внешнее поведение то же, а менять кухню под новое меню (добавлять функции) становится проще. Нельзя одновременно переставлять мебель и менять рецепты: иначе непонятно, из-за чего испортился вкус.

```mermaid
flowchart LR
    A[smell found] --> B[tests or comparison pass]
    B --> C[one small refactoring]
    C --> D{still the same result?}
    D -->|yes| E[commit]
    D -->|no| F[undo the step]
    E --> A
```

## Сценарий: счёт заказа до и после

`invoice_before` — исходная функция: цикл, цепочка `if` по виду клиента, голая строка валюты и неиспользуемый параметр `amount_cents`. После рефакторинга появились `Money` (примитив → объект с проверкой валюты), `Line` (параметр-объект), стратегии `Retail` и `Wholesale` в словаре `PRICING` (условное → полиморфизм) и функция `subtotal` (выделенный метод). Скрипт сравнивает результаты двух версий. `refactor.py` использует только стандартную библиотеку (Python 3.13):

```python
from dataclasses import dataclass

# BEFORE: long method, type switch, primitives, data clump.
def invoice_before(items, kind, currency, amount_cents):
    total = 0
    for name, price, qty in items:
        total += price * qty
    if kind == "retail":
        total = total * 1.2
    elif kind == "wholesale":
        total = total * 0.9
    else:
        raise ValueError(kind)
    return f"{round(total, 2)} {currency}"

# AFTER: each smell removed by a small named refactoring.
@dataclass(frozen=True)
class Money:                                   # primitive -> object
    amount: float
    currency: str
    def __post_init__(self):
        if self.currency not in {"EUR", "USD"}:
            raise ValueError(f"bad currency {self.currency}")
    def __str__(self): return f"{round(self.amount, 2)} {self.currency}"

@dataclass(frozen=True)
class Line:                                    # parameter object
    name: str; price: float; qty: int
    def subtotal(self): return self.price * self.qty

class Retail:
    def apply(self, v): return v * 1.2         # conditional -> polymorphism
class Wholesale:
    def apply(self, v): return v * 0.9
PRICING = {"retail": Retail(), "wholesale": Wholesale()}

def subtotal(lines):                           # extract method
    return sum(l.subtotal() for l in lines)

def invoice(lines, kind, currency):
    if kind not in PRICING:
        raise ValueError(kind)
    return Money(PRICING[kind].apply(subtotal(lines)), currency)

raw = [("pen", 2.5, 4), ("ink", 10.0, 1)]
lines = [Line(*r) for r in raw]
for kind in ("retail", "wholesale"):
    before = invoice_before(raw, kind, "EUR", 0)
    after = str(invoice(lines, kind, "EUR"))
    print(kind, "| before:", before, "| after:", after, "| same:", before == after)

try: Money(1, "EU")
except ValueError as e: print("invalid money rejected:", e)
try: invoice(lines, "gift", "EUR")
except ValueError as e: print("unknown kind:", e)
```

```text
retail | before: 24.0 EUR | after: 24.0 EUR | same: True
wholesale | before: 18.0 EUR | after: 18.0 EUR | same: True
invalid money rejected: bad currency EU
unknown kind: gift
```

### Разбор

- Главное — две первые строки вывода: для `retail` и `wholesale` старая и новая версии дают одинаковый результат (`same: True`). Это и есть критерий рефакторинга: поведение не изменилось. На практике его обеспечивают тесты, а не глаза.
- Выделение метода: `subtotal` называет шаг, который раньше был безымянным циклом, и его можно проверить отдельно. Параметр-объект: `Line` заменил тройки `(name, price, qty)`, и порядок полей больше не перепутать.
- Условное → полиморфизм: новый вид клиента — это новый класс в `PRICING`, а не ещё одна ветка `elif` в старой функции. Но для двух неизменных видов цепочка `if` могла бы остаться: не каждый запах нужно лечить.
- Примитив → объект: `Money(1, "EU")` отвергается сразу (`invalid money rejected`), а в старой версии неверная валюта дошла бы до печати счёта. Неизвестный вид теперь отвергается в начале функции (`unknown kind: gift`).

## Когда что использовать

| Запах | Приём | Не применять, если |
|---|---|---|
| длинный метод | выделение метода | выделенный кусок не получает осмысленного имени |
| `if` по типу | полиморфизм | видов два и они не меняются |
| голые числа и строки | объект-значение | значение используется один раз |
| повторяющиеся группы параметров | параметр-объект | группа встречается в одном месте |

Сравнение: рефакторинг отличается от переписывания тем, что идёт малыми шагами и всегда оставляет рабочую программу. Тесты для этого — страховочная сетка ([проектирование для тестируемости](../14-designing-for-testability/basics.ru.md)); в унаследованном коде без тестов сначала пишут тесты, фиксирующие текущее поведение (characterization tests). Автоматические инструменты IDE безопаснее правок вручную.

## Попробуйте сами

1. Добавьте вид `gift` с ценой `0` только добавлением класса. Нужно ли править `invoice`?
2. Попробуйте присвоить `Money(1, "EUR").amount = 2`. Что произойдёт?
3. Сравните `0.1 * 3` с наценкой в обеих версиях. Расходятся ли результаты?

<details>
<summary>Ответы</summary>

1. Нет: достаточно `class Gift` с методом `apply` и записи `PRICING["gift"] = Gift()`; результат `0.0 USD`. Это выигрыш полиморфизма.
2. `FrozenInstanceError`: `frozen=True` запрещает изменение, значение-объект неизменяем.
3. Нет: обе версии дают `0.36 EUR`, потому что округление идёт одинаково. Рефакторинг не должен менять и округление.

</details>

## Итоги

- Запах — повод присмотреться, а не приказ менять; рефакторинг не меняет поведение.
- Выделение метода, полиморфизм, объект-значение и параметр-объект — четыре самых частых приёма.
- Каждый шаг маленький и проверяется: тестами или сравнением «до» и «после».
- Рефакторинг и добавление функций не смешивают в одном изменении.

**Дальше:** код приведён в порядок; как устроен доступ к данным — репозиторий, единица работы и другие паттерны — в модуле [«Паттерны доступа к данным»](../09-data-access-patterns/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — процесс, характеризующие тесты, технический долг
- Раньше: [07 · Внедрение зависимостей](../07-dependency-injection/basics.ru.md), [02 · Базовые принципы проектирования](../02-core-principles/basics.ru.md), [01 · SOLID](../01-solid/basics.ru.md)
- Следующий модуль: [09 · Паттерны доступа к данным](../09-data-access-patterns/overview.ru.md)

## Источники

- [Refactoring Catalog (Martin Fowler)](https://refactoring.com/catalog/)
- [Code smell (Wikipedia)](https://en.wikipedia.org/wiki/Code_smell)
- [Records — C# reference](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record)
- [dataclasses — Data Classes](https://docs.python.org/3/library/dataclasses.html)
