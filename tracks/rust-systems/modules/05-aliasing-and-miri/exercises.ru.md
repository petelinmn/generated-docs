---
title: "Упражнения: 05 · Алиасинг и Miri"
lang: ru
track: rust-systems
kind: module
doc: exercises
slug: 05-aliasing-and-miri
part: 2
tags: [rust, unsafe, aliasing, unsafecell, miri]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# Упражнения: 05 · Алиасинг и Miri

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Ленивое значение

**Задача:** напишите `Lazy`: функция вызывается при первом `get`, дальше отдаётся ссылка на готовое. Что, если функция сама вызовет `get`?

<details>
<summary>Подсказка</summary>


Во время вызова функции не держите ссылок на содержимое.


</details>

<details>
<summary>Решение</summary>


```rust
use std::cell::{Cell, UnsafeCell};

/// A value computed once on the first request, like OnceCell.
struct Lazy<T, F> {
    value: UnsafeCell<Option<T>>,
    make: Cell<Option<F>>,
}

impl<T, F: FnOnce() -> T> Lazy<T, F> {
    fn new(make: F) -> Self {
        Self { value: UnsafeCell::new(None), make: Cell::new(Some(make)) }
    }

    fn get(&self) -> &T {
        // SAFETY: a shared look; nobody holds `&mut` now, see below.
        if let Some(value) = unsafe { &*self.value.get() } {
            return value;
        }
        // The function may call `get` again: then `take` returns None, and we panic instead of UB.
        let make = self.make.take().expect("the function needs its own result");
        let value = make(); // code of others runs while we hold no references
        // SAFETY: the value is still None, so nobody has a reference to the inside.
        unsafe { (*self.value.get()).insert(value) }
    }
}

fn main() {
    let price = Lazy::new(|| {
        println!("computing");
        450
    });
    println!("{} {}", price.get(), price.get());
}
```

```text
computing
450 450
```

Готовый тип — `LazyCell`. Для потоков — `LazyLock`.


</details>

## 2. Прочитать отчёт

**Задача:** что неверно и как исправить?

```text
error: Undefined Behavior: attempting a write access using <612> at alloc5[0x8],
       but that tag does not exist in the borrow stack for this location
  |     *p.add(1) = 7;
help: <612> was created by a SharedReadWrite retag at offsets [0x0..0x8]
  |     let p = &mut v[0] as *mut u64;
```

<details>
<summary>Подсказка</summary>


Сравните смещение обращения и границы создания.


</details>

<details>
<summary>Решение</summary>

Указатель получен из ссылки на элемент 0: право на байты 0–8. Запись — в байт 8, в соседний элемент. Исправление: `let p = v.as_mut_ptr();`.

</details>

## 3. Верна ли обёртка

**Задача:** оцените.

```rust
pub struct Counter { hits: UnsafeCell<Vec<u32>> }
impl Counter {
    pub fn with<R>(&self, f: impl FnOnce(&mut Vec<u32>) -> R) -> R {
        f(unsafe { &mut *self.hits.get() })
    }
}
```

<details>
<summary>Подсказка</summary>


Что может сделать `f`?


</details>

<details>
<summary>Решение</summary>

Неверна: `c.with(|a| c.with(|b| a.push(b.len() as u32)))` — два живых `&mut` на один `Vec` из безопасного кода.

Исправления: отметка «занято» с паникой (это `RefCell`); на время вызова вынуть `Vec` наружу через `mem::take` и вернуть потом; или дать готовые операции вместо замыкания.

</details>
