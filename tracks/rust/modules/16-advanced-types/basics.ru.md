---
title: "16 · Продвинутая система типов: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 16-advanced-types
part: 3
tags: [rust, type-system, traits, generics, typestate]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-24
---

# 16 · Продвинутая система типов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

[Модуль 08](../08-traits-and-generics/basics.ru.md) показал трейты и обобщения. В крупных программах появляются вопросы потоньше: когда выбирать вызов во время компиляции или выполнения, как связать трейт с типом результата, как не перепутать два числа с одним представлением. К концу модуля читатель умеет:

- выбирать между статической и динамической диспетчеризацией;
- объявлять ассоциированные типы и отличать их от параметров трейта;
- оборачивать значения в `newtype` ради безопасности типов и обхода правила сиротства;
- кодировать состояние в типе через `PhantomData`.

## Модель: типы как пропуска

Типы Rust стоят не только на страже памяти, но и порядка работы. **Newtype** — обёртка из одного поля: `UserId(u64)` и `OrderId(u64)` одинаковы в памяти, но компилятор не даст их перепутать — как цветные пропуска. **Ассоциированный тип** — «слот» трейта, который заполняет реализация (`type Item`): у типа одна реализация и один ответ. **Состояние в типе (typestate)** — пропуск меняется после оплаты, и двери открываются только с нужным. Все эти приёмы работают на этапе компиляции и ничего не стоят во время выполнения. **Правило сиротства (orphan rule)** запрещает реализовать чужой трейт для чужого типа, поэтому обёртки нужны ещё и для этого.

```mermaid
flowchart LR
  D["Order&lt;Draft&gt;"] -->|"pay(self)"| P["Order&lt;Paid&gt;"]
  P -->|"ship(&self)"| S["shipped"]
  D -.->|"ship: compile error E0599"| X["not allowed"]
```

## Статическая и динамическая диспетчеризация

```rust
trait Shape {
    fn area(&self) -> f64;
    fn name(&self) -> String;

    fn describe(&self) -> String {
        format!("{} {:.1}", self.name(), self.area())
    }
}

struct Square(f64);
struct Circle(f64);

impl Shape for Square {
    fn area(&self) -> f64 {
        self.0 * self.0
    }
    fn name(&self) -> String {
        "square".into()
    }
}

impl Shape for Circle {
    fn area(&self) -> f64 {
        3.14 * self.0 * self.0
    }
    fn name(&self) -> String {
        "circle".into()
    }
}

fn static_dispatch(shape: &impl Shape) -> String {
    shape.describe() // a separate copy is compiled for each type
}

fn main() {
    let shapes: Vec<Box<dyn Shape>> = vec![Box::new(Square(2.0)), Box::new(Circle(1.0))];
    for shape in &shapes {
        println!("{}", shape.describe()); // resolved through a table at run time
    }
    println!("{}", static_dispatch(&Square(3.0)));
}
```

```text
square 4.0
circle 3.1
square 9.0
```

`Box<dyn Shape>` — «толстый» указатель: адрес значения и адрес таблицы методов (vtable).

## Ассоциированные типы

```rust
trait Source {
    type Item; // one choice per implementing type

    fn pull(&mut self) -> Option<Self::Item>;
}

struct Countdown(u32);

impl Source for Countdown {
    type Item = u32;

    fn pull(&mut self) -> Option<u32> {
        self.0 = self.0.checked_sub(1)?;
        Some(self.0)
    }
}

fn drain<S: Source>(mut source: S) -> Vec<S::Item> {
    std::iter::from_fn(|| source.pull()).collect()
}

fn main() {
    println!("{:?}", drain(Countdown(3)));
    let boxed: Box<dyn Source<Item = u32>> = Box::new(Countdown(1));
    let mut boxed = boxed;
    println!("{:?} {:?}", boxed.pull(), boxed.pull());
}
```

```text
[2, 1, 0]
Some(0) None
```

Для типа может быть только одна реализация `Source`, поэтому `S::Item` определён однозначно. Параметр `trait Source<T>` разрешил бы несколько реализаций.

## Newtype

