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
status: draft
updated: 2026-12-24
---

# Паттерны доступа к данным: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Когда SQL разбросан по всему коду, смена базы данных или проверка логики без базы превращается в переписывание. Паттерны доступа к данным отделяют бизнес-логику от хранилища. Модуль разбирает репозиторий, единицу работы, преобразователь данных (data mapper), слой служб, DTO и спецификацию; сквозной сценарий на заказах запускает один и тот же код на репозитории в памяти и на SQLite, показывает откат группы изменений и ошибку забытого сохранения. Опирается на инверсию зависимостей из [модуля 01](../01-solid/basics.ru.md) и передачу зависимостей из [модуля 07](../07-dependency-injection/basics.ru.md); база данных и транзакции описаны в треке [PostgreSQL](../../../postgresql/overview.ru.md).

К концу модуля читатель умеет:

- скрыть хранилище за интерфейсом репозитория;
- подменять базу в тестах репозиторием в памяти;
- объединить несколько изменений в одну транзакцию;
- отделить DTO от доменного объекта;
- собирать условия отбора как объекты.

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

## Аналогия: библиотека и читальный зал

Читатель просит у библиотекаря «книги о Python», а не ходит по складу: библиотекарь — репозиторий, склад скрыт. Выдача и возврат по формуляру проводятся все сразу или не проводятся вовсе (единица работы). Каталожная карточка не равна самой книге — это отображение (data mapper) и краткая форма для читателя (DTO). Заявка «книги за 2020 год на русском» — спецификация, которую можно комбинировать.

```mermaid
flowchart LR
    S[OrderService] --> R[OrderRepository]
    R --> M[InMemoryRepo]
    R --> Q[SqliteRepo]
    Q --> DB[(SQLite)]
```

## Сценарий: репозиторий заказов

`OrderRepository` — абстракция, у неё две реализации: `InMemoryRepo` и `SqliteRepo` (отображение строки в `Order`). Спецификации `big` и `mine` комбинируются в `both`. `place_two` показывает единицу работы через `with conn`. `to_dto` формирует вид для API, а `OrderService.pay` — сценарий поверх репозитория. Скрипт `data.py` использует только стандартную библиотеку, включая `sqlite3` (Python 3.13):

```python
import sqlite3
from abc import ABC, abstractmethod
from dataclasses import dataclass

@dataclass
class Order:
    id: int
    customer: str
    total: float
    status: str = "new"

class OrderRepository(ABC):
    @abstractmethod
    def add(self, o: Order): ...
    @abstractmethod
    def get(self, id: int) -> Order | None: ...
    @abstractmethod
    def find(self, spec) -> list: ...

class InMemoryRepo(OrderRepository):
    def __init__(self): self._d = {}
    def add(self, o): self._d[o.id] = o
    def get(self, id): return self._d.get(id)
    def find(self, spec): return [o for o in self._d.values() if spec(o)]

class SqliteRepo(OrderRepository):          # data mapper: row <-> object
    def __init__(self, conn): self.c = conn
    def add(self, o):
        self.c.execute("INSERT INTO orders VALUES (?,?,?,?)", (o.id, o.customer, o.total, o.status))
    def get(self, id):
        r = self.c.execute("SELECT id,customer,total,status FROM orders WHERE id=?", (id,)).fetchone()
        return Order(*r) if r else None
    def find(self, spec):
        rows = self.c.execute("SELECT id,customer,total,status FROM orders").fetchall()
        return [o for o in (Order(*r) for r in rows) if spec(o)]

# Specifications: conditions as objects that combine.
big = lambda o: o.total > 100
mine = lambda o: o.customer == "ann"
both = lambda o: big(o) and mine(o)

def scenario(repo):
    repo.add(Order(1, "ann", 50)); repo.add(Order(2, "ann", 500)); repo.add(Order(3, "bob", 900))
    return repo.get(2).total, [o.id for o in repo.find(both)], repo.get(99)

print("memory:", scenario(InMemoryRepo()))
conn = sqlite3.connect(":memory:")
conn.execute("CREATE TABLE orders(id INTEGER PRIMARY KEY, customer TEXT, total REAL, status TEXT)")
print("sqlite:", scenario(SqliteRepo(conn)))

# Unit of work: all changes or none.
def place_two(conn, fail):
    repo = SqliteRepo(conn)
    try:
        with conn:                      # commit on success, rollback on error
            repo.add(Order(10, "cy", 10))
            if fail: raise RuntimeError("payment failed")
            repo.add(Order(11, "cy", 20))
    except RuntimeError: pass
    return conn.execute("SELECT COUNT(*) FROM orders WHERE customer='cy'").fetchone()[0]
print("uow failed:", place_two(conn, True))
conn.execute("DELETE FROM orders WHERE customer='cy'")
print("uow ok:", place_two(conn, False))

# DTO: the API shape differs from the domain object.
def to_dto(o): return {"id": o.id, "total": f"{o.total:.2f}"}
print("dto:", to_dto(Order(5, "dee", 9.5, "paid")))

# Service layer: one use-case, depends on the repository abstraction.
class OrderService:
    def __init__(self, repo): self.repo = repo
    def pay(self, id):
        o = self.repo.get(id)
        if o is None: raise LookupError(f"order {id} not found")
        o.status = "paid"
        return o.status
r = InMemoryRepo(); r.add(Order(1, "a", 1))
print("service:", OrderService(r).pay(1))
try: OrderService(r).pay(7)
except LookupError as e: print("service error:", e)
```

