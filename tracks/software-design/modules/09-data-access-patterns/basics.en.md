---
title: "Data access patterns: basics"
lang: en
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

# Data access patterns: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## How the code was verified

All fragments were run: C# — .NET 11 (C# 15), Python — 3.15; outputs are copied from the runs. The storage in the examples is in-memory dictionaries: the goal is to show the shape of a pattern, not to work with a real database.

## Why these patterns exist

If business code writes SQL itself, opens connections and knows table names, it cannot be tested without a database, and changing the storage affects everything. The patterns build a boundary: the domain speaks the language of the subject area, and the storage details are hidden behind interfaces. This is an application of [DIP](../01-solid/basics.en.md) and [dependency injection](../07-dependency-injection/basics.en.md).

| Pattern | The question it answers |
|---|---|
| Repository | how to get and save objects as if from a collection |
| Unit of Work | how to save a group of changes atomically |
| Data Mapper | how to translate between objects and rows without polluting the domain |
| Service Layer | where the boundaries of scenarios and transactions are |
| DTO | how to pass data across a boundary without exposing an entity |
| Specification | how to describe a selection condition as an object |

## Repository — a collection in domain terms

Business code sees an interface of a "collection of products" (`Get`, `Add`, `All`) and does not know whether it is SQL or a dictionary. An in-memory implementation is enough for tests:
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

`Catalog` accepts an interface (in Python a `Protocol`), so a real storage and a test one are interchangeable. A repository accepts and returns **domain objects**, not table rows.

## Unit of Work — applying changes atomically

A Unit of Work accumulates changes (inserts, deletes) and applies them in one operation: all or none. In the example the second group contains an error (a duplicate key), and `lamp` is not saved:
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

Real implementations rely on a database transaction; here a copy of the data is used instead, published only on success. In EF Core this role is played by `DbContext` with `SaveChanges`.

## Data Mapper — the domain does not know the storage

The `Account` object contains only business rules. In the storage the balance is kept in cents (`balance_cents`), and a separate mapper translates there and back:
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

The opposite is **Active Record**: the object knows how to save itself (`account.save()`). Simpler for CRUD but mixes business rules with storage ([advanced theory](advanced.en.md#data-mapper-against-active-record)).

## Service Layer — the boundary of a scenario

A service method is one application scenario (a use case): check, apply a change, return a result. It is the natural boundary of a transaction, and the controller or handler stays thin:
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

The change is applied **after** all checks: on an error (`only 1 in stock`) the data is untouched. The result is an `OrderDto`, not an internal entity.

## DTO — data across a boundary

The `User` entity stores a password hash. If it is serialized and given to the API, the hash leaks. A DTO contains only what you promised to show:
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

The first line is a leak, the second is a safe DTO. A bonus: the API contract does not change when the entity is edited.

## Specification — a condition as an object

A selection condition ("cheap and in stock") becomes a class that can be named, reused and combined (`And`, `Not`):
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

The second line is the negation: `book,lamp,cup`. In databases specifications are turned into `WHERE`, while in the example they are evaluated in memory.

## Common beginner mistakes

- ❌ A repository with a dozen `GetByXAndY` methods → ✅ a method that takes a specification, or a small set of queries.
- ❌ A repository that returns table rows → ✅ domain objects.
- ❌ An entity in an API response → ✅ a DTO.
- ❌ Transactions in a controller → ✅ in the service layer.
- ❌ Business rules in SQL and stored procedures for no reason → ✅ rules in the domain.

## Related materials

- Next: [advanced theory](advanced.en.md) — Repository and ORM, N+1, lazy queries
- Before: [08 · Code smells and refactoring](../08-code-smells-and-refactoring/basics.en.md), [07 · Dependency injection](../07-dependency-injection/basics.en.md), [01 · SOLID](../01-solid/basics.en.md)
- In databases: [PostgreSQL](../../../postgresql/overview.en.md)

## Sources

- [Patterns of Enterprise Application Architecture — catalogue (Fowler)](https://martinfowler.com/eaaCatalog/)
- [Repository (Fowler)](https://martinfowler.com/eaaCatalog/repository.html)
- [Unit of Work (Fowler)](https://martinfowler.com/eaaCatalog/unitOfWork.html)
- [Data Transfer Object (Fowler)](https://martinfowler.com/eaaCatalog/dataTransferObject.html)
