---
title: "Паттерны доступа к данным: основы"
lang: ru
track: software-design
kind: module
doc: basics
slug: 09-data-access-patterns
part: 2
tags: [repository,unit-of-work,data-mapper,active-record,service-layer,dto,specification,n-plus-one]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Паттерны доступа к данным: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Как проверялся код

Все фрагменты запускались: C# — .NET 11 (C# 15), Python — 3.15; выводы скопированы из запусков. Хранилище в примерах — словари в памяти: цель — показать форму паттерна, а не работу с реальной базой.

## Зачем нужны эти паттерны

Если бизнес-код сам пишет SQL, открывает соединения и знает имена таблиц, его нельзя тестировать без базы, а смена хранилища затрагивает всё. Паттерны выстраивают границу: домен говорит на языке предметной области, а детали хранения спрятаны за интерфейсами. Это применение [DIP](../01-solid/basics.ru.md) и [внедрения зависимостей](../07-dependency-injection/basics.ru.md).

| Паттерн | Вопрос, на который отвечает |
|---|---|
| Repository | как получать и сохранять объекты, как из коллекции |
| Unit of Work | как сохранить группу изменений атомарно |
| Data Mapper | как переводить между объектами и строками, не пачкая домен |
| Service Layer | где границы сценариев и транзакций |
| DTO | как передать данные через границу, не раскрывая сущность |
| Specification | как описать условие отбора объектом |

## Repository — коллекция в терминах домена

Бизнес-код видит интерфейс «коллекции продуктов» (`Get`, `Add`, `All`) и не знает, SQL там или словарь. Для тестов хватает реализации в памяти:
```csharp
public record Product(int Id, string Name, decimal Price);

public interface IProductRepository                          // the domain sees a collection, not a database
{
    Product? Get(int id);
    IReadOnlyList<Product> All();
    void Add(Product product);
}

public class InMemoryProductRepository : IProductRepository  // a real one would talk to SQL; a test uses this one
{
    private readonly Dictionary<int, Product> _items = new();
    public Product? Get(int id) => _items.GetValueOrDefault(id);
    public IReadOnlyList<Product> All() => _items.Values.OrderBy(p => p.Id).ToList();
    public void Add(Product product) => _items[product.Id] = product;
}

public class Catalog(IProductRepository products)           // business code depends on the interface only
{
    public decimal PriceOf(int id) => products.Get(id)?.Price ?? throw new KeyNotFoundException($"no product {id}");
}

public static class Demo
{
    public static void Run()
    {
        var repo = new InMemoryProductRepository();
        repo.Add(new Product(1, "pen", 1.5m));
        repo.Add(new Product(2, "book", 12m));
        var catalog = new Catalog(repo);
        Console.WriteLine($"price of 2: {catalog.PriceOf(2)}");
        try { catalog.PriceOf(9); } catch (KeyNotFoundException e) { Console.WriteLine(e.Message); }
    }
}
```

```python
from dataclasses import dataclass
from typing import Protocol


@dataclass(frozen=True)
class Product:
    id: int
    name: str
    price: float


class ProductRepository(Protocol):               # the domain sees a collection, not a database
    def get(self, id: int) -> Product | None: ...
    def all(self) -> list[Product]: ...
    def add(self, product: Product) -> None: ...


class InMemoryProductRepository:                 # a real one would talk to SQL; a test uses this one
    def __init__(self) -> None:
        self._items: dict[int, Product] = {}

    def get(self, id: int) -> Product | None:
        return self._items.get(id)

    def all(self) -> list[Product]:
        return sorted(self._items.values(), key=lambda p: p.id)

    def add(self, product: Product) -> None:
        self._items[product.id] = product


class Catalog:
    def __init__(self, products: ProductRepository) -> None:   # business code depends on the protocol only
        self._products = products

    def price_of(self, id: int) -> float:
        product = self._products.get(id)
        if product is None:
            raise KeyError(f"no product {id}")
        return product.price


repo = InMemoryProductRepository()
repo.add(Product(1, "pen", 1.5))
repo.add(Product(2, "book", 12))
catalog = Catalog(repo)
print(f"price of 2: {catalog.price_of(2)}")
try:
    catalog.price_of(9)
except KeyError as e:
    print(e.args[0])
```

