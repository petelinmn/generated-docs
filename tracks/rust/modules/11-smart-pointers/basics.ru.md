---
title: "11 · Умные указатели: базовая теория"
lang: ru
track: rust
kind: module
doc: basics
slug: 11-smart-pointers
part: 2
tags: [rust, smart-pointers, reference-counting, interior-mutability]
versions: "Rust 1.100; edition 2024"
status: draft
updated: 2026-12-24
---

# 11 · Умные указатели: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

До сих пор у каждого значения был один владелец на стеке (модуль [02](../02-ownership-and-borrowing/basics.ru.md)). Некоторые задачи так не решаются: рекурсивные типы, значения с несколькими владельцами, изменение через общую ссылку. Для них служат умные указатели (smart pointers) — типы, которые владеют данными и добавляют поведение. К концу модуля читатель умеет:

- хранить значение в куче через `Box` и описывать рекурсивные типы;
- делить владение через `Rc` и `Weak`;
- менять общие данные через `RefCell` и `Cell` и знать цену этого (паника во время выполнения);
- выбирать указатель под задачу.

## Модель: ключи от комнаты

**Куча (heap)** — область памяти для значений, размер или срок жизни которых неизвестен заранее. `Box<T>` — единственный ключ от комнаты в куче. `Rc<T>` — комната с несколькими ключами и счётчиком: она освобождается, когда вернули последний ключ. `Weak<T>` — записка с адресом комнаты: не держит её открытой. `RefCell<T>` — комната с дежурным: правила заимствования (один писатель или много читателей) проверяются не компилятором, а в момент входа, и нарушение вызывает панику. Все они реализуют `Deref` (доступ как к обычной ссылке) и `Drop` (очистка при выходе из области).

```mermaid
flowchart TD
  B["Box&lt;T&gt;: one owner, heap"]
  R["Rc&lt;T&gt;: many owners, counter"]
  W["Weak&lt;T&gt;: no ownership"]
  C["RefCell&lt;T&gt;: runtime borrow checks"]
  R --> W
  R -->|"with mutation"| C
```

## Box

`Box<T>` кладёт значение в кучу и владеет им. Без него рекурсивный тип не имеет конечного размера:

```rust
enum List {
    Cons(i32, List),
    Nil,
}

fn main() {}
```

```text
error[E0072]: recursive type `List` has infinite size
 --> main.rs:1:1
  |
1 | enum List {
  | ^^^^^^^^^
2 |     Cons(i32, List),
  |               ---- recursive without indirection
  |
help: insert some indirection (e.g., a `Box`, `Rc`, or `&`) to break the cycle
  |
2 |     Cons(i32, Box<List>),
  |               ++++    +
```

```rust
#[derive(Debug)]
enum List {
    Cons(i32, Box<List>),
    Nil,
}

fn sum(list: &List) -> i32 {
    match list {
        List::Cons(value, rest) => value + sum(rest),
        List::Nil => 0,
    }
}

fn main() {
    let list = List::Cons(1, Box::new(List::Cons(2, Box::new(List::Nil))));
    println!("{list:?}");
    println!("{}", sum(&list));
}
```

```text
Cons(1, Cons(2, Nil))
3
```

## Rc

```rust
use std::rc::Rc;

fn main() {
    let config = Rc::new(String::from("debug"));
    let a = Rc::clone(&config); // copies the pointer, not the string
    println!("{}", Rc::strong_count(&config));
    {
        let _b = Rc::clone(&config);
        println!("{}", Rc::strong_count(&config));
    }
    println!("{}", Rc::strong_count(&config));
    println!("{a} {}", Rc::ptr_eq(&a, &config));
}
```

```text
2
3
2
debug true
```

Пишите `Rc::clone(&x)`, а не `x.clone()`: так видно, что копируется только указатель и растёт счётчик.

## RefCell

Через `Rc` изменять нельзя, потому что владельцев несколько:

```rust
use std::rc::Rc;

fn main() {
    let shared = Rc::new(vec![1]);
    shared.push(2);
}
```

```text
error[E0596]: cannot borrow data in an `Rc` as mutable
 --> main.rs:5:5
  |
5 |     shared.push(2);
  |     ^^^^^^ cannot borrow as mutable
  |
  = help: trait `DerefMut` is required to modify through a dereference, but it is not implemented for `Rc<Vec<i32>>`
```

`RefCell<T>` разрешает изменение через разделяемую ссылку и проверяет правила заимствования во время выполнения:

```rust
use std::cell::RefCell;
use std::rc::Rc;

fn main() {
    let log = Rc::new(RefCell::new(Vec::new()));
    let writer = Rc::clone(&log);

    writer.borrow_mut().push("start");
    log.borrow_mut().push("stop");
    println!("{:?}", log.borrow());
}
```

```text
["start", "stop"]
```

## Цена: паника

Нарушение правил, которое компилятор поймал бы для обычных ссылок, здесь становится паникой:

```rust
use std::cell::RefCell;

fn main() {
    let value = RefCell::new(1);
    let _first = value.borrow_mut();
    let _second = value.borrow_mut();
}
```

```text

thread 'main' panicked at main.rs:6:25:
RefCell already borrowed
note: run with `RUST_BACKTRACE=1` environment variable to display a backtrace
```

```rust
use std::cell::{Cell, RefCell};

fn main() {
    let value = RefCell::new(1);
    {
        let _reader = value.borrow();
        println!("{}", value.try_borrow_mut().is_err());
    }
    println!("{}", value.try_borrow_mut().is_ok());

    // Cell: no borrows, values are copied or swapped in and out.
    let hits = Cell::new(0);
    let hit = || hits.set(hits.get() + 1);
    hit();
    hit();
    println!("{} {}", hits.replace(0), hits.get());
}
```

```text
true
true
2 0
```

## Сценарий: дерево с родителем без утечки

Родитель владеет детьми через `Rc`, а ребёнок ссылается на родителя через `Weak`. Если бы ребёнок тоже держал `Rc` на родителя, счётчики никогда не дошли бы до нуля и узлы утекли бы.

```rust
use std::cell::RefCell;
use std::rc::{Rc, Weak};

struct Node {
    name: &'static str,
    parent: RefCell<Weak<Node>>,
    children: RefCell<Vec<Rc<Node>>>,
}

impl Drop for Node {
    fn drop(&mut self) {
        println!("drop {}", self.name);
    }
}

fn node(name: &'static str) -> Rc<Node> {
    Rc::new(Node {
        name,
        parent: RefCell::new(Weak::new()),
        children: RefCell::new(vec![]),
    })
}

fn main() {
    let root = node("root");
    let leaf = node("leaf");

    // The parent owns the child (strong); the child only observes the parent (weak).
    root.children.borrow_mut().push(Rc::clone(&leaf));
    *leaf.parent.borrow_mut() = Rc::downgrade(&root);

    println!("root strong={} weak={}", Rc::strong_count(&root), Rc::weak_count(&root));
    println!("leaf strong={} weak={}", Rc::strong_count(&leaf), Rc::weak_count(&leaf));
    println!("leaf parent = {:?}", leaf.parent.borrow().upgrade().map(|p| p.name));

    drop(root);
    println!("after drop(root): parent = {:?}", leaf.parent.borrow().upgrade().map(|p| p.name));
    println!("end of main");
}
```

```text
root strong=1 weak=1
leaf strong=2 weak=0
leaf parent = Some("root")
drop root
after drop(root): parent = None
end of main
drop leaf
```

### Разбор