```text
memory: (500, [2], None)
sqlite: (500.0, [2], None)
uow failed: 0
uow ok: 2
dto: {'id': 5, 'total': '9.50'}
service: paid
service error: order 7 not found
```

### Разбор

- Репозиторий: функция `scenario` не знает, где хранятся заказы, и даёт одинаковый результат на памяти и на SQLite (`500` и `500.0` — SQLite хранит число как `REAL`; найден заказ `[2]`, отсутствующий возвращает `None`). Поэтому логику можно тестировать без базы.
- Единица работы: при сбое «оплаты» добавленный заказ 10 откатился (`uow failed: 0`), при успехе записались оба (`uow ok: 2`). Оператор `with conn` фиксирует транзакцию при выходе без ошибки и откатывает при исключении. Без него частичные изменения остались бы видимыми.
- DTO: `to_dto` возвращает только `id` и отформатированную сумму `9.50`, а внутренние поля домена наружу не выходят. Слой служб: `pay` загружает заказ, меняет статус и отказывает с понятной ошибкой для отсутствующего (`service error`).
- Ограничение сценария: `find` читает все строки и фильтрует в Python — для малых данных годится, для больших условие переводят в SQL (спецификация превращается в `WHERE`). Это цена простого примера.

## Когда что использовать

| Паттерн | Подходит | Не подходит, лучше |
|---|---|---|
| репозиторий | логика не должна знать о хранилище | простой скрипт с одним запросом |
| единица работы | несколько изменений должны быть атомарными | одно изменение: транзакция базы |
| data mapper | модель домена отличается от таблиц | таблица = класс: Active Record |
| слой служб | несколько точек входа (API, консоль) | единственный обработчик |
| DTO | форма API отличается от домена | внутренний вызов |
| спецификация | сложные комбинируемые условия | два простых условия |

Сравнение: ORM (SQLAlchemy, [Entity Framework Core](../../../entity-framework-core/overview.ru.md)) уже реализует единицу работы и data mapper, а `DbSet` во многом играет роль репозитория; вручную написанный репозиторий поверх ORM оправдан границей домена и тестами, но не нужен «просто так». Active Record проще, когда модель совпадает с таблицей.

## Попробуйте сами

1. Измените статус заказа, полученного из `InMemoryRepo`, и снова вызовите `get`. Что вернёт? А для `SqliteRepo`?
2. Уберите `with conn` в `place_two` и вызовите сбой. Сколько заказов клиента `cy` будет видно?
3. Почему `find` в `SqliteRepo` плох на миллионе строк и как это исправить?

<details>
<summary>Ответы</summary>

1. `paid` для памяти: репозиторий отдаёт тот же объект, и изменение видно сразу. Для SQLite — `new`: объект отделён от строки, и нужен явный `save`/`UPDATE`. Поведение репозиториев может различаться, поэтому тесты обязаны проходить на реальном хранилище тоже.
2. Один: `1` — заказ 10 остался (запись выполнена, транзакция не откатилась). Именно такие частичные изменения и предотвращает единица работы.
3. Он загружает все строки в память и фильтрует в Python. Условие нужно перевести в SQL (`WHERE total > ? AND customer = ?`) или вынести в метод репозитория, используя индекс.

</details>

## Итоги

- Репозиторий скрывает хранилище за интерфейсом с терминами домена.
- Единица работы делает группу изменений атомарной.
- Слой служб описывает сценарии, DTO — форму данных для границы.
- Реализации репозитория ведут себя по-разному, поэтому нужны тесты на реальной базе.

**Дальше:** отдельные паттерны разобраны; как из них складывается структура всего приложения — слои, гексагональная и чистая архитектура — в модуле [«Архитектурные паттерны»](../10-architectural-patterns/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — Repository и ORM, N+1, ленивые запросы
- Раньше: [08 · Запахи кода и рефакторинг](../08-code-smells-and-refactoring/basics.ru.md), [07 · Внедрение зависимостей](../07-dependency-injection/basics.ru.md), [01 · SOLID](../01-solid/basics.ru.md)
- В базах данных: [PostgreSQL](../../../postgresql/overview.ru.md)

## Источники

- [Patterns of Enterprise Application Architecture — catalogue (Fowler)](https://martinfowler.com/eaaCatalog/)
- [Repository (Fowler)](https://martinfowler.com/eaaCatalog/repository.html)
- [Unit of Work (Fowler)](https://martinfowler.com/eaaCatalog/unitOfWork.html)
- [Data Transfer Object (Fowler)](https://martinfowler.com/eaaCatalog/dataTransferObject.html)
