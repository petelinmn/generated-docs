---
title: "03 · Безопасные обёртки: продвинутая теория"
lang: ru
track: rust-systems
kind: module
doc: advanced
slug: 03-safe-abstractions
part: 1
tags: [rust, unsafe, safe-abstraction, drop, maybeuninit]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# 03 · Безопасные обёртки: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~50 мин

## Паника посреди работы

Инвариант временно нарушают: значение взяли, новое ещё не положили. Если в этот миг вызван **чужой** код, он может запаниковать:

```rust
use std::ptr;

/// Applies a function to every element in place. WRONG.
fn map_in_place<T>(values: &mut [T], change: impl Fn(T) -> T) {
    for value in values {
        unsafe {
            let old = ptr::read(value);
            ptr::write(value, change(old)); // if `change` panics, `old` is dropped here and by the owner
        }
    }
}

fn main() {
    std::panic::set_hook(Box::new(|_| ())); // do not print the message of the panic
    let result = std::panic::catch_unwind(|| {
        let mut names = vec![String::from("sencha")];
        map_in_place(&mut names, |_| panic!("no such tea"));
    });
    println!("{}", result.is_err());
}
```

```text
error: Undefined Behavior: constructing invalid value of type &mut [u8]: encountered a dangling reference (use-after-free)
   --> /rustc/…/library/core/src/ptr/mod.rs:848:24
    |
848 |     unsafe { drop_glue(&mut *to_drop) }
    |                        ^^^^^^^^^^^^^ Undefined Behavior occurred here
```

`change` уничтожил строку, паника раскрутила стек, и `Vec` уничтожил её ещё раз. Чужой код — это замыкания, `Clone`, `Ord`, `Drop` и `Deref` обобщённого типа.

Приём: на время работы считать, что элементов нет.

```rust
use std::ptr;

/// Applies a function to every element in place.
fn map_in_place<T>(values: &mut Vec<T>, change: impl Fn(T) -> T) {
    let len = values.len();
    // SAFETY: 0 is not more than the capacity. While we work, the vector considers itself empty:
    // in case of a panic the remaining elements leak, but nothing is dropped twice.
    unsafe { values.set_len(0) };
    let start = values.as_mut_ptr();
    for i in 0..len {
        // SAFETY: i < len, every element is read once and written back.
        unsafe { ptr::write(start.add(i), change(ptr::read(start.add(i)))) };
    }
    // SAFETY: all len elements are written again.
    unsafe { values.set_len(len) };
}

fn main() {
    let mut names = vec![String::from("sencha"), String::from("puer")];
    map_in_place(&mut names, |name| name + " 100 g");
    println!("{names:?}");

    std::panic::set_hook(Box::new(|_| ()));
    let result = std::panic::catch_unwind(move || map_in_place(&mut names, |_| panic!("no such tea")));
    println!("the panic did no harm: {}", result.is_err());
}
```

```text
["sencha 100 g", "puer 100 g"]
the panic did no harm: true
```

При панике строка утекла, но ничего не сломалось. Это называют «утечка вместо UB» (leak amplification). Если утечка неприемлема, заводят охранника: тип, чей `Drop` восстанавливает порядок. Так устроены `Vec::retain` и `drain`.

## Потоки

Сырой указатель не `Send` и не `Sync`, и ваш тип — тоже:

```rust
use std::ptr::NonNull;

struct Owner {
    value: NonNull<u64>, // allocated by us and used only by us
}

fn main() {
    let owner = Owner { value: Box::into_non_null(Box::new(5)) };
    std::thread::spawn(move || {
        let owner = owner;
        println!("{}", unsafe { *owner.value.as_ptr() });
    });
}
```

```text
error[E0277]: `NonNull<u64>` cannot be sent between threads safely
  --> src/main.rs:9:24
   |
 9 |       std::thread::spawn(move || {
   |       ------------------ ^------
   |       |                  |
   |  _____|__________________within this `{closure@src/main.rs:9:24: 9:31}`
   | |     |
   | |     required by a bound introduced by this call
10 | |         let owner = owner;
11 | |         println!("{}", unsafe { *owner.value.as_ptr() });
12 | |     });
   | |_____^ `NonNull<u64>` cannot be sent between threads safely
   |
   = help: within `{closure@src/main.rs:9:24: 9:31}`, the trait `Send` is not implemented for `NonNull<u64>`
```

Компилятор не знает, кто ещё держит этот адрес. Если вы — единственный владелец, скажите это:

