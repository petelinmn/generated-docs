---
title: "02 · Сырые указатели: продвинутая теория"
lang: ru
track: rust-systems
kind: module
doc: advanced
slug: 02-raw-pointers
part: 1
tags: [rust, unsafe, raw-pointers, undefined-behavior, miri]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# 02 · Сырые указатели: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

## Чтение — это копия

`ptr::read` копирует байты, но не отменяет владельца. Владельцев становится двое:

```rust
fn main() {
    let name = String::from("sencha");
    let copy = unsafe { std::ptr::read(&raw const name) }; // two owners of one text
    println!("{copy}");
} // both are dropped here
```

```text
sencha
error: Undefined Behavior: constructing invalid value of type &mut [u8]: encountered a dangling reference (use-after-free)
   --> /rustc/…/library/core/src/ptr/mod.rs:848:24
    |
848 |     unsafe { drop_glue(&mut *to_drop) }
    |                        ^^^^^^^^^^^^^ Undefined Behavior occurred here
```

Оба освободят один и тот же текст. Это **двойное освобождение** (double free). Программа напечатала верное слово и сломалась только в конце, а без Miri могла и не сломаться.

Поэтому за `read` всегда следует ответ: кто теперь владеет, и кто должен забыть.

```rust
use std::ptr;

/// Replaces the value and returns the old one, as std::mem::replace does.
fn replace<T>(place: &mut T, new: T) -> T {
    let place: *mut T = place;
    // SAFETY: `place` came from `&mut T`, so it is valid and nobody else sees it.
    // Between read and write nothing can panic, so the value is never dropped twice.
    unsafe {
        let old = ptr::read(place); // now there are two copies…
        ptr::write(place, new); // …and the first one is overwritten without a drop
        old
    }
}

fn main() {
    let mut name = String::from("sencha");
    let old = replace(&mut name, String::from("oolong"));
    println!("{old} → {name}");
}
```

```text
sencha → oolong
```

`write` кладёт значение, **не** уничтожая прежнее. Присваивание `*place = new` сначала вызвало бы `drop` для старого, а его уже забрали.

| Операция | Старое значение | Когда |
|---|---|---|
| `*p = v` | уничтожается | в `p` живое значение |
| `p.write(v)` | забывается | в `p` пусто или уже прочитано |
| `p.read()` | остаётся копией | дальше старым не пользуются |
| `p.drop_in_place()` | уничтожается на месте | перед освобождением памяти |
| `ptr::copy` | — | куски могут пересекаться |
| `copy_from_nonoverlapping` | — | не пересекаются |

## NonNull и узлы

Стек из узлов, владеющих друг другом через указатели:

```rust
use std::ptr::NonNull;

struct Node {
    price: u32,
    next: Option<NonNull<Node>>,
}

struct Stack {
    head: Option<NonNull<Node>>,
}

impl Stack {
    fn push(&mut self, price: u32) {
        let node = Box::new(Node { price, next: self.head });
        self.head = Some(Box::into_non_null(node)); // the Box gave up the ownership
    }

    fn pop(&mut self) -> Option<u32> {
        let node = self.head?;
        // SAFETY: every pointer in the list came from a Box and is taken out only once.
        let node = unsafe { Box::from_non_null(node) };
        self.head = node.next;
        Some(node.price)
    }
}

impl Drop for Stack {
    fn drop(&mut self) {
        while self.pop().is_some() {}
    }
}

fn main() {
    let mut stack = Stack { head: None };
    for price in [450, 900, 1200] {
        stack.push(price);
    }
    println!("{:?} {:?}", stack.pop(), stack.pop());
    println!("Option<NonNull<Node>>: {} bytes", size_of::<Option<NonNull<Node>>>());
}
```

```text
Some(1200) Some(900)
Option<NonNull<Node>>: 8 bytes
```

`NonNull<T>` — указатель, который обещает не быть нулём: `Option` вокруг него бесплатен. `Box::into_non_null` отдаёт владение, `Box::from_non_null` забирает обратно. Сколько раз отдали, столько раз и заберите: `Drop` обходит оставшееся.

## Неинициализированная память

Память, которую только что выделили, — не «мусорное число», а особое состояние. Читать её нельзя вовсе:

```rust
use std::mem::MaybeUninit;

fn main() {
    let price: u32 = unsafe { MaybeUninit::uninit().assume_init() };
    if price > 100 {
        println!("expensive");
    }
}
```

```text
error: Undefined Behavior: constructing invalid value of type u32: encountered uninitialized memory, but expected an integer
 --> src/main.rs:4:31
  |
4 |     let price: u32 = unsafe { MaybeUninit::uninit().assume_init() };
  |                               ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ Undefined Behavior occurred here
```

Компилятор вправе решить, что такого не бывает, и выбросить обе ветки `if`. Для таких мест есть `MaybeUninit<T>`:

```rust
use std::mem::MaybeUninit;

fn squares<const N: usize>() -> [u64; N] {
    let mut cells: [MaybeUninit<u64>; N] = [const { MaybeUninit::uninit() }; N];
    for (i, cell) in cells.iter_mut().enumerate() {
        cell.write((i * i) as u64);
    }
    // SAFETY: the loop wrote every cell.
    cells.map(|cell| unsafe { cell.assume_init() })
}

fn main() {
    println!("{:?}", squares::<6>());
}
```

```text
[0, 1, 4, 9, 16, 25]
```

Сначала записывают все ячейки, потом говорят `assume_init`. Эта функция не проверяет ничего, она — ваше обещание.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| `*p = v` в пустую память | `drop` мусора | `p.write(v)` |
| `Box::from_raw` дважды | двойное освобождение | один раз на `into_raw` |
| забыли `from_raw` | утечка | `Drop` |
| `mem::zeroed::<&T>()` | нулевая ссылка — сразу UB | `Option<&T>` |
| `mem::uninitialized` | устарела, почти всегда UB | `MaybeUninit` |

## Связанные материалы

- [Память и размещение](../01-memory-layout/overview.ru.md)
- [Безопасные обёртки](../03-safe-abstractions/overview.ru.md)
- [Unsafe и FFI](../../../rust/modules/18-unsafe-and-ffi/overview.ru.md)

## Источники

- [std::ptr::NonNull](https://doc.rust-lang.org/std/ptr/struct.NonNull.html)
- [std::mem::MaybeUninit](https://doc.rust-lang.org/std/mem/union.MaybeUninit.html)
- [ptr::read](https://doc.rust-lang.org/std/ptr/fn.read.html)
