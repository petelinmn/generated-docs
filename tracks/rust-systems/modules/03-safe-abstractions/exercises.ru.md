---
title: "Упражнения: 03 · Безопасные обёртки"
lang: ru
track: rust-systems
kind: module
doc: exercises
slug: 03-safe-abstractions
part: 1
tags: [rust, unsafe, safe-abstraction, drop, maybeuninit]
versions: "Rust 1.101, Miri (nightly)"
status: draft
updated: 2027-01-01
---

# Упражнения: 03 · Безопасные обёртки

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Очередь без кучи

**Задача:** напишите кольцевую очередь на `N` элементов поверх `[MaybeUninit<T>; N]`. При переполнении верните значение обратно.

<details>
<summary>Подсказка</summary>


Инвариант: какие ячейки живы?


</details>

<details>
<summary>Решение</summary>


```rust
use std::mem::MaybeUninit;

/// A queue of at most N elements without the heap.
struct Ring<T, const N: usize> {
    cells: [MaybeUninit<T>; N],
    first: usize,
    len: usize, // invariant: cells first..first+len (in a circle) are initialised
}

impl<T, const N: usize> Ring<T, N> {
    fn new() -> Self {
        Self { cells: [const { MaybeUninit::uninit() }; N], first: 0, len: 0 }
    }

    fn push(&mut self, value: T) -> Result<(), T> {
        if self.len == N {
            return Err(value);
        }
        self.cells[(self.first + self.len) % N].write(value);
        self.len += 1;
        Ok(())
    }

    fn pop(&mut self) -> Option<T> {
        if self.len == 0 {
            return None;
        }
        // SAFETY: the cell is initialised by the invariant and leaves it right now.
        let value = unsafe { self.cells[self.first].assume_init_read() };
        self.first = (self.first + 1) % N;
        self.len -= 1;
        Some(value)
    }
}

impl<T, const N: usize> Drop for Ring<T, N> {
    fn drop(&mut self) {
        while self.pop().is_some() {}
    }
}

fn main() {
    let mut orders = Ring::<String, 2>::new();
    println!("{:?} {:?}", orders.push("1001".into()), orders.push("1002".into()));
    println!("{:?}", orders.push("1003".into()));
    println!("{:?}", orders.pop());
    println!("{:?}", orders.push("1003".into()));
}
```

```text
Ok(()) Ok(())
Err("1003")
Some("1001")
Ok(())
```

`assume_init_read` забирает значение, не трогая ячейку. `Drop` нужен: иначе оставшиеся строки утекут.


</details>

## 2. Итератор по значению

**Задача:** опишите `IntoIter` для `List`: какие поля нужны, что делает `next`, что делает `Drop`, если итератор бросили на середине?

<details>
<summary>Подсказка</summary>


`List` больше не должна уничтожать элементы сама.


</details>

<details>
<summary>Решение</summary>

Поля: `start`, `capacity`, `next: usize`, `len`. Создание: `let list = ManuallyDrop::new(self)` — `Drop` списка не сработает, поля переезжают в итератор.

`next`: если `next < len`, прочитать ячейку `next` через `read` и увеличить счётчик (сначала счётчик, потом отдать значение).

`Drop`: уничтожить `next..len` и вернуть память. Инвариант: живы ячейки `next..len`.

</details>

## 3. Найти дыру

**Задача:** почему тип некорректен?

```rust
pub struct Bytes { start: *const u8, pub len: usize }

impl Bytes {
    pub fn new(text: &'static str) -> Self {
        Self { start: text.as_ptr(), len: text.len() }
    }
    pub fn get(&self, i: usize) -> Option<u8> {
        (i < self.len).then(|| unsafe { *self.start.add(i) })
    }
}
```

<details>
<summary>Подсказка</summary>


Напишите безопасный код, который прочитает лишнее.


</details>

<details>
<summary>Решение</summary>

Поле `len` открыто: `b.len = 1_000_000; b.get(5000)` — чтение чужой памяти без единого `unsafe`. Закрыть поле и дать функцию `len()`.

Сам блок `unsafe` при этом написан верно: ошибка — в слове `pub`.

</details>