- `root` держат один сильный счётчик (`strong=1`) и один слабый (`weak=1`, ссылка ребёнка). У `leaf` два сильных владельца: переменная и вектор `children` у родителя.
- `upgrade()` у `Weak` возвращает `Option<Rc<Node>>`: пока родитель жив, это `Some`.
- `drop(root)` убирает последнего сильного владельца, и `Drop` печатает `drop root`. Слабые ссылки не мешают освобождению, поэтому после этого `upgrade()` возвращает `None`.
- `drop leaf` появляется в конце `main`: у `leaf` остался один владелец, переменная.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| рекурсивный тип (список, дерево) | `Box<T>` | значение без указателя (бесконечный размер) |
| несколько владельцев в одном потоке | `Rc<T>` | `Arc<T>` для потоков ([модуль 12](../12-concurrency/basics.ru.md)) |
| изменение данных за общей ссылкой | `Rc<RefCell<T>>` | обычная `&mut`, если владелец один |
| обратная ссылка (ребёнок → родитель) | `Weak<T>` | `Rc` (утечка при цикле) |
| простое число или флаг внутри общей структуры | `Cell<T>` | `RefCell` (лишние проверки) |

Сравнение с аналогами: В [C#](../../../csharp/modules/12-memory-and-gc/overview.ru.md) и [Go](../../../golang/modules/15-memory-and-gc/overview.ru.md) общие ссылки и циклы обрабатывает сборщик мусора, в Rust — счётчик ссылок и явный `Weak`. `Rc` близок к `std::shared_ptr` в C++, `Weak` — к `weak_ptr`. Платой за отсутствие сборщика становятся явный выбор указателя и циклы, о которых нужно думать самому. Подробнее — в [продвинутой теории](advanced.ru.md).

## Попробуйте сами

1. Что выведет `Rc::strong_count`, если создать `let b = Rc::clone(&a);` и затем `drop(b);`, начиная с одного владельца?
2. Что произойдёт при двух подряд `borrow_mut()` одного `RefCell`, живущих одновременно, и как это избежать?
3. Почему в сценарии у `parent` стоит `Weak`, а не `Rc`?

<details>
<summary>Ответы</summary>

1. `1`: клон увеличивает счётчик до 2, `drop(b)` возвращает до 1.
2. Паника `RefCell already borrowed` во время выполнения. Избежать можно, сужая область жизни первой заимствованной ссылки или используя `try_borrow_mut`, который возвращает `Result`.
3. Если бы ребёнок держал `Rc` на родителя, образовался бы цикл: счётчики никогда не обнулились бы, и узлы утекли бы без вызова `Drop`.

</details>

## Итоги

- `Box<T>` хранит значение в куче с единственным владельцем и делает возможными рекурсивные типы.
- `Rc<T>` делит владение счётчиком ссылок (только для одного потока); `Rc::clone` копирует указатель, не данные.
- `RefCell<T>` и `Cell<T>` дают внутреннюю изменяемость; нарушение правил заимствования в `RefCell` — паника.
- `Weak<T>` не владеет значением и разрывает циклы; `upgrade()` возвращает `Option`.
- Все умные указатели используют `Deref` и `Drop`: доступ как к ссылке и автоматическая очистка.

**Дальше:** как делить данные между потоками — `Arc`, `Mutex` и каналы — в [модуле 12](../12-concurrency/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [02 · Владение и заимствование](../../modules/02-ownership-and-borrowing/overview.ru.md)
- [09 · Времена жизни](../../modules/09-lifetimes/overview.ru.md)
- [Память и GC в C#](../../../csharp/modules/12-memory-and-gc/overview.ru.md)
- [Память и GC в Go](../../../golang/modules/15-memory-and-gc/overview.ru.md)

## Источники

- [The Book: smart pointers](https://doc.rust-lang.org/book/ch15-00-smart-pointers.html)
- [std::rc](https://doc.rust-lang.org/std/rc/)
- [std::cell](https://doc.rust-lang.org/std/cell/)
- [std::sync::Arc](https://doc.rust-lang.org/std/sync/struct.Arc.html)
- [std::borrow::Cow](https://doc.rust-lang.org/std/borrow/enum.Cow.html)
- [Reference: destructors](https://doc.rust-lang.org/reference/destructors.html)