```rust
use std::fmt;

#[derive(Debug, Clone, Copy)]
struct UserId(u64);

#[derive(Debug, Clone, Copy)]
struct OrderId(u64);

struct Csv(Vec<String>); // lets us implement a foreign trait for a foreign type

impl fmt::Display for Csv {
    fn fmt(&self, f: &mut fmt::Formatter<'_>) -> fmt::Result {
        write!(f, "{}", self.0.join(","))
    }
}

fn cancel(user: UserId, order: OrderId) {
    println!("user {} cancels order {}", user.0, order.0);
}

fn main() {
    cancel(UserId(1), OrderId(9));
    println!("{}", Csv(vec!["a".into(), "b".into()]));
    println!("{}", size_of::<UserId>());
}
```

```text
user 1 cancels order 9
a,b
8
```

```rust
struct UserId(u64);
struct OrderId(u64);

fn load(_id: UserId) {}

fn main() {
    load(OrderId(1));
}
```

```text
error[E0308]: mismatched types
 --> main.rs:7:10
  |
7 |     load(OrderId(1));
  |     ---- ^^^^^^^^^^ expected `UserId`, found `OrderId`
  |     |
  |     arguments to this function are incorrect
  |
note: function defined here
 --> main.rs:4:4
  |
4 | fn load(_id: UserId) {}
  |    ^^^^ -----------
```

## Правило сироты

Реализовать трейт можно, только если трейт или тип объявлен в вашем крейте:

```rust
use std::fmt;

impl fmt::Display for Vec<String> {
    fn fmt(&self, _: &mut fmt::Formatter<'_>) -> fmt::Result {
        Ok(())
    }
}

fn main() {}
```

```text
error[E0117]: only traits defined in the current crate can be implemented for types defined outside of the crate
 --> main.rs:3:1
  |
3 | impl fmt::Display for Vec<String> {
  | ^^^^^^^^^^^^^^^^^^^^^^-----------
  |                       |
  |                       `Vec` is not defined in the current crate
  |
  = note: impl doesn't have any local type before any uncovered type parameters
  = note: for more information see https://doc.rust-lang.org/reference/items/implementations.html#orphan-rules
  = note: define and implement a trait or new type instead
```

## Сценарий: заказ, который нельзя отправить неоплаченным

Состояние заказа можно закодировать в типе. Тогда ошибка порядка действий («отправить до оплаты») обнаруживается компилятором, а не тестом. Приём называют typestate; `PhantomData<State>` хранит тип состояния без данных.

```rust
use std::marker::PhantomData;

// Marker types: they carry no data, only the state in the type.
struct Draft;
struct Paid;

struct Order<State> {
    id: u32,
    total_cents: u64,
    _state: PhantomData<State>,
}

impl Order<Draft> {
    fn new(id: u32, total_cents: u64) -> Self {
        Order { id, total_cents, _state: PhantomData }
    }

    // Consumes the draft and returns a paid order: the old value cannot be reused.
    fn pay(self) -> Order<Paid> {
        Order { id: self.id, total_cents: self.total_cents, _state: PhantomData }
    }
}

impl Order<Paid> {
    fn ship(&self) -> String {
        format!("order {} ({} cents) shipped", self.id, self.total_cents)
    }
}

fn main() {
    let draft = Order::new(7, 1999);
    let paid = draft.pay();
    println!("{}", paid.ship());
    println!("{} {}", size_of::<Order<Draft>>(), size_of::<Order<Paid>>());
}
```

```text
order 7 (1999 cents) shipped
16 16
```

Отправка черновика не компилируется:

```rust
use std::marker::PhantomData;

struct Draft;
struct Paid;
struct Order<State> {
    _state: PhantomData<State>,
}

impl Order<Paid> {
    fn ship(&self) {}
}

fn main() {
    let draft: Order<Draft> = Order { _state: PhantomData };
    draft.ship();
}
```

```text
error[E0599]: no method named `ship` found for struct `Order<Draft>` in the current scope
  --> main.rs:15:11
   |
 5 | struct Order<State> {
   | ------------------- method `ship` not found for this struct
...
15 |     draft.ship();
   |           ^^^^ method not found in `Order<Draft>`
   |
   = note: the method was found for
           - `Order<Paid>`

For more information about this error, try `rustc --explain E0599`.
error: could not compile `learn` (bin "learn") due to 1 previous error
```

### Разбор