```text
price of 2: 12
no product 9
```

`Catalog` принимает интерфейс (в Python — `Protocol`), поэтому реальное хранилище и тестовое взаимозаменяемы. Репозиторий принимает и возвращает **доменные объекты**, а не строки таблиц.

## Unit of Work — атомарное применение изменений

Unit of Work копит изменения (вставки, удаления) и применяет их одной операцией: либо все, либо ни одного. В примере вторая группа содержит ошибку (дубликат ключа), и `lamp` не сохраняется:
```csharp
public class Database                                        // a stand-in for a real database
{
    public Dictionary<int, string> Rows { get; } = new() { [1] = "pen" };
}

public class UnitOfWork(Database db)
{
    private readonly List<Action<Dictionary<int, string>>> _changes = new();

    public void Insert(int id, string name) => _changes.Add(rows =>
    {
        if (rows.ContainsKey(id)) throw new InvalidOperationException($"duplicate key {id}");
        rows[id] = name;
    });

    public void Delete(int id) => _changes.Add(rows => rows.Remove(id));

    public void Commit()                                     // all changes or none
    {
        var copy = new Dictionary<int, string>(db.Rows);     // work on a copy, publish only on success
        foreach (var change in _changes) change(copy);
        db.Rows.Clear();
        foreach (var (k, v) in copy) db.Rows[k] = v;
        _changes.Clear();
    }
}

public static class Demo
{
    public static void Run()
    {
        var db = new Database();

        var ok = new UnitOfWork(db);
        ok.Insert(2, "book"); ok.Delete(1);
        ok.Commit();
        Console.WriteLine($"after commit:   {string.Join(",", db.Rows.OrderBy(r => r.Key).Select(r => r.Value))}");

        var broken = new UnitOfWork(db);
        broken.Insert(3, "lamp"); broken.Insert(2, "duplicate");
        try { broken.Commit(); }
        catch (InvalidOperationException e) { Console.WriteLine($"failed: {e.Message}"); }
        Console.WriteLine($"after rollback: {string.Join(",", db.Rows.OrderBy(r => r.Key).Select(r => r.Value))}");   // "lamp" was not saved
    }
}
```

```python
class Database:                                  # a stand-in for a real database
    def __init__(self) -> None:
        self.rows = {1: "pen"}


class UnitOfWork:
    def __init__(self, db: Database) -> None:
        self._db, self._changes = db, []

    def insert(self, id: int, name: str) -> None:
        def change(rows):
            if id in rows:
                raise ValueError(f"duplicate key {id}")
            rows[id] = name
        self._changes.append(change)

    def delete(self, id: int) -> None:
        self._changes.append(lambda rows: rows.pop(id, None))

    def commit(self) -> None:                    # all changes or none
        copy = dict(self._db.rows)               # work on a copy, publish only on success
        for change in self._changes:
            change(copy)
        self._db.rows = copy
        self._changes.clear()


def show(db):
    return ",".join(v for _, v in sorted(db.rows.items()))


db = Database()
ok = UnitOfWork(db)
ok.insert(2, "book"); ok.delete(1)
ok.commit()
print(f"after commit:   {show(db)}")

broken = UnitOfWork(db)
broken.insert(3, "lamp"); broken.insert(2, "duplicate")
try:
    broken.commit()
except ValueError as e:
    print(f"failed: {e}")
print(f"after rollback: {show(db)}")             # "lamp" was not saved
```

```text
after commit:   book
failed: duplicate key 2
after rollback: book
```

