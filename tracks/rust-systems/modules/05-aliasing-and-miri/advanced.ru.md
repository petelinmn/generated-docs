---
title: "05 · Алиасинг и Miri: продвинутая теория"
lang: ru
track: rust-systems
kind: module
doc: advanced
slug: 05-aliasing-and-miri
part: 2
tags: [rust, unsafe, aliasing, unsafecell, miri]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# 05 · Алиасинг и Miri: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~40 мин

## Хранилище, которое выдаёт ссылки

Имена товаров повторяются. Хочется хранить каждое один раз и раздавать `&str`, продолжая добавлять. С обычным `Vec<String>` компилятор откажет: добавление требует `&mut`.

```rust
use std::{cell::UnsafeCell, collections::HashMap};

/// Keeps every name once and gives out references that live as long as the store.
#[derive(Default)]
struct Names {
    texts: UnsafeCell<Vec<Box<str>>>, // only grows; the texts themselves never move
}

impl Names {
    fn add(&self, name: &str) -> &str {
        // SAFETY: this `&mut Vec` lives only inside the function, and no code of others runs here.
        // References given out earlier point to the texts and not to the cells of the Vec.
        let texts = unsafe { &mut *self.texts.get() };
        texts.push(name.into());
        let text: *const str = &raw const **texts.last().unwrap();
        // SAFETY: the text lives and does not change while `self` lives.
        unsafe { &*text }
    }
}

fn main() {
    let names = Names::default();
    let mut stock: HashMap<&str, u32> = HashMap::new();
    for line in ["sencha 5", "oolong 3", "puer 7"] {
        let (name, count) = line.split_once(' ').unwrap();
        stock.insert(names.add(name), count.parse().unwrap()); // earlier references stay valid
    }
    println!("{}", stock["sencha"] + stock["puer"]);
}
```

```text
12
```

Почему это верно:

- Тексты лежат в `Box<str>` и не двигаются, даже когда `Vec` переезжает.
- `&mut Vec` живёт внутри одной функции, и чужой код в это время не вызывается.
- Тип не `Sync`, из-за `UnsafeCell`: второй поток не войдёт.
- Ничего никогда не удаляется и не меняется.

Добавьте метод `clear(&self)` — и обёртка сломана: розданные ссылки повиснут. `clear(&mut self)` — верен.

## Два &mut сразу

```rust
fn two_mut<T>(values: &mut [T], a: usize, b: usize) -> Option<(&mut T, &mut T)> {
    if a == b || a >= values.len() || b >= values.len() {
        return None;
    }
    let start = values.as_mut_ptr(); // one pointer for the whole slice
    // SAFETY: both indexes are inside and differ, so the places do not overlap.
    Some(unsafe { (&mut *start.add(a), &mut *start.add(b)) })
}

fn main() {
    let mut shelves = [10, 20, 30];
    if let Some((from, to)) = two_mut(&mut shelves, 2, 0) {
        *from -= 5;
        *to += 5;
    }
    println!("{shelves:?}");
    println!("{:?}", two_mut(&mut shelves, 1, 1));
    println!("{:?}", shelves.get_disjoint_mut([0, 2])); // the same in the standard library
}
```

```text
[15, 20, 25]
None
Ok([15, 25])
```

Оба указателя получены от **одного** `start`, а не через `&mut values[a]` и `&mut values[b]`: второй такой вызов прекратил бы действие первой ссылки. Проверка `a == b` — часть доказательства.

## Box тоже единственный

```rust
struct Order {
    number: Box<u32>,
    pointer: *const u32, // looks at `number`
}

fn open() -> Order {
    let number = Box::new(1001);
    let pointer = &raw const *number;
    Order { number, pointer } // moving the Box: "I am the only one again"
}

fn main() {
    let mut order = open();
    *order.number += 1;
    println!("{}", unsafe { *order.pointer });
}
```

```text
1002
error: Undefined Behavior: attempting deallocation using <583> at alloc1, but that tag does not exist in the borrow stack for this location
    --> /rustc/…/library/alloc/src/boxed.rs:2153:17
     |
2153 |                 self.1.deallocate(From::from(ptr.cast()), layout);
     |                 ^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^^ Undefined Behavior occurred here
help: <583> was created by a Unique retag at offsets [0x0..0x4]
    --> src/main.rs:13:21
     |
  13 |     let mut order = open();
     |                     ^^^^^^
help: <583> was later invalidated at offsets [0x0..0x4] by a read access
    --> src/main.rs:15:29
     |
  15 |     println!("{}", unsafe { *order.pointer });
     |                             ^^^^^^^^^^^^^^
```

`Box<T>` обещает то же, что `&mut T`. Переместили его — и указатели, взятые раньше, недействительны, хотя адрес не изменился. Поэтому в структурах с самоссылками держат `NonNull<T>`, а не `Box<T>`.

`Vec` и `String` такого обещания о содержимом не дают: их можно перемещать, пока не растут.

## Запуск Miri

| Команда | Что делает |
|---|---|
| `cargo +nightly miri test` | все тесты |
| `MIRIFLAGS=-Zmiri-many-seeds=0..32` | 32 разных порядка потоков |
| `-Zmiri-disable-isolation` | разрешить файлы и настоящее время |
| `-Zmiri-tree-borrows` | другая модель, см. [экспертную теорию](expert.ru.md) |
| `-Zmiri-ignore-leaks` | не считать утечку ошибкой |
| `#[cfg_attr(miri, ignore)]` | пропустить тест, который Miri не умеет |

Miri медленнее обычного запуска в сотни раз: для него размеры данных уменьшают через `cfg!(miri)`.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| вызвать замыкание, держа `&mut` на содержимое `UnsafeCell` | замыкание войдёт снова | сначала закончить со ссылкой |
| `as_ptr()` и запись | `*const` из `&self` не даёт права писать | `as_mut_ptr()` |
| указатель на поле из ссылки на поле | право только на это поле | от начала структуры |
| хранить `&mut` и указатель на то же | ссылка мешает | хранить одни указатели |

## Связанные материалы

- [Сырые указатели](../02-raw-pointers/overview.ru.md)
- [Атомики](../06-atomics/overview.ru.md)
- [Умные указатели](../../../rust/modules/11-smart-pointers/overview.ru.md)

## Источники

- [Miri: flags](https://github.com/rust-lang/miri#miri--z-flags-and-environment-variables)
- [slice::get_disjoint_mut](https://doc.rust-lang.org/std/primitive.slice.html#method.get_disjoint_mut)
- [std::boxed: considerations for unsafe code](https://doc.rust-lang.org/std/boxed/index.html#considerations-for-unsafe-code)