```rust
use std::ptr::NonNull;

struct Owner<T> {
    value: NonNull<T>,
}

// SAFETY: Owner<T> is the only owner of the value, like Box<T>.
unsafe impl<T: Send> Send for Owner<T> {}
// SAFETY: &Owner<T> gives only &T.
unsafe impl<T: Sync> Sync for Owner<T> {}

impl<T> Owner<T> {
    fn new(value: T) -> Self {
        Self { value: Box::into_non_null(Box::new(value)) }
    }
    fn get(&self) -> &T {
        // SAFETY: the value lives until drop, and there is no way to change it.
        unsafe { self.value.as_ref() }
    }
}

impl<T> Drop for Owner<T> {
    fn drop(&mut self) {
        // SAFETY: the pointer came from a Box, and drop is called once.
        drop(unsafe { Box::from_non_null(self.value) });
    }
}

fn main() {
    let price = Owner::new(450);
    std::thread::spawn(move || println!("in another thread: {}", price.get())).join().unwrap();
}
```

```text
in another thread: 450
```

Условия `T: Send` обязательны. Без них `Owner<Rc<…>>` уехал бы в другой поток и сломал счётчик безопасным кодом.

| Ваш тип похож на | `Send`, если | `Sync`, если |
|---|---|---|
| `Box<T>`, `Vec<T>` | `T: Send` | `T: Sync` |
| `Arc<T>` | `T: Send + Sync` | `T: Send + Sync` |
| `Cell<T>` | `T: Send` | никогда |
| `Mutex<T>` | `T: Send` | `T: Send` |

## Итератор и PhantomData

```rust
use std::{marker::PhantomData, ptr::NonNull};

/// An iterator over a slice, as slice::Iter.
struct Iter<'a, T> {
    next: NonNull<T>,
    left: usize,
    borrow: PhantomData<&'a T>, // "as if it held a reference": the slice stays borrowed
}

impl<'a, T> Iter<'a, T> {
    fn new(values: &'a [T]) -> Self {
        Self { next: NonNull::from(values).cast(), left: values.len(), borrow: PhantomData }
    }
}

impl<'a, T> Iterator for Iter<'a, T> {
    type Item = &'a T;
    fn next(&mut self) -> Option<&'a T> {
        if self.left == 0 {
            return None;
        }
        self.left -= 1;
        // SAFETY: there was at least one element left; the slice is borrowed for 'a.
        unsafe {
            let item = self.next.as_ref();
            self.next = self.next.add(1);
            Some(item)
        }
    }
}

fn main() {
    let prices = vec![450, 900, 1200];
    println!("{}", Iter::new(&prices).sum::<i32>());
    println!("the marker takes {} bytes", size_of::<PhantomData<&u8>>());
}
```

```text
2550
the marker takes 0 bytes
```

У структуры нет ни одной ссылки, и без `PhantomData` компилятор не поймёт, что срез занят. С ним — поймёт:

```rust
use std::{marker::PhantomData, ptr::NonNull};

struct Iter<'a, T> {
    next: NonNull<T>,
    borrow: PhantomData<&'a T>,
}

fn iter<'a, T>(values: &'a [T]) -> Iter<'a, T> {
    Iter { next: NonNull::from(values).cast(), borrow: PhantomData }
}

fn main() {
    let mut prices = vec![450, 900];
    let it = iter(&prices);
    prices.push(1200); // may move the elements to another place
    println!("{}", unsafe { it.next.as_ref() });
}
```

```text
error[E0502]: cannot borrow `prices` as mutable because it is also borrowed as immutable
  --> src/main.rs:15:5
   |
14 |     let it = iter(&prices);
   |                   ------- immutable borrow occurs here
15 |     prices.push(1200); // may move the elements to another place
   |     ^^^^^^^^^^^^^^^^^ mutable borrow occurs here
16 |     println!("{}", unsafe { it.next.as_ref() });
   |                             ------- immutable borrow later used here
```

`PhantomData` ничего не весит, он лишь говорит: «считай, что я это содержу».

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `unsafe impl<T> Send` без условий | гонки из безопасного кода | `T: Send` |
| вызов замыкания при нарушенном инварианте | UB при панике | сначала привести в порядок |
| доверие длине из `ExactSizeIterator` | он безопасный, может врать | проверять при записи |
| `&mut self` не там, где меняют | два писателя | меняющие функции берут `&mut self` |
| время жизни из воздуха | висячая ссылка | связать с `&self` |

## Связанные материалы

- [Сырые указатели](../02-raw-pointers/overview.ru.md)
- [Аллокаторы](../07-allocators/overview.ru.md)
- [Потоки в Rust](../../../rust/modules/12-concurrency/overview.ru.md)

## Источники

- [Rustonomicon: Exception safety](https://doc.rust-lang.org/nomicon/exception-safety.html)
- [Rustonomicon: Send and Sync](https://doc.rust-lang.org/nomicon/send-and-sync.html)
- [std::marker::PhantomData](https://doc.rust-lang.org/std/marker/struct.PhantomData.html)