Реальные реализации опираются на транзакцию базы данных; здесь вместо неё копия данных, публикуемая только при успехе. В EF Core эту роль играет `DbContext` с `SaveChanges`.

## Data Mapper — домен не знает о хранилище

Объект `Account` содержит только бизнес-правила. В хранилище баланс лежит в копейках (`balance_cents`), и отдельный маппер переводит туда и обратно:
```csharp
public class Account                                         // the domain object knows nothing about storage
{
    public int Id { get; }
    public decimal Balance { get; private set; }
    public Account(int id, decimal balance) { Id = id; Balance = balance; }

    public void Withdraw(decimal amount)
    {
        if (amount > Balance) throw new InvalidOperationException("insufficient funds");
        Balance -= amount;
    }
}

public static class AccountMapper                            // Data Mapper: translates between the object and a row
{
    public static Dictionary<string, object> ToRow(Account a) => new() { ["id"] = a.Id, ["balance_cents"] = (long)(a.Balance * 100) };
    public static Account FromRow(Dictionary<string, object> row) => new((int)row["id"], (long)row["balance_cents"] / 100m);
}

public static class Demo
{
    public static void Run()
    {
        var row = new Dictionary<string, object> { ["id"] = 7, ["balance_cents"] = 12_550L };   // the storage format differs
        var account = AccountMapper.FromRow(row);
        account.Withdraw(25.5m);
        Console.WriteLine($"balance: {account.Balance}");
        var saved = AccountMapper.ToRow(account);
        Console.WriteLine($"row: id={saved["id"]}, balance_cents={saved["balance_cents"]}");
    }
}
```

```python
class Account:                                   # the domain object knows nothing about storage
    def __init__(self, id: int, balance: float) -> None:
        self.id, self.balance = id, balance

    def withdraw(self, amount: float) -> None:
        if amount > self.balance:
            raise ValueError("insufficient funds")
        self.balance -= amount


class AccountMapper:                             # Data Mapper: translates between the object and a row
    @staticmethod
    def to_row(a: Account) -> dict:
        return {"id": a.id, "balance_cents": round(a.balance * 100)}

    @staticmethod
    def from_row(row: dict) -> Account:
        return Account(row["id"], row["balance_cents"] / 100)


row = {"id": 7, "balance_cents": 12_550}         # the storage format differs
account = AccountMapper.from_row(row)
account.withdraw(25.5)
print(f"balance: {account.balance}")
saved = AccountMapper.to_row(account)
print(f"row: id={saved['id']}, balance_cents={saved['balance_cents']}")
```

```text
balance: 100.0
row: id=7, balance_cents=10000
```