- `Draft` и `Paid` — пустые типы-метки. `Order<Draft>` и `Order<Paid>` — разные типы, и у каждого свои методы (`pay` только у черновика, `ship` только у оплаченного).
- `pay(self)` забирает владение ([модуль 02](../02-ownership-and-borrowing/basics.ru.md)): после оплаты старый `draft` использовать нельзя, и двойная оплата не компилируется.
- `PhantomData<State>` не занимает места: оба `size_of` равны 16 (`u32` с выравниванием и `u64`).
- Ошибка `E0599` говорит, что метод `ship` есть только для `Order<Paid>`: компилятор подсказывает нужное состояние.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| разные числа с одним представлением (id, деньги, метры) | `newtype` | голые `u64`, перепутанные аргументы |
| у типа ровно один результат трейта | ассоциированный тип | параметр трейта `Trait<T>` |
| у типа несколько реализаций одного трейта | параметр трейта | ассоциированный тип |
| порядок операций (черновик → оплата → отправка) | typestate | флаг `is_paid` и проверки во время выполнения |
| чужой трейт для чужого типа | обёртка `newtype` | прямая реализация (запрещена) |

Сравнение с аналогами: В [C#](../../../csharp/modules/05-interfaces-structs-records/overview.ru.md) безопасные идентификаторы строят через `record struct`, а ограничения на обобщения — через [параметры типов](../../../csharp/modules/06-collections-and-generics/overview.ru.md), но состояние в типе встречается реже. В Rust эти приёмы бесплатны: обёртки и `PhantomData` исчезают при компиляции. Платой становится больше типов и шаблонного кода (`Deref`, `From`). Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что выведет `size_of::<UserId>()` для `struct UserId(u64)` и почему это важно?
2. Что изменится в сценарии, если в `ship` заменить `&self` на `self`?
3. Почему нельзя написать `impl fmt::Display for Vec<String>` и как это обойти?

<details>
<summary>Ответы</summary>

1. `8`: обёртка из одного поля занимает столько же, сколько само значение, поэтому безопасность типов не стоит ничего во время выполнения.
2. `ship` будет потреблять заказ, и после отправки `paid` нельзя использовать повторно: это сильнее соответствует смыслу «отправить один раз».
3. Правило сиротства: ни трейт, ни тип не определены в вашем крате (`E0117`). Обход: обёртка `struct Csv(Vec<String>)` и `impl Display for Csv`.

</details>

## Итоги

- `Box<dyn Trait>` вызывает через таблицу методов; обобщение с `impl Trait` компилируется отдельно для каждого типа.
- Ассоциированный тип (`type Item`) фиксирует один ответ на реализацию; параметр трейта допускает несколько.
- `newtype` отличает значения с одинаковым представлением и даёт обход правила сиротства бесплатно.
- Правило сиротства: реализовать трейт можно, только если трейт или тип ваши.
- `PhantomData` позволяет закодировать состояние в типе и поймать неверный порядок действий при компиляции.

**Дальше:** как сократить повторяющийся код, который обобщения не покрывают, — макросы — в [модуле 17](../17-macros/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [08 · Трейты и дженерики](../../modules/08-traits-and-generics/overview.ru.md)
- [09 · Времена жизни](../../modules/09-lifetimes/overview.ru.md)
- [11 · Умные указатели](../../modules/11-smart-pointers/overview.ru.md)
- [Интерфейсы, структуры и records в C#](../../../csharp/modules/05-interfaces-structs-records/overview.ru.md)
- [Коллекции и обобщения в C#](../../../csharp/modules/06-collections-and-generics/overview.ru.md)

## Источники

- [The Book: advanced features](https://doc.rust-lang.org/book/ch20-00-advanced-features.html)
- [Reference: traits and dyn compatibility](https://doc.rust-lang.org/reference/items/traits.html)
- [Reference: dynamically sized types](https://doc.rust-lang.org/reference/dynamically-sized-types.html)
- [Reference: impl Trait](https://doc.rust-lang.org/reference/types/impl-trait.html)
- [API Guidelines: sealed traits](https://rust-lang.github.io/api-guidelines/future-proofing.html)
- [std::marker::PhantomData](https://doc.rust-lang.org/std/marker/struct.PhantomData.html)