Противоположность — **Active Record**: объект сам умеет сохраняться (`account.save()`). Проще для CRUD, но смешивает бизнес-правила с хранением ([продвинутая теория](advanced.ru.md#data-mapper-против-active-record)).

## Service Layer — граница сценария

Метод сервиса — один прикладной сценарий (use case): проверить, применить изменение, вернуть результат. Это естественная граница транзакции, а контроллер или обработчик остаются тонкими:
```csharp
public record Product(int Id, string Name, decimal Price, int Stock);
public record OrderDto(int ProductId, int Quantity, decimal Total);   // what the caller gets back

public class Stock                                           // a repository in miniature
{
    public Dictionary<int, Product> Items { get; } = new()
    {
        [1] = new(1, "pen", 1.5m, 10),
        [2] = new(2, "book", 12m, 1),
    };
}

public class OrderService(Stock stock)                       // Service Layer: one method = one use case = one transaction
{
    public OrderDto Place(int productId, int quantity)
    {
        var product = stock.Items.GetValueOrDefault(productId) ?? throw new KeyNotFoundException($"no product {productId}");
        if (quantity > product.Stock) throw new InvalidOperationException($"only {product.Stock} in stock");
        stock.Items[productId] = product with { Stock = product.Stock - quantity };   // the change is applied last
        return new OrderDto(productId, quantity, product.Price * quantity);
    }
}

public static class Demo
{
    public static void Run()
    {
        var service = new OrderService(new Stock());
        Console.WriteLine(service.Place(1, 4));
        try { service.Place(2, 3); } catch (InvalidOperationException e) { Console.WriteLine(e.Message); }
    }
}
```

```python
from dataclasses import dataclass, replace


@dataclass(frozen=True)
class Product:
    id: int
    name: str
    price: float
    stock: int


@dataclass(frozen=True)
class OrderDto:                                  # what the caller gets back
    product_id: int
    quantity: int
    total: float


class OrderService:                              # Service Layer: one method = one use case = one transaction
    def __init__(self, items: dict[int, Product]) -> None:
        self._items = items

    def place(self, product_id: int, quantity: int) -> OrderDto:
        product = self._items.get(product_id)
        if product is None:
            raise KeyError(f"no product {product_id}")
        if quantity > product.stock:
            raise ValueError(f"only {product.stock} in stock")
        self._items[product_id] = replace(product, stock=product.stock - quantity)   # the change is applied last
        return OrderDto(product_id, quantity, product.price * quantity)


service = OrderService({1: Product(1, "pen", 1.5, 10), 2: Product(2, "book", 12, 1)})
print(service.place(1, 4))
try:
    service.place(2, 3)
except ValueError as e:
    print(e)
```

```text
OrderDto { ProductId = 1, Quantity = 4, Total = 6.0 }
only 1 in stock
```

Изменение применяется **после** всех проверок: при ошибке (`only 1 in stock`) данные не затронуты. Результат — `OrderDto`, а не внутренняя сущность.

## DTO — данные через границу

Сущность `User` хранит хеш пароля. Если её сериализовать и отдать API, хеш утечёт. DTO содержит только то, что вы обещали показать:
```csharp
using System.Text.Json;

public class User                                            // the entity: has fields that must never leave the server
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Email { get; set; } = "";
}

public record UserDto(int Id, string Name);                  // the DTO: only what the API promises to show

public static class Demo
{
    public static void Run()
    {
        var user = new User { Id = 1, Name = "Ann", PasswordHash = "x9f3...", Email = "ann@x.io" };

        Console.WriteLine(JsonSerializer.Serialize(user));                          // a leak: the hash is sent out
        Console.WriteLine(JsonSerializer.Serialize(new UserDto(user.Id, user.Name)));
    }
}
```

```python
import json
from dataclasses import asdict, dataclass


@dataclass
class User:                                      # the entity: has fields that must never leave the server
    id: int
    name: str
    password_hash: str
    email: str


@dataclass(frozen=True)
class UserDto:                                   # the DTO: only what the API promises to show
    id: int
    name: str


user = User(1, "Ann", "x9f3...", "ann@x.io")

print(json.dumps(asdict(user)))                  # a leak: the hash is sent out
print(json.dumps(asdict(UserDto(user.id, user.name))))
```

```text
{"Id":1,"Name":"Ann","PasswordHash":"x9f3...","Email":"ann@x.io"}
{"Id":1,"Name":"Ann"}
```

Первая строка — утечка, вторая — безопасный DTO. Бонус: контракт API не меняется при правках сущности.

## Specification — условие как объект

Условие отбора («дешёвый и в наличии») оформляется классом, который можно назвать, повторно использовать и комбинировать (`And`, `Not`):
```csharp
public record Product(string Name, decimal Price, bool InStock);

public abstract class Spec
{
    public abstract bool IsSatisfiedBy(Product p);
    public Spec And(Spec other) => new AndSpec(this, other);
    public Spec Not() => new NotSpec(this);
}
public class AndSpec(Spec a, Spec b) : Spec { public override bool IsSatisfiedBy(Product p) => a.IsSatisfiedBy(p) && b.IsSatisfiedBy(p); }
public class NotSpec(Spec a) : Spec { public override bool IsSatisfiedBy(Product p) => !a.IsSatisfiedBy(p); }
public class Cheap(decimal limit) : Spec { public override bool IsSatisfiedBy(Product p) => p.Price <= limit; }
public class Available : Spec { public override bool IsSatisfiedBy(Product p) => p.InStock; }

public static class Demo
{
    public static void Run()
    {
        Product[] all = [new("pen", 1.5m, true), new("book", 12m, true), new("lamp", 30m, false), new("cup", 3m, false)];

        var wanted = new Cheap(5).And(new Available());                      // rules are objects: named, reusable, composable
        Console.WriteLine(string.Join(",", all.Where(wanted.IsSatisfiedBy).Select(p => p.Name)));
        Console.WriteLine(string.Join(",", all.Where(wanted.Not().IsSatisfiedBy).Select(p => p.Name)));
    }
}
```

```python
from dataclasses import dataclass


@dataclass(frozen=True)
class Product:
    name: str
    price: float
    in_stock: bool


class Spec:
    def is_satisfied_by(self, p: Product) -> bool:
        raise NotImplementedError

    def __and__(self, other: "Spec") -> "Spec":
        return AndSpec(self, other)

    def __invert__(self) -> "Spec":
        return NotSpec(self)


class AndSpec(Spec):
    def __init__(self, a: Spec, b: Spec) -> None:
        self.a, self.b = a, b

    def is_satisfied_by(self, p): return self.a.is_satisfied_by(p) and self.b.is_satisfied_by(p)


class NotSpec(Spec):
    def __init__(self, a: Spec) -> None:
        self.a = a

    def is_satisfied_by(self, p): return not self.a.is_satisfied_by(p)


class Cheap(Spec):
    def __init__(self, limit: float) -> None:
        self.limit = limit

    def is_satisfied_by(self, p): return p.price <= self.limit


class Available(Spec):
    def is_satisfied_by(self, p): return p.in_stock


products = [Product("pen", 1.5, True), Product("book", 12, True), Product("lamp", 30, False), Product("cup", 3, False)]

wanted = Cheap(5) & Available()                  # rules are objects: named, reusable, composable
print(",".join(p.name for p in products if wanted.is_satisfied_by(p)))
print(",".join(p.name for p in products if (~wanted).is_satisfied_by(p)))
```

```text
pen
book,lamp,cup
```

Вторая строка — отрицание: `book,lamp,cup`. В базах данных спецификации превращают в `WHERE`, а в примере они вычисляются в памяти.

## Типичные ошибки новичков

- ❌ Репозиторий с десятком методов `GetByXAndY` → ✅ метод, принимающий спецификацию, или небольшой набор запросов.
- ❌ Репозиторий, возвращающий строки таблиц → ✅ доменные объекты.
- ❌ Сущность в ответе API → ✅ DTO.
- ❌ Транзакции в контроллере → ✅ в сервисном слое.
- ❌ Бизнес-правила в SQL и хранимых процедурах без причины → ✅ правила в домене.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — Repository и ORM, N+1, ленивые запросы
- Раньше: [08 · Запахи кода и рефакторинг](../08-code-smells-and-refactoring/basics.ru.md), [07 · Внедрение зависимостей](../07-dependency-injection/basics.ru.md), [01 · SOLID](../01-solid/basics.ru.md)
- В базах данных: [PostgreSQL](../../../postgresql/overview.ru.md)

## Источники

- [Patterns of Enterprise Application Architecture — catalogue (Fowler)](https://martinfowler.com/eaaCatalog/)
- [Repository (Fowler)](https://martinfowler.com/eaaCatalog/repository.html)
- [Unit of Work (Fowler)](https://martinfowler.com/eaaCatalog/unitOfWork.html)
- [Data Transfer Object (Fowler)](https://martinfowler.com/eaaCatalog/dataTransferObject.html)
